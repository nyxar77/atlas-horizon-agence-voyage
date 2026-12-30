using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgenceVoyage.Models;

public class Client
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(80, MinimumLength = 2)]
    [Display(Name = "Nom")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [StringLength(80, MinimumLength = 2)]
    [Display(Name = "Prénom")]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'adresse email est obligatoire.")]
    [EmailAddress(ErrorMessage = "Adresse email invalide.")]
    [StringLength(150)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le numéro de téléphone est obligatoire.")]
    [Phone(ErrorMessage = "Format de téléphone invalide.")]
    [StringLength(30)]
    [Display(Name = "Téléphone")]
    public string Telephone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le numéro CIN est obligatoire.")]
    [StringLength(30)]
    [Display(Name = "CIN")]
    public string CIN { get; set; } = string.Empty;

    [StringLength(40)]
    [Display(Name = "N° Passeport")]
    public string? NumeroPasseport { get; set; }

    [StringLength(250)]
    [Display(Name = "Adresse")]
    public string? Adresse { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date d'inscription")]
    public DateTime DateInscription { get; set; } = DateTime.Today;

    public string? ApplicationUserId { get; set; }
    public ApplicationUser? ApplicationUser { get; set; }

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

    [NotMapped]
    public string NomComplet => $"{Prenom} {Nom}".Trim();
}
