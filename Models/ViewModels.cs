using System.ComponentModel.DataAnnotations;

namespace AgenceVoyage.Models;

public class DashboardViewModel
{
    public int TotalClients { get; set; }
    public int TotalPartenairesActifs { get; set; }
    public int OffresOuvertes { get; set; }
    public int ReservationsConfirmees { get; set; }
    public int ReservationsEnAttente { get; set; }
    public decimal ChiffreAffairesEncaisse { get; set; }
    public decimal MontantEnAttente { get; set; }

    public List<OffreVoyage> OffresVedettes { get; set; } = new();
    public List<Reservation> DernieresReservations { get; set; } = new();
}

public class ClientBookingViewModel
{
    public int OffreVoyageId { get; set; }
    public OffreVoyage? Offre { get; set; }

    [Required(ErrorMessage = "Le nombre de personnes est obligatoire.")]
    [Range(1, 20, ErrorMessage = "Vous pouvez réserver pour 1 à 20 personnes.")]
    [Display(Name = "Nombre de voyageurs")]
    public int NombrePersonnes { get; set; } = 1;

    [StringLength(500)]
    [Display(Name = "Notes ou demandes spéciales")]
    public string? Notes { get; set; }
}

public class UserRoleViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string NomComplet { get; set; } = string.Empty;
    public string RoleActuel { get; set; } = string.Empty;
}

public class RegisterClientViewModel
{
    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [StringLength(80)]
    [Display(Name = "Prénom")]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(80)]
    [Display(Name = "Nom")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'email est obligatoire.")]
    [EmailAddress(ErrorMessage = "Email invalide.")]
    [Display(Name = "Adresse email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le téléphone est obligatoire.")]
    [Phone]
    [Display(Name = "Téléphone")]
    public string Telephone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le numéro CIN est obligatoire.")]
    [StringLength(30)]
    [Display(Name = "CIN")]
    public string CIN { get; set; } = string.Empty;

    [StringLength(40)]
    [Display(Name = "N° Passeport (optionnel)")]
    public string? NumeroPasseport { get; set; }

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Le mot de passe doit contenir au moins 6 caractères.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Veuillez confirmer le mot de passe.")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Les mots de passe ne correspondent pas.")]
    [Display(Name = "Confirmer le mot de passe")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class LoginViewModel
{
    [Required(ErrorMessage = "L'adresse email est obligatoire.")]
    [EmailAddress(ErrorMessage = "Email invalide.")]
    [Display(Name = "Adresse email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Se souvenir de moi")]
    public bool RememberMe { get; set; }
}
