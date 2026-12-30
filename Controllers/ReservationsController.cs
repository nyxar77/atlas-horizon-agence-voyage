using AgenceVoyage.Data;
using AgenceVoyage.Models;
using AgenceVoyage.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgenceVoyage.Controllers;

[Authorize]
public class ReservationsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IReservationService _reservationService;
    private readonly IPdfService _pdfService;
    private readonly UserManager<ApplicationUser> _userManager;

    public ReservationsController(
        ApplicationDbContext context,
        IReservationService reservationService,
        IPdfService pdfService,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _reservationService = reservationService;
        _pdfService = pdfService;
        _userManager = userManager;
    }

    private bool IsStaff => User.IsInRole("Admin") || User.IsInRole("Agent");

    private async Task<Client?> GetCurrentClientAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return null;

        return await _context.Clients
            .FirstOrDefaultAsync(c => c.ApplicationUserId == user.Id || c.Email == user.Email);
    }

    public async Task<IActionResult> Index(string? search, StatutReservation? statut)
    {
        var query = _context.Reservations
            .Include(r => r.Client)
            .Include(r => r.OffreVoyage)
                .ThenInclude(o => o!.Partenaire)
            .Include(r => r.Paiements)
            .AsQueryable();

        if (!IsStaff)
        {
            var client = await GetCurrentClientAsync();
            if (client == null)
                return View(new List<Reservation>());

            query = query.Where(r => r.ClientId == client.Id);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(r =>
                r.Reference.ToLower().Contains(term) ||
                (r.Client != null && (r.Client.Nom.ToLower().Contains(term) || r.Client.Prenom.ToLower().Contains(term))) ||
                (r.OffreVoyage != null && (r.OffreVoyage.Titre.ToLower().Contains(term) || r.OffreVoyage.Destination.ToLower().Contains(term))));
        }

        if (statut.HasValue)
            query = query.Where(r => r.Statut == statut.Value);

        ViewBag.Search = search;
        ViewBag.Statut = statut;
        ViewBag.IsStaff = IsStaff;

        var list = await query.OrderByDescending(r => r.DateReservation).ToListAsync();
        return View(list);
    }

    public async Task<IActionResult> Details(int id)
    {
        var reservation = await LoadReservationFullAsync(id);
        if (reservation == null) return NotFound();

        if (!await CanAccessReservationAsync(reservation))
            return Forbid();

        return View(reservation);
    }

    [Authorize(Roles = "Admin,Agent")]
    public async Task<IActionResult> Create(int? offreId, int? clientId)
    {
        await PopulateDropdownsAsync(clientId, offreId);
        return View(new Reservation
        {
            ClientId = clientId ?? 0,
            OffreVoyageId = offreId ?? 0,
            NombrePersonnes = 1
        });
    }

    [Authorize(Roles = "Admin,Agent")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Reservation model)
    {
        ModelState.Remove(nameof(Reservation.Reference));
        ModelState.Remove(nameof(Reservation.MontantTotal));

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(model.ClientId, model.OffreVoyageId);
            return View(model);
        }

        var result = await _reservationService.CreateReservationAsync(
            model.ClientId, model.OffreVoyageId, model.NombrePersonnes, model.Notes);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            await PopulateDropdownsAsync(model.ClientId, model.OffreVoyageId);
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Details), new { id = result.Data!.Id });
    }

    [Authorize(Roles = "Admin,Agent")]
    public async Task<IActionResult> Edit(int id)
    {
        var reservation = await LoadReservationFullAsync(id);
        if (reservation == null) return NotFound();
        if (reservation.Statut == StatutReservation.Annulee)
        {
            TempData["Error"] = "Impossible de modifier une réservation annulée.";
            return RedirectToAction(nameof(Details), new { id });
        }
        return View(reservation);
    }

    [Authorize(Roles = "Admin,Agent")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, int nombrePersonnes, string? notes)
    {
        var result = await _reservationService.UpdateReservationAsync(id, nombrePersonnes, notes);
        if (!result.Success)
        {
            TempData["Error"] = result.Message;
            var res = await LoadReservationFullAsync(id);
            if (res == null) return NotFound();
            res.NombrePersonnes = nombrePersonnes;
            res.Notes = notes;
            return View(res);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = "Client")]
    public async Task<IActionResult> Reserver(int offreId)
    {
        var offre = await _context.OffresVoyages
            .Include(o => o.Partenaire)
            .FirstOrDefaultAsync(o => o.Id == offreId);

        if (offre == null) return NotFound();

        return View(new ClientBookingViewModel
        {
            OffreVoyageId = offre.Id,
            Offre = offre,
            NombrePersonnes = 1
        });
    }

    [Authorize(Roles = "Client")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reserver(ClientBookingViewModel model)
    {
        var offre = await _context.OffresVoyages
            .Include(o => o.Partenaire)
            .FirstOrDefaultAsync(o => o.Id == model.OffreVoyageId);

        if (offre == null) return NotFound();
        model.Offre = offre;

        if (!ModelState.IsValid) return View(model);

        var client = await GetCurrentClientAsync();
        if (client == null)
        {
            TempData["Error"] = "Votre profil client n'a pas été trouvé. Veuillez contacter l'agence.";
            return RedirectToAction("Index", "Offres");
        }

        var result = await _reservationService.CreateReservationAsync(
            client.Id, model.OffreVoyageId, model.NombrePersonnes, model.Notes);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Details), new { id = result.Data!.Id });
    }

    [Authorize(Roles = "Admin,Agent")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirmer(int id)
    {
        var result = await _reservationService.ConfirmReservationAsync(id);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Annuler(int id)
    {
        var reservation = await _context.Reservations.FindAsync(id);
        if (reservation == null) return NotFound();

        if (!await CanAccessReservationAsync(reservation))
            return Forbid();

        var result = await _reservationService.CancelReservationAsync(id);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> ContratPdf(int id)
    {
        var reservation = await LoadReservationFullAsync(id);
        if (reservation == null) return NotFound();

        if (!await CanAccessReservationAsync(reservation))
            return Forbid();

        var pdfBytes = _pdfService.GenerateContratPdf(reservation);
        return File(pdfBytes, "application/pdf", $"Contrat_{reservation.Reference}.pdf");
    }

    [HttpGet]
    public async Task<IActionResult> FacturePdf(int id)
    {
        var reservation = await LoadReservationFullAsync(id);
        if (reservation == null) return NotFound();

        if (!await CanAccessReservationAsync(reservation))
            return Forbid();

        var pdfBytes = _pdfService.GenerateFacturePdf(reservation);
        return File(pdfBytes, "application/pdf", $"Facture_{reservation.Reference}.pdf");
    }

    private async Task<Reservation?> LoadReservationFullAsync(int id)
    {
        return await _context.Reservations
            .Include(r => r.Client)
            .Include(r => r.OffreVoyage)
                .ThenInclude(o => o!.Partenaire)
            .Include(r => r.Paiements)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    private async Task<bool> CanAccessReservationAsync(Reservation reservation)
    {
        if (IsStaff) return true;
        var client = await GetCurrentClientAsync();
        return client != null && reservation.ClientId == client.Id;
    }

    private async Task PopulateDropdownsAsync(int? selectedClientId = null, int? selectedOffreId = null)
    {
        var clients = await _context.Clients
            .OrderBy(c => c.Nom).ThenBy(c => c.Prenom)
            .Select(c => new { c.Id, Label = $"{c.Prenom} {c.Nom} ({c.CIN})" })
            .ToListAsync();

        var offresRaw = await _context.OffresVoyages
            .Where(o => o.Statut == StatutOffre.Ouverte && o.DateDepart > DateTime.Today)
            .OrderBy(o => o.DateDepart)
            .ToListAsync();

        var offres = offresRaw.Select(o => new
        {
            o.Id,
            Label = $"{o.Titre} — {o.DateDepart:dd/MM/yyyy} ({o.PrixUnitaire:N0} MAD | {o.PlacesDisponibles} pl. dispo)"
        }).ToList();

        ViewBag.ClientId = new SelectList(clients, "Id", "Label", selectedClientId);
        ViewBag.OffreVoyageId = new SelectList(offres, "Id", "Label", selectedOffreId);
        ViewBag.OffreMetaJson = System.Text.Json.JsonSerializer.Serialize(
            offresRaw.ToDictionary(o => o.Id.ToString(), o => new { prix = o.PrixUnitaire, places = o.PlacesDisponibles }));
    }
}
