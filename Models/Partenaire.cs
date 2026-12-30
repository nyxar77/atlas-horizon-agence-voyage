using System.ComponentModel.DataAnnotations;

namespace AgenceVoyage.Models;

public class Partenaire
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom du partenaire est obligatoire.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Le nom doit contenir entre 2 et 120 caractères.")]
    [Display(Name = "Nom du partenaire")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le type de partenaire est obligatoire.")]
    [Display(Name = "Type")]
    public TypePartenaire TypePartenaire { get; set; }

    [Required(ErrorMessage = "L'adresse email est obligatoire.")]
    [EmailAddress(ErrorMessage = "Format d'adresse email invalide.")]
    [StringLength(150)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le numéro de téléphone est obligatoire.")]
    [Phone(ErrorMessage = "Format de téléphone invalide.")]
    [StringLength(30)]
    [Display(Name = "Téléphone")]
    public string Telephone { get; set; } = string.Empty;

    [Required(ErrorMessage = "La ville est obligatoire.")]
    [StringLength(80)]
    [Display(Name = "Ville")]
    public string Ville { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le pays est obligatoire.")]
    [StringLength(80)]
    [Display(Name = "Pays")]
    public string Pays { get; set; } = string.Empty;

    [Display(Name = "Partenaire actif")]
    public bool EstActif { get; set; } = true;

    public ICollection<OffreVoyage> Offres { get; set; } = new List<OffreVoyage>();
}
