using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgenceVoyage.Models;

public class Paiement
{
    public int Id { get; set; }

    [StringLength(30)]
    [Display(Name = "Référence")]
    public string Reference { get; set; } = string.Empty;

    [Required(ErrorMessage = "Veuillez sélectionner une réservation.")]
    [Display(Name = "Réservation")]
    public int ReservationId { get; set; }
    public Reservation? Reservation { get; set; }

    [Required(ErrorMessage = "Le montant est obligatoire.")]
    [Range(1, 10000000, ErrorMessage = "Le montant doit être supérieur à 0.")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Montant (MAD)")]
    public decimal Montant { get; set; }

    [DataType(DataType.DateTime)]
    [Display(Name = "Date de paiement")]
    public DateTime DatePaiement { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Le mode de paiement est obligatoire.")]
    [Display(Name = "Mode de paiement")]
    public ModePaiement ModePaiement { get; set; } = ModePaiement.CarteBancaire;

    [Display(Name = "Statut")]
    public StatutPaiement Statut { get; set; } = StatutPaiement.Valide;

    [StringLength(250)]
    [Display(Name = "Remarque")]
    public string? Remarque { get; set; }
}
