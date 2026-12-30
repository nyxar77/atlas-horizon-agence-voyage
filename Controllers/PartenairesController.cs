using AgenceVoyage.Data;
using AgenceVoyage.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgenceVoyage.Controllers;

[Authorize(Roles = "Admin,Agent")]
public class PartenairesController : Controller
{
    private readonly ApplicationDbContext _context;

    public PartenairesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search, TypePartenaire? type, bool? actif)
    {
        var query = _context.Partenaires.Include(p => p.Offres).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(p =>
                p.Nom.ToLower().Contains(term) ||
                p.Ville.ToLower().Contains(term) ||
                p.Pays.ToLower().Contains(term) ||
                p.Email.ToLower().Contains(term));
        }

        if (type.HasValue)
            query = query.Where(p => p.TypePartenaire == type.Value);

        if (actif.HasValue)
            query = query.Where(p => p.EstActif == actif.Value);

        ViewBag.Search = search;
        ViewBag.Type = type;
        ViewBag.Actif = actif;

        var list = await query.OrderBy(p => p.Nom).ToListAsync();
        return View(list);
    }

    public async Task<IActionResult> Details(int id)
    {
        var partenaire = await _context.Partenaires
            .Include(p => p.Offres)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (partenaire == null) return NotFound();
        return View(partenaire);
    }

    public IActionResult Create()
    {
        return View(new Partenaire { EstActif = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Partenaire partenaire)
    {
        if (!ModelState.IsValid) return View(partenaire);

        _context.Partenaires.Add(partenaire);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Partenaire « {partenaire.Nom} » ajouté avec succès.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var partenaire = await _context.Partenaires.FindAsync(id);
        if (partenaire == null) return NotFound();
        return View(partenaire);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Partenaire partenaire)
    {
        if (id != partenaire.Id) return BadRequest();
        if (!ModelState.IsValid) return View(partenaire);

        _context.Update(partenaire);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Partenaire « {partenaire.Nom} » modifié avec succès.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var partenaire = await _context.Partenaires
            .Include(p => p.Offres)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (partenaire == null) return NotFound();
        return View(partenaire);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var partenaire = await _context.Partenaires
            .Include(p => p.Offres)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (partenaire == null) return NotFound();

        if (partenaire.Offres.Any())
        {
            TempData["Error"] = $"Impossible de supprimer « {partenaire.Nom} » car il est lié à {partenaire.Offres.Count} offre(s) de voyage.";
            return RedirectToAction(nameof(Index));
        }

        _context.Partenaires.Remove(partenaire);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Partenaire « {partenaire.Nom} » supprimé.";
        return RedirectToAction(nameof(Index));
    }
}
