using AgenceVoyage.Data;
using AgenceVoyage.Models;
using Microsoft.EntityFrameworkCore;

namespace AgenceVoyage.Services;

public record ServiceResult<T>(bool Success, string Message, T? Data = default);

public interface IReservationService
{
    Task<ServiceResult<Reservation>> CreateReservationAsync(int clientId, int offreVoyageId, int nombrePersonnes, string? notes);
    Task<ServiceResult<Reservation>> UpdateReservationAsync(int reservationId, int nombrePersonnes, string? notes);
    Task<ServiceResult<Reservation>> ConfirmReservationAsync(int reservationId);
    Task<ServiceResult<Reservation>> CancelReservationAsync(int reservationId);
    Task<ServiceResult<Paiement>> RecordPaymentAsync(int reservationId, decimal montant, ModePaiement modePaiement, string? remarque);
}

public class ReservationService : IReservationService
{
    private readonly ApplicationDbContext _context;

    public ReservationService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<Reservation>> CreateReservationAsync(
        int clientId, int offreVoyageId, int nombrePersonnes, string? notes)
    {
        if (nombrePersonnes < 1)
            return new(false, "Le nombre de personnes doit être au moins égal à 1.");

        var client = await _context.Clients.FindAsync(clientId);
        if (client == null)
            return new(false, "Client introuvable.");

        var offre = await _context.OffresVoyages.FindAsync(offreVoyageId);
        if (offre == null)
            return new(false, "Offre de voyage introuvable.");

        // Règle métier 1 : Vérification du statut et de la date de l'offre
        if (offre.Statut != StatutOffre.Ouverte)
            return new(false, $"Cette offre n'est pas ouverte à la réservation (statut actuel : {offre.Statut.GetDisplayName()}).");

        if (offre.DateDepart.Date <= DateTime.Today)
            return new(false, "Impossible de réserver une offre dont la date de départ est déjà passée ou aujourd'hui.");

        // Règle métier 2 : Vérification des disponibilités
        if (nombrePersonnes > offre.PlacesDisponibles)
            return new(false, $"Places insuffisantes : seulement {offre.PlacesDisponibles} place(s) disponible(s) pour cette offre.");

        // Règle métier 3 : Prévention des chevauchements de réservation pour le même client
        var chevauchement = await _context.Reservations
            .Include(r => r.OffreVoyage)
            .Where(r => r.ClientId == clientId && r.Statut != StatutReservation.Annulee)
            .Where(r => r.OffreVoyage != null
                && r.OffreVoyage.DateDepart < offre.DateRetour
                && offre.DateDepart < r.OffreVoyage.DateRetour)
            .FirstOrDefaultAsync();

        if (chevauchement != null)
        {
            return new(false,
                $"Chevauchement détecté : ce client possède déjà la réservation {chevauchement.Reference} " +
                $"({chevauchement.OffreVoyage?.Destination} du {chevauchement.OffreVoyage?.DateDepart:dd/MM/yyyy} " +
                $"au {chevauchement.OffreVoyage?.DateRetour:dd/MM/yyyy}).");
        }

        // Règle métier 4 : Calcul automatique du total côté serveur
        var montantTotal = offre.PrixUnitaire * nombrePersonnes;

        var year = DateTime.Now.Year;
        var count = await _context.Reservations.CountAsync() + 1;
        string reference;
        do
        {
            reference = $"RES-{year}-{count:D4}";
            count++;
        } while (await _context.Reservations.AnyAsync(r => r.Reference == reference));

        using var tx = await _context.Database.BeginTransactionAsync();

        var reservation = new Reservation
        {
            Reference = reference,
            ClientId = clientId,
            OffreVoyageId = offreVoyageId,
            DateReservation = DateTime.Now,
            NombrePersonnes = nombrePersonnes,
            MontantTotal = montantTotal,
            Statut = StatutReservation.EnAttente,
            Notes = notes
        };

        offre.PlacesDisponibles -= nombrePersonnes;
        if (offre.PlacesDisponibles == 0)
        {
            offre.Statut = StatutOffre.Complete;
        }

        _context.Reservations.Add(reservation);
        await _context.SaveChangesAsync();
        await tx.CommitAsync();

        return new(true, $"Réservation {reservation.Reference} créée avec succès ({montantTotal:N2} MAD).", reservation);
    }

    public async Task<ServiceResult<Reservation>> UpdateReservationAsync(int reservationId, int nombrePersonnes, string? notes)
    {
        if (nombrePersonnes < 1)
            return new(false, "Le nombre de personnes doit être au moins égal à 1.");

        var reservation = await _context.Reservations
            .Include(r => r.OffreVoyage)
            .Include(r => r.Paiements)
            .FirstOrDefaultAsync(r => r.Id == reservationId);

        if (reservation == null)
            return new(false, "Réservation introuvable.");

        if (reservation.Statut == StatutReservation.Annulee)
            return new(false, "Impossible de modifier une réservation annulée.");

        var offre = reservation.OffreVoyage!;
        var delta = nombrePersonnes - reservation.NombrePersonnes;

        if (delta > 0 && delta > offre.PlacesDisponibles)
            return new(false, $"Places insuffisantes : seulement {offre.PlacesDisponibles} place(s) supplémentaire(s) disponible(s).");

        var nouveauTotal = offre.PrixUnitaire * nombrePersonnes;
        if (nouveauTotal < reservation.MontantPaye)
            return new(false, $"Le nouveau montant total ({nouveauTotal:N2} MAD) ne peut pas être inférieur au montant déjà encaissé ({reservation.MontantPaye:N2} MAD).");

        using var tx = await _context.Database.BeginTransactionAsync();

        offre.PlacesDisponibles = Math.Min(offre.PlacesTotales, offre.PlacesDisponibles - delta);
        if (offre.PlacesDisponibles == 0 && offre.Statut == StatutOffre.Ouverte)
            offre.Statut = StatutOffre.Complete;
        else if (offre.PlacesDisponibles > 0 && offre.Statut == StatutOffre.Complete)
            offre.Statut = StatutOffre.Ouverte;

        reservation.NombrePersonnes = nombrePersonnes;
        reservation.MontantTotal = nouveauTotal;
        reservation.Notes = notes;

        if (reservation.ResteAPayer == 0 && reservation.Statut == StatutReservation.EnAttente)
            reservation.Statut = StatutReservation.Confirmee;

        await _context.SaveChangesAsync();
        await tx.CommitAsync();

        return new(true, $"Réservation {reservation.Reference} mise à jour ({nouveauTotal:N2} MAD).", reservation);
    }

