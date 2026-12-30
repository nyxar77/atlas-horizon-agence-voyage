using AgenceVoyage.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace AgenceVoyage.Services;

public interface IPdfService
{
    byte[] GenerateContratPdf(Reservation reservation);
    byte[] GenerateFacturePdf(Reservation reservation);
}

public class PdfService : IPdfService
{
    private const string AgencyName = "ATLAS HORIZON VOYAGES";
    private const string AgencyTagline = "Agence de Voyages & Tourisme Agréée — Licence N° 42D/2026";
    private const string AgencyAddress = "45 Boulevard Zerktouni, 20100 Casablanca, Maroc";
    private const string AgencyContact = "Tél : +212 522 39 45 10  |  contact@atlashorizon.ma  |  ICE : 002849103000048";

    private static readonly string PrimaryHex = "#0F4C5C";
    private static readonly string AccentHex = "#1B7A6E";
    private static readonly string LightBgHex = "#F4F8F9";
    private static readonly string BorderHex = "#D6E2E5";

    public byte[] GenerateContratPdf(Reservation reservation)
    {
        var client = reservation.Client!;
        var offre = reservation.OffreVoyage!;
        var partenaire = offre.Partenaire;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(36);
                page.DefaultTextStyle(x => x.FontSize(10).FontColor("#1F2933"));

                page.Header().Element(c => BuildHeader(c, "CONTRAT DE VOYAGE", $"N° CTR-{reservation.Reference}", reservation.DateReservation));

                page.Content().PaddingVertical(14).Column(col =>
                {
                    col.Spacing(14);

                    // Parties contractantes
                    col.Item().Row(row =>
                    {
                        row.Spacing(14);
                        row.RelativeItem().Border(1).BorderColor(BorderHex).Background(LightBgHex).Padding(10).Column(box =>
                        {
                            box.Spacing(3);
                            box.Item().Text("LE CLIENT (VOYAGEUR)").Bold().FontSize(9).FontColor(PrimaryHex);
                            box.Item().Text(client.NomComplet).Bold().FontSize(11);
                            box.Item().Text($"CIN : {client.CIN}");
                            if (!string.IsNullOrWhiteSpace(client.NumeroPasseport))
                                box.Item().Text($"Passeport : {client.NumeroPasseport}");
                            box.Item().Text($"Email : {client.Email}");
                            box.Item().Text($"Téléphone : {client.Telephone}");
                            if (!string.IsNullOrWhiteSpace(client.Adresse))
                                box.Item().Text($"Adresse : {client.Adresse}");
                        });

                        row.RelativeItem().Border(1).BorderColor(BorderHex).Background(LightBgHex).Padding(10).Column(box =>
                        {
                            box.Spacing(3);
                            box.Item().Text("PRESTATION & PARTENAIRE").Bold().FontSize(9).FontColor(PrimaryHex);
                            box.Item().Text(offre.Titre).Bold().FontSize(11);
                            box.Item().Text($"Destination : {offre.Destination}, {offre.Pays}");
                            box.Item().Text($"Départ : {offre.DateDepart:dd/MM/yyyy}  →  Retour : {offre.DateRetour:dd/MM/yyyy}");
                            box.Item().Text($"Durée : {offre.DureeJours} jour(s)  |  Voyageurs : {reservation.NombrePersonnes}");
                            if (partenaire != null)
                                box.Item().Text($"Partenaire : {partenaire.Nom} ({partenaire.Ville})");
                            box.Item().Text($"Statut dossier : {FormatStatut(reservation.Statut)}").Bold().FontColor(AccentHex);
                        });
                    });

                    // Description du voyage
                    col.Item().Column(sec =>
                    {
                        sec.Spacing(4);
                        sec.Item().Text("1. OBJET ET DESCRIPTION DU SÉJOUR").Bold().FontSize(10.5f).FontColor(PrimaryHex);
                        sec.Item().Border(1).BorderColor(BorderHex).Padding(10).Text(offre.Description);
                    });

                    // Récapitulatif financier
                    col.Item().Column(sec =>
                    {
                        sec.Spacing(6);
                        sec.Item().Text("2. CONDITIONS TARIFAIRES").Bold().FontSize(10.5f).FontColor(PrimaryHex);
                        sec.Item().Table(table =>
                        {
                            table.ColumnsDefinition(cols =>
                            {
                                cols.RelativeColumn(4);
                                cols.RelativeColumn(1.5f);
                                cols.RelativeColumn(2);
                                cols.RelativeColumn(2);
                            });

                            table.Header(h =>
                            {
                                h.Cell().Background(PrimaryHex).Padding(6).Text("Désignation").FontColor(Colors.White).Bold();
                                h.Cell().Background(PrimaryHex).Padding(6).AlignCenter().Text("Voyageurs").FontColor(Colors.White).Bold();
                                h.Cell().Background(PrimaryHex).Padding(6).AlignRight().Text("Prix Unitaire").FontColor(Colors.White).Bold();
                                h.Cell().Background(PrimaryHex).Padding(6).AlignRight().Text("Montant Total").FontColor(Colors.White).Bold();
                            });

                            table.Cell().BorderBottom(1).BorderColor(BorderHex).Padding(6).Text($"{offre.Titre} ({offre.DateDepart:dd/MM/yyyy} - {offre.DateRetour:dd/MM/yyyy})");
                            table.Cell().BorderBottom(1).BorderColor(BorderHex).Padding(6).AlignCenter().Text(reservation.NombrePersonnes.ToString());
                            table.Cell().BorderBottom(1).BorderColor(BorderHex).Padding(6).AlignRight().Text($"{offre.PrixUnitaire:N2} MAD");
                            table.Cell().BorderBottom(1).BorderColor(BorderHex).Padding(6).AlignRight().Text($"{reservation.MontantTotal:N2} MAD").Bold();
                        });

                        sec.Item().AlignRight().PaddingTop(4).Column(tot =>
                        {
                            tot.Item().Text($"Total contractuel TTC : {reservation.MontantTotal:N2} MAD").Bold();
                            tot.Item().Text($"Montant déjà réglé : {reservation.MontantPaye:N2} MAD").FontColor(AccentHex);
                            tot.Item().Text($"Solde restant à payer : {reservation.ResteAPayer:N2} MAD").Bold();
                        });
                    });

                    // Conditions générales
                    col.Item().Column(sec =>
                    {
                        sec.Spacing(4);
                        sec.Item().Text("3. CONDITIONS GÉNÉRALES DE VENTE ET D'ANNULATION").Bold().FontSize(10.5f).FontColor(PrimaryHex);
                        sec.Item().Text("• Confirmation : La réservation devient définitive après encaissement intégral du montant convenu ou validation par un agent de l'agence.").FontSize(9);
                        sec.Item().Text("• Documents de voyage : Le client s'engage à disposer d'un passeport valide (au moins 6 mois après la date de retour) et des visas requis.").FontSize(9);
                        sec.Item().Text("• Annulation : Toute annulation doit être effectuée avant la date de départ. Les places sont restituées et les montants validés sont remboursés selon le barème de l'agence.").FontSize(9);
                        sec.Item().Text("• Responsabilité : L'agence agit en qualité d'intermédiaire auprès des partenaires hôteliers et compagnies aériennes mentionnés.").FontSize(9);
                    });

                    if (!string.IsNullOrWhiteSpace(reservation.Notes))
                    {
                        col.Item().Border(1).BorderColor(BorderHex).Background("#FFFDF5").Padding(8)
                            .Text($"Notes particulières : {reservation.Notes}").Italic().FontSize(9);
                    }

                    // Signatures
                    col.Item().PaddingTop(12).Row(row =>
                    {
                        row.Spacing(24);
                        row.RelativeItem().Border(1).BorderColor(BorderHex).Height(78).Padding(8).Column(sig =>
                        {
                            sig.Item().Text("Signature du Client").Bold().FontSize(9).FontColor(PrimaryHex);
                            sig.Item().Text("Précédée de la mention « Lu et approuvé »").FontSize(8).FontColor("#6B7280");
                        });
                        row.RelativeItem().Border(1).BorderColor(BorderHex).Height(78).Padding(8).Column(sig =>
                        {
                            sig.Item().Text($"Pour {AgencyName}").Bold().FontSize(9).FontColor(PrimaryHex);
                            sig.Item().Text($"Fait à Casablanca, le {DateTime.Now:dd/MM/yyyy}").FontSize(8).FontColor("#6B7280");
                        });
                    });
                });

                page.Footer().Element(BuildFooter);
            });
        }).GeneratePdf();
    }

    public byte[] GenerateFacturePdf(Reservation reservation)
    {
        var client = reservation.Client!;
        var offre = reservation.OffreVoyage!;
        var paiements = reservation.Paiements.OrderBy(p => p.DatePaiement).ToList();

        var statutFacture = reservation.Statut == StatutReservation.Annulee
            ? "ANNULÉE"
            : reservation.EstSoldee
                ? "SOLDÉE"
                : reservation.MontantPaye > 0 ? "PAIEMENT PARTIEL" : "EN ATTENTE DE PAIEMENT";

        var badgeColor = reservation.Statut == StatutReservation.Annulee
            ? "#B91C1C"
            : reservation.EstSoldee ? "#15803D" : "#B45309";

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(36);
                page.DefaultTextStyle(x => x.FontSize(10).FontColor("#1F2933"));

                page.Header().Element(c => BuildHeader(c, "FACTURE", $"N° FAC-{reservation.Reference}", DateTime.Now));

                page.Content().PaddingVertical(14).Column(col =>
                {
                    col.Spacing(14);

                    // Facturé à + Statut
                    col.Item().Row(row =>
                    {
                        row.RelativeItem(2).Border(1).BorderColor(BorderHex).Background(LightBgHex).Padding(10).Column(box =>
                        {
                            box.Spacing(3);
                            box.Item().Text("FACTURÉ À").Bold().FontSize(9).FontColor(PrimaryHex);
                            box.Item().Text(client.NomComplet).Bold().FontSize(11);
                            box.Item().Text($"CIN : {client.CIN}   |   Tél : {client.Telephone}");
                            box.Item().Text($"Email : {client.Email}");
                            if (!string.IsNullOrWhiteSpace(client.Adresse))
                                box.Item().Text(client.Adresse);
                        });

                        row.ConstantItem(14);

                        row.RelativeItem(1.3f).Border(1).BorderColor(BorderHex).Padding(10).Column(box =>
                        {
                            box.Spacing(5);
                            box.Item().Text("RÉFÉRENCE DOSSIER").Bold().FontSize(9).FontColor(PrimaryHex);
                            box.Item().Text(reservation.Reference).Bold().FontSize(11);
                            box.Item().Text($"Date réservation : {reservation.DateReservation:dd/MM/yyyy}").FontSize(9);
                            box.Item().PaddingTop(4).Background(badgeColor).PaddingVertical(4).PaddingHorizontal(8)
                                .AlignCenter().Text(statutFacture).Bold().FontSize(9).FontColor(Colors.White);
                        });
                    });

                    // Détail de la prestation
                    col.Item().Column(sec =>
                    {
                        sec.Spacing(6);
                        sec.Item().Text("DÉTAIL DE LA PRESTATION").Bold().FontSize(10.5f).FontColor(PrimaryHex);
                        sec.Item().Table(table =>
                        {
                            table.ColumnsDefinition(cols =>
                            {
                                cols.RelativeColumn(4);
                                cols.RelativeColumn(2.2f);
                                cols.RelativeColumn(1.2f);
                                cols.RelativeColumn(1.8f);
                                cols.RelativeColumn(2);
                            });

                            table.Header(h =>
                            {
                                h.Cell().Background(PrimaryHex).Padding(6).Text("Prestation").FontColor(Colors.White).Bold();
                                h.Cell().Background(PrimaryHex).Padding(6).Text("Période").FontColor(Colors.White).Bold();
                                h.Cell().Background(PrimaryHex).Padding(6).AlignCenter().Text("Qté").FontColor(Colors.White).Bold();
                                h.Cell().Background(PrimaryHex).Padding(6).AlignRight().Text("P.U. TTC").FontColor(Colors.White).Bold();
                                h.Cell().Background(PrimaryHex).Padding(6).AlignRight().Text("Total TTC").FontColor(Colors.White).Bold();
                            });

                            table.Cell().BorderBottom(1).BorderColor(BorderHex).Padding(6).Column(c =>
                            {
                                c.Item().Text(offre.Titre).Bold();
                                c.Item().Text($"{offre.Destination}, {offre.Pays}").FontSize(9).FontColor("#4B5563");
                            });
                            table.Cell().BorderBottom(1).BorderColor(BorderHex).Padding(6)
                                .Text($"{offre.DateDepart:dd/MM/yyyy}\nau {offre.DateRetour:dd/MM/yyyy}").FontSize(9);
                            table.Cell().BorderBottom(1).BorderColor(BorderHex).Padding(6).AlignCenter().Text($"{reservation.NombrePersonnes} pers.");
                            table.Cell().BorderBottom(1).BorderColor(BorderHex).Padding(6).AlignRight().Text($"{offre.PrixUnitaire:N2} MAD");
                            table.Cell().BorderBottom(1).BorderColor(BorderHex).Padding(6).AlignRight().Text($"{reservation.MontantTotal:N2} MAD").Bold();
                        });
                    });

                    // Historique des paiements
                    col.Item().Column(sec =>
                    {
                        sec.Spacing(6);
                        sec.Item().Text("HISTORIQUE DES RÈGLEMENTS").Bold().FontSize(10.5f).FontColor(PrimaryHex);

                        if (paiements.Count == 0)
                        {
                            sec.Item().Border(1).BorderColor(BorderHex).Padding(8)
                                .Text("Aucun règlement enregistré pour le moment.").Italic().FontColor("#6B7280");
                        }
                        else
                        {
                            sec.Item().Table(table =>
                            {
                                table.ColumnsDefinition(cols =>
                                {
                                    cols.RelativeColumn(2);
                                    cols.RelativeColumn(2);
                                    cols.RelativeColumn(2.2f);
                                    cols.RelativeColumn(1.6f);
                                    cols.RelativeColumn(2);
                                });

                                table.Header(h =>
                                {
                                    h.Cell().Background(AccentHex).Padding(5).Text("Réf. Paiement").FontColor(Colors.White).Bold().FontSize(9);
                                    h.Cell().Background(AccentHex).Padding(5).Text("Date").FontColor(Colors.White).Bold().FontSize(9);
                                    h.Cell().Background(AccentHex).Padding(5).Text("Mode").FontColor(Colors.White).Bold().FontSize(9);
                                    h.Cell().Background(AccentHex).Padding(5).Text("Statut").FontColor(Colors.White).Bold().FontSize(9);
                                    h.Cell().Background(AccentHex).Padding(5).AlignRight().Text("Montant").FontColor(Colors.White).Bold().FontSize(9);
                                });

                                foreach (var p in paiements)
                                {
                                    table.Cell().BorderBottom(1).BorderColor(BorderHex).Padding(5).Text(p.Reference).FontSize(9);
                                    table.Cell().BorderBottom(1).BorderColor(BorderHex).Padding(5).Text($"{p.DatePaiement:dd/MM/yyyy HH:mm}").FontSize(9);
                                    table.Cell().BorderBottom(1).BorderColor(BorderHex).Padding(5).Text(FormatMode(p.ModePaiement)).FontSize(9);
                                    table.Cell().BorderBottom(1).BorderColor(BorderHex).Padding(5).Text(p.Statut == StatutPaiement.Valide ? "Validé" : "Remboursé").FontSize(9);
                                    table.Cell().BorderBottom(1).BorderColor(BorderHex).Padding(5).AlignRight().Text($"{p.Montant:N2} MAD").FontSize(9);
                                }
                            });
                        }
                    });

                    // Bloc totaux
                    col.Item().AlignRight().Width(240).Border(1).BorderColor(PrimaryHex).Background(LightBgHex).Padding(10).Column(box =>
                    {
                        box.Spacing(4);
                        box.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Total TTC :");
                            r.ConstantItem(100).AlignRight().Text($"{reservation.MontantTotal:N2} MAD").Bold();
                        });
                        box.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Total encaissé :");
                            r.ConstantItem(100).AlignRight().Text($"{reservation.MontantPaye:N2} MAD").FontColor("#15803D").Bold();
                        });
                        box.Item().LineHorizontal(1).LineColor(PrimaryHex);
                        box.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Reste à payer :").Bold().FontSize(11).FontColor(PrimaryHex);
                            r.ConstantItem(100).AlignRight().Text($"{reservation.ResteAPayer:N2} MAD").Bold().FontSize(11).FontColor(PrimaryHex);
                        });
                    });

                    col.Item().PaddingTop(10).Text("Merci pour votre confiance. Document généré électroniquement par Atlas Horizon Voyages.")
                        .Italic().FontSize(9).FontColor("#6B7280");
                });

                page.Footer().Element(BuildFooter);
            });
        }).GeneratePdf();
    }

    private static void BuildHeader(IContainer container, string docTitle, string docRef, DateTime date)
    {
        container.BorderBottom(2).BorderColor(PrimaryHex).PaddingBottom(10).Row(row =>
        {
            row.RelativeItem().Column(left =>
            {
                left.Item().Text(AgencyName).Bold().FontSize(16).FontColor(PrimaryHex);
                left.Item().Text(AgencyTagline).FontSize(8.5f).FontColor(AccentHex);
                left.Item().Text(AgencyAddress).FontSize(8.5f).FontColor("#4B5563");
                left.Item().Text(AgencyContact).FontSize(8).FontColor("#6B7280");
            });

            row.ConstantItem(180).AlignRight().Column(right =>
            {
                right.Item().AlignRight().Text(docTitle).Bold().FontSize(15).FontColor(PrimaryHex);
                right.Item().AlignRight().Text(docRef).Bold().FontSize(10).FontColor(AccentHex);
                right.Item().AlignRight().Text($"Émis le {date:dd/MM/yyyy}").FontSize(9).FontColor("#4B5563");
            });
        });
    }

    private static void BuildFooter(IContainer container)
    {
        container.BorderTop(1).BorderColor(BorderHex).PaddingTop(6).Row(row =>
        {
            row.RelativeItem().Text($"{AgencyName} — {AgencyAddress}").FontSize(8).FontColor("#6B7280");
            row.ConstantItem(80).AlignRight().Text(x =>
            {
                x.Span("Page ").FontSize(8).FontColor("#6B7280");
                x.CurrentPageNumber().FontSize(8).FontColor("#6B7280");
                x.Span(" / ").FontSize(8).FontColor("#6B7280");
                x.TotalPages().FontSize(8).FontColor("#6B7280");
            });
        });
    }

    private static string FormatStatut(StatutReservation s) => s switch
    {
        StatutReservation.EnAttente => "En attente",
        StatutReservation.Confirmee => "Confirmée",
        StatutReservation.Annulee => "Annulée",
        _ => s.ToString()
    };

    private static string FormatMode(ModePaiement m) => m switch
    {
        ModePaiement.CarteBancaire => "Carte bancaire",
        ModePaiement.Virement => "Virement bancaire",
        ModePaiement.Especes => "Espèces",
        ModePaiement.Cheque => "Chèque",
        _ => m.ToString()
    };
}
