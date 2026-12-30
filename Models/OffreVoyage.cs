using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgenceVoyage.Models;

public class OffreVoyage : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le titre de l'offre est obligatoire.")]
    [StringLength(140, MinimumLength = 3, ErrorMessage = "Le titre doit contenir entre 3 et 140 caractères.")]
    [Display(Name = "Titre de l'offre")]
    public string Titre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La destination est obligatoire.")]
    [StringLength(100)]
    [Display(Name = "Destination")]
    public string Destination { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le pays est obligatoire.")]
    [StringLength(80)]
    [Display(Name = "Pays")]
    public string Pays { get; set; } = string.Empty;

    [Required(ErrorMessage = "La description est obligatoire.")]
    [StringLength(1500)]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "La date de départ est obligatoire.")]
    [DataType(DataType.Date)]
    [Display(Name = "Date de départ")]
    public DateTime DateDepart { get; set; } = DateTime.Today.AddDays(30);

    [Required(ErrorMessage = "La date de retour est obligatoire.")]
    [DataType(DataType.Date)]
    [Display(Name = "Date de retour")]
    public DateTime DateRetour { get; set; } = DateTime.Today.AddDays(37);

    [Required(ErrorMessage = "Le prix unitaire est obligatoire.")]
    [Range(100, 1000000, ErrorMessage = "Le prix unitaire doit être compris entre 100 et 1 000 000 MAD.")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Prix par personne (MAD)")]
    public decimal PrixUnitaire { get; set; }

    [Required(ErrorMessage = "Le nombre total de places est obligatoire.")]
    [Range(1, 500, ErrorMessage = "Le nombre de places doit être entre 1 et 500.")]
    [Display(Name = "Places totales")]
    public int PlacesTotales { get; set; } = 20;

    [Range(0, 500, ErrorMessage = "Les places disponibles doivent être positives.")]
    [Display(Name = "Places disponibles")]
    public int PlacesDisponibles { get; set; } = 20;

    [Display(Name = "Statut")]
    public StatutOffre Statut { get; set; } = StatutOffre.Ouverte;

    [Required(ErrorMessage = "Veuillez sélectionner un partenaire.")]
    [Display(Name = "Partenaire")]
    public int PartenaireId { get; set; }

    public Partenaire? Partenaire { get; set; }

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

    [NotMapped]
    public int DureeJours => Math.Max(1, (DateRetour.Date - DateDepart.Date).Days);

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DateRetour.Date <= DateDepart.Date)
        {
            yield return new ValidationResult(
                "La date de retour doit être strictement postérieure à la date de départ.",
                new[] { nameof(DateRetour) });
        }

        if (PlacesDisponibles > PlacesTotales)
        {
            yield return new ValidationResult(
                "Les places disponibles ne peuvent pas dépasser les places totales.",
                new[] { nameof(PlacesDisponibles) });
        }
    }
}
