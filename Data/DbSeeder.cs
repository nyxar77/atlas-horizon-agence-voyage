using AgenceVoyage.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AgenceVoyage.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await context.Database.MigrateAsync();

        string[] roles = { "Admin", "Agent", "Client" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        async Task<ApplicationUser> EnsureUserAsync(string email, string password, string role, string nom, string prenom)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    Nom = nom,
                    Prenom = prenom,
                    EmailConfirmed = true
                };
                var res = await userManager.CreateAsync(user, password);
                if (!res.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Erreur lors de la création de {email}: {string.Join(", ", res.Errors.Select(e => e.Description))}");
                }
            }

            if (!await userManager.IsInRoleAsync(user, role))
            {
                await userManager.AddToRoleAsync(user, role);
            }

            return user;
        }

        await EnsureUserAsync("admin@agence.ma", "Admin@123", "Admin", "Drissi", "Abderrahmane");
        await EnsureUserAsync("agent@agence.ma", "Agent@123", "Agent", "Mastari", "Zakaria");
        var clientUser = await EnsureUserAsync("client@agence.ma", "Client@123", "Client", "Bennani", "Salma");

        if (!await context.Partenaires.AnyAsync())
        {
            var partenaires = new List<Partenaire>
            {
                new()
                {
                    Nom = "Royal Air Maroc",
                    TypePartenaire = TypePartenaire.CompagnieAerienne,
                    Email = "partenaires@royalairmaroc.ma",
                    Telephone = "+212 522 48 97 97",
                    Ville = "Casablanca",
                    Pays = "Maroc",
                    EstActif = true
                },
                new()
                {
                    Nom = "Sofitel Bosphorus",
                    TypePartenaire = TypePartenaire.Hotel,
                    Email = "reservations@sofitel-istanbul.com",
                    Telephone = "+90 212 319 29 29",
                    Ville = "Istanbul",
                    Pays = "Turquie",
                    EstActif = true
                },
                new()
                {
                    Nom = "Atlas Desert Tours",
                    TypePartenaire = TypePartenaire.Excursion,
                    Email = "contact@atlasdesert.ma",
                    Telephone = "+212 524 44 12 80",
                    Ville = "Marrakech",
                    Pays = "Maroc",
                    EstActif = true
                },
                new()
                {
                    Nom = "Iberia Express",
                    TypePartenaire = TypePartenaire.CompagnieAerienne,
                    Email = "b2b@iberiaexpress.es",
                    Telephone = "+34 913 89 43 75",
                    Ville = "Madrid",
                    Pays = "Espagne",
                    EstActif = true
                },
                new()
                {
                    Nom = "Emirates Holidays",
                    TypePartenaire = TypePartenaire.Hotel,
                    Email = "agences@emiratesholidays.ae",
                    Telephone = "+971 4 303 48 88",
                    Ville = "Dubaï",
                    Pays = "Émirats Arabes Unis",
                    EstActif = true
                }
            };

            context.Partenaires.AddRange(partenaires);
            await context.SaveChangesAsync();
        }

        if (!await context.OffresVoyages.AnyAsync())
        {
            var partenaires = await context.Partenaires.OrderBy(p => p.Id).ToListAsync();
            var ram = partenaires[0];
            var sofitel = partenaires[1];
            var atlas = partenaires[2];
            var iberia = partenaires[3];
            var emirates = partenaires[4];

            var baseDate = DateTime.Today;

            var offres = new List<OffreVoyage>
            {
                new()
                {
                    Titre = "Escapade Impériale à Istanbul",
                    Destination = "Istanbul",
                    Pays = "Turquie",
                    Description = "Séjour 7 jours / 6 nuits en hôtel 5 étoiles au bord du Bosphore, vols directs A/R, transferts privés et visite guidée de Sainte-Sophie et du Grand Bazar.",
                    DateDepart = baseDate.AddDays(25),
                    DateRetour = baseDate.AddDays(32),
                    PrixUnitaire = 9800m,
                    PlacesTotales = 20,
                    PlacesDisponibles = 18,
                    Statut = StatutOffre.Ouverte,
                    PartenaireId = sofitel.Id
                },
                new()
                {
                    Titre = "Circuit Marrakech & Dunes de Merzouga",
                    Destination = "Marrakech - Merzouga",
                    Pays = "Maroc",
                    Description = "Circuit authentique de 5 jours à travers le Haut Atlas, Aït Ben Haddou, gorges du Dadès et nuit en bivouac de luxe sous les étoiles à Merzouga.",
                    DateDepart = baseDate.AddDays(18),
                    DateRetour = baseDate.AddDays(23),
                    PrixUnitaire = 4200m,
                    PlacesTotales = 16,
                    PlacesDisponibles = 13,
                    Statut = StatutOffre.Ouverte,
                    PartenaireId = atlas.Id
                },
                new()
                {
                    Titre = "Combiné Madrid & Barcelone",
                    Destination = "Madrid - Barcelone",
                    Pays = "Espagne",
                    Description = "Découverte culturelle de 6 jours en Espagne incluant vol A/R, train AVE Madrid-Barcelone, hébergement 4* petit-déjeuner compris.",
                    DateDepart = baseDate.AddDays(40),
                    DateRetour = baseDate.AddDays(46),
                    PrixUnitaire = 8500m,
                    PlacesTotales = 15,
                    PlacesDisponibles = 13,
                    Statut = StatutOffre.Ouverte,
                    PartenaireId = iberia.Id
                },
                new()
                {
                    Titre = "Dubaï Prestige & Safari Désert",
                    Destination = "Dubaï",
                    Pays = "Émirats Arabes Unis",
                    Description = "Séjour haut de gamme 6 jours / 5 nuits : Burj Khalifa, croisière Marina, safari 4x4 avec dîner bédouin et billet d'avion inclus.",
                    DateDepart = baseDate.AddDays(55),
                    DateRetour = baseDate.AddDays(61),
                    PrixUnitaire = 14500m,
                    PlacesTotales = 12,
                    PlacesDisponibles = 12,
                    Statut = StatutOffre.Ouverte,
                    PartenaireId = emirates.Id
                },
                new()
                {
                    Titre = "Évasion Lagune de Dakhla",
                    Destination = "Dakhla",
                    Pays = "Maroc",
                    Description = "Week-end prolongé de 4 jours en écolodge vue lagune, vol intérieur Royal Air Maroc inclus, excursion Dune Blanche et île du Dragon.",
                    DateDepart = baseDate.AddDays(30),
                    DateRetour = baseDate.AddDays(34),
                    PrixUnitaire = 5400m,
                    PlacesTotales = 10,
                    PlacesDisponibles = 10,
                    Statut = StatutOffre.Ouverte,
                    PartenaireId = ram.Id
                }
            };

            context.OffresVoyages.AddRange(offres);
            await context.SaveChangesAsync();
        }

        if (!await context.Clients.AnyAsync())
        {
            var clients = new List<Client>
            {
                new()
                {
                    Nom = "Bennani",
                    Prenom = "Salma",
                    Email = "client@agence.ma",
                    Telephone = "+212 661 23 45 67",
                    CIN = "BK458921",
                    NumeroPasseport = "MA8492014",
                    Adresse = "24 Boulevard d'Anfa, Casablanca",
                    DateInscription = DateTime.Today.AddDays(-20),
                    ApplicationUserId = clientUser.Id
                },
                new()
                {
                    Nom = "El Amrani",
                    Prenom = "Youssef",
                    Email = "youssef.elamrani@gmail.com",
                    Telephone = "+212 662 88 14 20",
                    CIN = "AA782314",
                    NumeroPasseport = "MA7721903",
                    Adresse = "12 Avenue Mohammed V, Rabat",
                    DateInscription = DateTime.Today.AddDays(-15)
                },
                new()
                {
                    Nom = "Tazi",
                    Prenom = "Kenza",
                    Email = "kenza.tazi@outlook.com",
                    Telephone = "+212 663 45 90 11",
                    CIN = "EE512098",
                    NumeroPasseport = "MA9103842",
                    Adresse = "88 Rue de la Liberté, Marrakech",
                    DateInscription = DateTime.Today.AddDays(-10)
                },
                new()
                {
                    Nom = "Chraibi",
                    Prenom = "Omar",
                    Email = "omar.chraibi@gmail.com",
                    Telephone = "+212 664 77 32 19",
                    CIN = "CD309184",
                    NumeroPasseport = "MA6632180",
                    Adresse = "5 Rue Imam Malik, Fès",
                    DateInscription = DateTime.Today.AddDays(-5)
                }
            };

            context.Clients.AddRange(clients);
            await context.SaveChangesAsync();
        }

        if (!await context.Reservations.AnyAsync())
        {
            var clients = await context.Clients.OrderBy(c => c.Id).ToListAsync();
            var offres = await context.OffresVoyages.OrderBy(o => o.Id).ToListAsync();

            var res1 = new Reservation
            {
                Reference = "RES-2026-0001",
                ClientId = clients[0].Id,
                OffreVoyageId = offres[0].Id,
                DateReservation = DateTime.Now.AddDays(-8),
                NombrePersonnes = 2,
                MontantTotal = offres[0].PrixUnitaire * 2,
                Statut = StatutReservation.Confirmee,
                Notes = "Chambre double vue Bosphore souhaitée."
            };

            var res2 = new Reservation
            {
                Reference = "RES-2026-0002",
                ClientId = clients[1].Id,
                OffreVoyageId = offres[1].Id,
                DateReservation = DateTime.Now.AddDays(-4),
                NombrePersonnes = 3,
                MontantTotal = offres[1].PrixUnitaire * 3,
                Statut = StatutReservation.EnAttente,
                Notes = "Acompte versé, solde prévu avant le départ."
            };

            var res3 = new Reservation
            {
                Reference = "RES-2026-0003",
                ClientId = clients[2].Id,
                OffreVoyageId = offres[2].Id,
                DateReservation = DateTime.Now.AddDays(-2),
                NombrePersonnes = 2,
                MontantTotal = offres[2].PrixUnitaire * 2,
                Statut = StatutReservation.Confirmee,
                Notes = "Demande de sièges côte à côte."
            };

            context.Reservations.AddRange(res1, res2, res3);
            await context.SaveChangesAsync();

            var paiements = new List<Paiement>
            {
                new()
                {
                    Reference = "PAY-2026-0001",
                    ReservationId = res1.Id,
                    Montant = res1.MontantTotal,
                    DatePaiement = DateTime.Now.AddDays(-7),
                    ModePaiement = ModePaiement.CarteBancaire,
                    Statut = StatutPaiement.Valide,
                    Remarque = "Règlement intégral par carte CMI"
                },
                new()
                {
                    Reference = "PAY-2026-0002",
                    ReservationId = res2.Id,
                    Montant = 5000m,
                    DatePaiement = DateTime.Now.AddDays(-3),
                    ModePaiement = ModePaiement.Virement,
                    Statut = StatutPaiement.Valide,
                    Remarque = "Acompte initial de 5 000 MAD"
                },
                new()
                {
                    Reference = "PAY-2026-0003",
                    ReservationId = res3.Id,
                    Montant = 10000m,
                    DatePaiement = DateTime.Now.AddDays(-2),
                    ModePaiement = ModePaiement.Virement,
                    Statut = StatutPaiement.Valide,
                    Remarque = "Premier versement"
                },
                new()
                {
                    Reference = "PAY-2026-0004",
                    ReservationId = res3.Id,
                    Montant = res3.MontantTotal - 10000m,
                    DatePaiement = DateTime.Now.AddDays(-1),
                    ModePaiement = ModePaiement.Especes,
                    Statut = StatutPaiement.Valide,
                    Remarque = "Solde réglé en agence"
                }
            };

            context.Paiements.AddRange(paiements);
            await context.SaveChangesAsync();
        }
    }
}
