using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgenceVoyage.Models;

public class Reservation
{
    public int Id { get; set; }

    [StringLength(30)]
    [Display(Name = "Référence")]
    public string Reference { get; set; } = string.Empty;

    [Required(ErrorMessage = "Veuillez sélectionner un client.")]
    [Display(Name = "Client")]
    public int ClientId { get; set; }
    public Client? Client { get; set; }

    [Required(ErrorMessage = "Veuillez sélectionner une offre de voyage.")]
    [Display(Name = "Offre de voyage")]
    public int OffreVoyageId { get; set; }
    public OffreVoyage? OffreVoyage { get; set; }

    [DataType(DataType.DateTime)]
    [Display(Name = "Date de réservation")]
    public DateTime DateReservation { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Le nombre de personnes est obligatoire.")]
    [Range(1, 50, ErrorMessage = "Le nombre de personnes doit être compris entre 1 et 50.")]
    [Display(Name = "Nombre de personnes")]
    public int NombrePersonnes { get; set; } = 1;

    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Montant total (MAD)")]
    public decimal MontantTotal { get; set; }

    [Display(Name = "Statut")]
    public StatutReservation Statut { get; set; } = StatutReservation.EnAttente;

    [StringLength(500)]
    [Display(Name = "Notes / Demandes particulières")]
    public string? Notes { get; set; }

    public ICollection<Paiement> Paiements { get; set; } = new List<Paiement>();

    [NotMapped]
    [Display(Name = "Montant payé (MAD)")]
    public decimal MontantPaye => Paiements
        .Where(p => p.Statut == StatutPaiement.Valide)
        .Sum(p => p.Montant);

    [NotMapped]
    [Display(Name = "Reste à payer (MAD)")]
    public decimal ResteAPayer => Math.Max(0, MontantTotal - MontantPaye);

    [NotMapped]
    public bool EstSoldee => MontantTotal > 0 && ResteAPayer == 0;
}
