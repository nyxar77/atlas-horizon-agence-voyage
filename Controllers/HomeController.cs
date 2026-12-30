using System.Diagnostics;
using AgenceVoyage.Data;
using AgenceVoyage.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgenceVoyage.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var vm = new DashboardViewModel
        {
            OffresVedettes = await _context.OffresVoyages
                .Include(o => o.Partenaire)
                .Where(o => o.Statut == StatutOffre.Ouverte && o.DateDepart > DateTime.Today)
                .OrderBy(o => o.DateDepart)
                .Take(6)
                .ToListAsync()
        };

        if (User.IsInRole("Admin") || User.IsInRole("Agent"))
        {
            vm.TotalClients = await _context.Clients.CountAsync();
            vm.TotalPartenairesActifs = await _context.Partenaires.CountAsync(p => p.EstActif);
            vm.OffresOuvertes = await _context.OffresVoyages.CountAsync(o => o.Statut == StatutOffre.Ouverte);
            vm.ReservationsConfirmees = await _context.Reservations.CountAsync(r => r.Statut == StatutReservation.Confirmee);
            vm.ReservationsEnAttente = await _context.Reservations.CountAsync(r => r.Statut == StatutReservation.EnAttente);

            var paiementsValides = await _context.Paiements
                .Where(p => p.Statut == StatutPaiement.Valide)
                .Select(p => p.Montant)
                .ToListAsync();
            vm.ChiffreAffairesEncaisse = paiementsValides.Sum();

            var activeRes = await _context.Reservations
                .Include(r => r.Paiements)
                .Where(r => r.Statut != StatutReservation.Annulee)
                .ToListAsync();
            vm.MontantEnAttente = activeRes.Sum(r => r.ResteAPayer);

            vm.DernieresReservations = await _context.Reservations
                .Include(r => r.Client)
                .Include(r => r.OffreVoyage)
                .Include(r => r.Paiements)
                .OrderByDescending(r => r.DateReservation)
                .Take(6)
                .ToListAsync();
        }

        return View(vm);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
