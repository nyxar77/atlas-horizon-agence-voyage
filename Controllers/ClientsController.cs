using AgenceVoyage.Data;
using AgenceVoyage.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgenceVoyage.Controllers;

[Authorize(Roles = "Admin,Agent")]
public class ClientsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ClientsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.Clients
            .Include(c => c.Reservations)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(c =>
                c.Nom.ToLower().Contains(term) ||
                c.Prenom.ToLower().Contains(term) ||
                c.Email.ToLower().Contains(term) ||
                c.CIN.ToLower().Contains(term) ||
                c.Telephone.ToLower().Contains(term));
        }

        ViewBag.Search = search;
        var clients = await query.OrderBy(c => c.Nom).ThenBy(c => c.Prenom).ToListAsync();
        return View(clients);
    }

    public async Task<IActionResult> Details(int id)
    {
        var client = await _context.Clients
            .Include(c => c.Reservations)
                .ThenInclude(r => r.OffreVoyage)
            .Include(c => c.Reservations)
                .ThenInclude(r => r.Paiements)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (client == null) return NotFound();
        return View(client);
    }

    public IActionResult Create()
    {
        return View(new Client());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Client client)
    {
        if (await _context.Clients.AnyAsync(c => c.Email.ToLower() == client.Email.ToLower()))
        {
            ModelState.AddModelError(nameof(client.Email), "Un client avec cette adresse email existe déjà.");
        }

        if (!ModelState.IsValid) return View(client);

        client.DateInscription = DateTime.Today;
        _context.Clients.Add(client);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Client « {client.NomComplet} » ajouté avec succès.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var client = await _context.Clients.FindAsync(id);
        if (client == null) return NotFound();
        return View(client);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Client client)
    {
        if (id != client.Id) return BadRequest();

        if (await _context.Clients.AnyAsync(c => c.Id != id && c.Email.ToLower() == client.Email.ToLower()))
        {
            ModelState.AddModelError(nameof(client.Email), "Un autre client utilise déjà cette adresse email.");
        }

        if (!ModelState.IsValid) return View(client);

        var existing = await _context.Clients.FindAsync(id);
        if (existing == null) return NotFound();

        existing.Nom = client.Nom;
        existing.Prenom = client.Prenom;
        existing.Email = client.Email;
        existing.Telephone = client.Telephone;
        existing.CIN = client.CIN;
        existing.NumeroPasseport = client.NumeroPasseport;
        existing.Adresse = client.Adresse;

        await _context.SaveChangesAsync();
        TempData["Success"] = $"Fiche client « {existing.NomComplet} » mise à jour.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var client = await _context.Clients
            .Include(c => c.Reservations)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (client == null) return NotFound();
        return View(client);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var client = await _context.Clients
            .Include(c => c.Reservations)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (client == null) return NotFound();

        if (client.Reservations.Any())
        {
            TempData["Error"] = $"Impossible de supprimer {client.NomComplet} car il possède {client.Reservations.Count} réservation(s).";
            return RedirectToAction(nameof(Index));
        }

        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Client « {client.NomComplet} » supprimé.";
        return RedirectToAction(nameof(Index));
    }
}
