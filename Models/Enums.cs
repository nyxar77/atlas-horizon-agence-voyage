using System.ComponentModel.DataAnnotations;

namespace AgenceVoyage.Models;

public enum TypePartenaire
{
    [Display(Name = "Hôtel")]
    Hotel = 1,

    [Display(Name = "Compagnie aérienne")]
    CompagnieAerienne = 2,

    [Display(Name = "Transport touristique")]
    Transport = 3,

    [Display(Name = "Excursions & Activités")]
    Excursion = 4,

    [Display(Name = "Assurance voyage")]
    Assurance = 5
}

public enum StatutOffre
{
    [Display(Name = "Ouverte")]
    Ouverte = 1,

    [Display(Name = "Complète")]
    Complete = 2,

    [Display(Name = "Clôturée")]
    Cloturee = 3,

    [Display(Name = "Annulée")]
    Annulee = 4
}

public enum StatutReservation
{
    [Display(Name = "En attente")]
    EnAttente = 1,

    [Display(Name = "Confirmée")]
    Confirmee = 2,

    [Display(Name = "Annulée")]
    Annulee = 3
}

public enum ModePaiement
{
    [Display(Name = "Carte bancaire")]
    CarteBancaire = 1,

    [Display(Name = "Virement bancaire")]
    Virement = 2,

    [Display(Name = "Espèces")]
    Especes = 3,

    [Display(Name = "Chèque")]
    Cheque = 4
}

public enum StatutPaiement
{
    [Display(Name = "Validé")]
    Valide = 1,

    [Display(Name = "Remboursé")]
    Rembourse = 2
}