    public async Task<ServiceResult<Reservation>> ConfirmReservationAsync(int reservationId)
    {
        var reservation = await _context.Reservations
            .Include(r => r.OffreVoyage)
            .FirstOrDefaultAsync(r => r.Id == reservationId);

        if (reservation == null)
            return new(false, "Réservation introuvable.");

        // Gestion des transitions de statut : seule une réservation EnAttente peut être confirmée
        if (reservation.Statut != StatutReservation.EnAttente)
            return new(false, $"Transition invalide : impossible de confirmer une réservation au statut « {reservation.Statut.GetDisplayName()} ».");

        reservation.Statut = StatutReservation.Confirmee;
        await _context.SaveChangesAsync();

        return new(true, $"La réservation {reservation.Reference} a été confirmée.", reservation);
    }

    public async Task<ServiceResult<Reservation>> CancelReservationAsync(int reservationId)
    {
        var reservation = await _context.Reservations
            .Include(r => r.OffreVoyage)
            .Include(r => r.Paiements)
            .FirstOrDefaultAsync(r => r.Id == reservationId);

        if (reservation == null)
            return new(false, "Réservation introuvable.");

        if (reservation.Statut == StatutReservation.Annulee)
            return new(false, "Cette réservation est déjà annulée.");

        if (reservation.OffreVoyage != null && reservation.OffreVoyage.DateDepart.Date <= DateTime.Today)
            return new(false, "Impossible d'annuler une réservation dont le départ a déjà eu lieu.");

        using var tx = await _context.Database.BeginTransactionAsync();

        reservation.Statut = StatutReservation.Annulee;

        // Restitution automatique des places disponibles sur l'offre
        if (reservation.OffreVoyage != null)
        {
            reservation.OffreVoyage.PlacesDisponibles = Math.Min(
                reservation.OffreVoyage.PlacesTotales,
                reservation.OffreVoyage.PlacesDisponibles + reservation.NombrePersonnes);

            if (reservation.OffreVoyage.Statut == StatutOffre.Complete && reservation.OffreVoyage.PlacesDisponibles > 0)
            {
                reservation.OffreVoyage.Statut = StatutOffre.Ouverte;
            }
        }

        // Passage automatique des paiements validés en statut Remboursé
        foreach (var p in reservation.Paiements.Where(p => p.Statut == StatutPaiement.Valide))
        {
            p.Statut = StatutPaiement.Rembourse;
        }

        await _context.SaveChangesAsync();
        await tx.CommitAsync();

        return new(true,
            $"La réservation {reservation.Reference} a été annulée, {reservation.NombrePersonnes} place(s) restituée(s).",
            reservation);
    }

    public async Task<ServiceResult<Paiement>> RecordPaymentAsync(
        int reservationId, decimal montant, ModePaiement modePaiement, string? remarque)
    {
        if (montant <= 0)
            return new(false, "Le montant du paiement doit être strictement positif.");

        var reservation = await _context.Reservations
            .Include(r => r.Paiements)
            .FirstOrDefaultAsync(r => r.Id == reservationId);

        if (reservation == null)
            return new(false, "Réservation introuvable.");

        if (reservation.Statut == StatutReservation.Annulee)
            return new(false, "Impossible d'enregistrer un paiement pour une réservation annulée.");

        var resteAPayer = reservation.ResteAPayer;
        if (resteAPayer <= 0)
            return new(false, "Cette réservation est déjà entièrement soldée.");

        if (montant > resteAPayer)
            return new(false, $"Le montant ({montant:N2} MAD) dépasse le reste à payer ({resteAPayer:N2} MAD).");

        var year = DateTime.Now.Year;
        var count = await _context.Paiements.CountAsync() + 1;
        string reference;
        do
        {
            reference = $"PAY-{year}-{count:D4}";
            count++;
        } while (await _context.Paiements.AnyAsync(p => p.Reference == reference));

        var paiement = new Paiement
        {
            Reference = reference,
            ReservationId = reservationId,
            Montant = montant,
            DatePaiement = DateTime.Now,
            ModePaiement = modePaiement,
            Statut = StatutPaiement.Valide,
            Remarque = remarque
        };

        _context.Paiements.Add(paiement);

        // Confirmation automatique si la réservation devient totalement soldée
        var nouveauReste = resteAPayer - montant;
        string extra = "";
        if (nouveauReste == 0 && reservation.Statut == StatutReservation.EnAttente)
        {
            reservation.Statut = StatutReservation.Confirmee;
            extra = " La réservation est désormais soldée et automatiquement confirmée.";
        }

        await _context.SaveChangesAsync();

        return new(true, $"Paiement {paiement.Reference} de {montant:N2} MAD enregistré.{extra}", paiement);
    }
}
