using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace AgenceVoyage.Models;

public class ApplicationUser : IdentityUser
{
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(80)]
    [Display(Name = "Nom")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [StringLength(80)]
    [Display(Name = "Prénom")]
    public string Prenom { get; set; } = string.Empty;

    [Display(Name = "Date de création")]
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;

    [NotMapped]
    public string NomComplet => $"{Prenom} {Nom}".Trim();
}
