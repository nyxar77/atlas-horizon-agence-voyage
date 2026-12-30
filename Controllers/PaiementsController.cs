using AgenceVoyage.Data;
using AgenceVoyage.Models;
using AgenceVoyage.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgenceVoyage.Controllers;

[Authorize(Roles = "Admin,Agent")]
public class PaiementsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IReservationService _reservationService;

    public PaiementsController(ApplicationDbContext context, IReservationService reservationService)
    {
        _context = context;
        _reservationService = reservationService;
    }

    public async Task<IActionResult> Index(string? search, ModePaiement? mode, StatutPaiement? statut)
    {
        var query = _context.Paiements
            .Include(p => p.Reservation)
                .ThenInclude(r => r!.Client)
            .Include(p => p.Reservation)
                .ThenInclude(r => r!.OffreVoyage)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(p =>
                p.Reference.ToLower().Contains(term) ||
                (p.Reservation != null && p.Reservation.Reference.ToLower().Contains(term)) ||
                (p.Reservation != null && p.Reservation.Client != null &&
                    (p.Reservation.Client.Nom.ToLower().Contains(term) || p.Reservation.Client.Prenom.ToLower().Contains(term))));
        }

        if (mode.HasValue)
            query = query.Where(p => p.ModePaiement == mode.Value);

        if (statut.HasValue)
            query = query.Where(p => p.Statut == statut.Value);

        ViewBag.Search = search;
        ViewBag.Mode = mode;
        ViewBag.Statut = statut;

        var list = await query.OrderByDescending(p => p.DatePaiement).ToListAsync();
        ViewBag.TotalValide = list.Where(p => p.Statut == StatutPaiement.Valide).Sum(p => p.Montant);
        return View(list);
    }

    public async Task<IActionResult> Create(int? reservationId)
    {
        await PopulateReservationsAsync(reservationId);
        decimal defaultMontant = 0;

        if (reservationId.HasValue)
        {
            var res = await _context.Reservations
                .Include(r => r.Paiements)
                .FirstOrDefaultAsync(r => r.Id == reservationId.Value);
            if (res != null)
                defaultMontant = res.ResteAPayer;
        }

        return View(new Paiement
        {
            ReservationId = reservationId ?? 0,
            Montant = defaultMontant > 0 ? defaultMontant : 1000m,
            ModePaiement = ModePaiement.CarteBancaire
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Paiement paiement)
    {
        ModelState.Remove(nameof(Paiement.Reference));

        if (!ModelState.IsValid)
        {
            await PopulateReservationsAsync(paiement.ReservationId);
            return View(paiement);
        }

        var result = await _reservationService.RecordPaymentAsync(
            paiement.ReservationId, paiement.Montant, paiement.ModePaiement, paiement.Remarque);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            await PopulateReservationsAsync(paiement.ReservationId);
            return View(paiement);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction("Details", "Reservations", new { id = paiement.ReservationId });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rembourser(int id)
    {
        var paiement = await _context.Paiements.FindAsync(id);
        if (paiement == null) return NotFound();

        if (paiement.Statut == StatutPaiement.Rembourse)
        {
            TempData["Error"] = "Ce paiement est déjà remboursé.";
            return RedirectToAction(nameof(Index));
        }

        paiement.Statut = StatutPaiement.Rembourse;
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Paiement {paiement.Reference} marqué comme remboursé.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateReservationsAsync(int? selectedId = null)
    {
        var active = await _context.Reservations
            .Include(r => r.Client)
            .Include(r => r.OffreVoyage)
            .Include(r => r.Paiements)
            .Where(r => r.Statut != StatutReservation.Annulee)
            .OrderByDescending(r => r.DateReservation)
            .ToListAsync();

        var unpaidList = active.Where(r => r.ResteAPayer > 0).ToList();

        var unpaid = unpaidList
            .Select(r => new
            {
                r.Id,
                Label = $"{r.Reference} — {r.Client?.NomComplet} ({r.OffreVoyage?.Destination}) | Reste : {r.ResteAPayer:N2} MAD"
            })
            .ToList();

        ViewBag.ReservationId = new SelectList(unpaid, "Id", "Label", selectedId);
        ViewBag.ResteMapJson = System.Text.Json.JsonSerializer.Serialize(
            unpaidList.ToDictionary(r => r.Id.ToString(), r => r.ResteAPayer));
    }
}
