using AgenceVoyage.Data;
using AgenceVoyage.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgenceVoyage.Controllers;

public class OffresController : Controller
{
    private readonly ApplicationDbContext _context;

    public OffresController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search, string? pays, decimal? prixMax, StatutOffre? statut, int? partenaireId)
    {
        var query = _context.OffresVoyages
            .Include(o => o.Partenaire)
            .AsQueryable();

        // Les visiteurs / clients voient par défaut les offres ouvertes sauf filtre explicite
        if (!User.IsInRole("Admin") && !User.IsInRole("Agent") && !statut.HasValue)
        {
            query = query.Where(o => o.Statut == StatutOffre.Ouverte || o.Statut == StatutOffre.Complete);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(o =>
                o.Titre.ToLower().Contains(term) ||
                o.Destination.ToLower().Contains(term) ||
                o.Description.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(pays))
        {
            var pTerm = pays.Trim().ToLower();
            query = query.Where(o => o.Pays.ToLower().Contains(pTerm));
        }

        if (prixMax.HasValue)
            query = query.Where(o => o.PrixUnitaire <= prixMax.Value);

        if (statut.HasValue)
            query = query.Where(o => o.Statut == statut.Value);

        if (partenaireId.HasValue)
            query = query.Where(o => o.PartenaireId == partenaireId.Value);

        ViewBag.Search = search;
        ViewBag.Pays = pays;
        ViewBag.PrixMax = prixMax;
        ViewBag.Statut = statut;
        ViewBag.PartenaireId = partenaireId;
        ViewBag.Partenaires = new SelectList(await _context.Partenaires.OrderBy(p => p.Nom).ToListAsync(), "Id", "Nom", partenaireId);

        var offres = await query.OrderBy(o => o.DateDepart).ToListAsync();
        return View(offres);
    }

    public async Task<IActionResult> Details(int id)
    {
        var offre = await _context.OffresVoyages
            .Include(o => o.Partenaire)
            .Include(o => o.Reservations)
                .ThenInclude(r => r.Client)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (offre == null) return NotFound();
        return View(offre);
    }

    [Authorize(Roles = "Admin,Agent")]
    public async Task<IActionResult> Create()
    {
        await PopulatePartenairesAsync();
        return View(new OffreVoyage());
    }

    [Authorize(Roles = "Admin,Agent")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OffreVoyage offre)
    {
        offre.PlacesDisponibles = offre.PlacesTotales;
        if (!ModelState.IsValid)
        {
            await PopulatePartenairesAsync(offre.PartenaireId);
            return View(offre);
        }

        _context.OffresVoyages.Add(offre);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Offre « {offre.Titre} » créée avec succès.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Agent")]
    public async Task<IActionResult> Edit(int id)
    {
        var offre = await _context.OffresVoyages.FindAsync(id);
        if (offre == null) return NotFound();
        await PopulatePartenairesAsync(offre.PartenaireId);
        return View(offre);
    }

    [Authorize(Roles = "Admin,Agent")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, OffreVoyage offre)
    {
        if (id != offre.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            await PopulatePartenairesAsync(offre.PartenaireId);
            return View(offre);
        }

        // Synchroniser le statut Complete / Ouverte selon les places disponibles
        if (offre.Statut == StatutOffre.Ouverte && offre.PlacesDisponibles == 0)
            offre.Statut = StatutOffre.Complete;
        else if (offre.Statut == StatutOffre.Complete && offre.PlacesDisponibles > 0)
            offre.Statut = StatutOffre.Ouverte;

        _context.Update(offre);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Offre « {offre.Titre} » mise à jour.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var offre = await _context.OffresVoyages
            .Include(o => o.Partenaire)
            .Include(o => o.Reservations)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (offre == null) return NotFound();
        return View(offre);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var offre = await _context.OffresVoyages
            .Include(o => o.Reservations)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (offre == null) return NotFound();

        if (offre.Reservations.Any())
        {
            TempData["Error"] = $"Impossible de supprimer l'offre « {offre.Titre} » car elle possède {offre.Reservations.Count} réservation(s).";
            return RedirectToAction(nameof(Index));
        }

        _context.OffresVoyages.Remove(offre);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Offre « {offre.Titre} » supprimée.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulatePartenairesAsync(int? selectedId = null)
    {
        var partenaires = await _context.Partenaires
            .Where(p => p.EstActif)
            .OrderBy(p => p.Nom)
            .ToListAsync();
        ViewBag.PartenaireId = new SelectList(partenaires, "Id", "Nom", selectedId);
    }
}
