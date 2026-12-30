// Rapport de Projet .NET — Atlas Horizon Voyages (EMSI 4IIR-G18)
#let emsi-dark = rgb("#006e3a")
#let emsi-mid = rgb("#008f4c")
#let emsi-teal = rgb("#0f4c5c")
#let emsi-bg = rgb("#eef7f2")
#let emsi-soft = rgb("#f6fbf8")
#let emsi-border = rgb("#cde5d6")
#let ink = rgb("#1f2933")
#let muted = rgb("#52606d")

#set document(
  title: "Rapport de Projet .NET — Atlas Horizon Voyages",
  author: "Abderrahmane Drissi, Zakaria Mastari, Anas Hadi, Ilyass Manlaykhaf",
)

#set text(
  font: "New Computer Modern",
  size: 10.2pt,
  fill: ink,
  lang: "fr",
)

#set par(
  justify: true,
  leading: 0.65em,
)

// =========================================================================
// PAGE 1 : PAGE DE GARDE OFFICIELLE DE RAPPORT DE PROJET EMSI
// =========================================================================
#page(
  paper: "a4",
  margin: (top: 1.4cm, bottom: 1.6cm, x: 2.1cm),
  header: none,
  footer: none,
  numbering: none,
)[
  // Bandeau supérieur vert EMSI
  #place(top + left, dx: -2.1cm, dy: -1.4cm, rect(width: 21cm, height: 8pt, fill: emsi-dark))

  // En-tête institutionnel avec Logo EMSI
  #align(center)[
    #image("emsi_logo.png", width: 72%)
    #v(0.7em)
    #line(length: 100%, stroke: 1.2pt + emsi-dark)
    #v(0.55em)
    #text(size: 10.5pt, weight: "semibold", fill: ink)[
      4#super[ème] Année Ingénierie Informatique et Réseaux (4IIR) — Groupe G18
    ] \
    #v(0.15em)
    #text(size: 9.8pt, fill: muted)[
      Module : Développement d'Applications Web avec .NET
    ]
  ]

  #v(1.2fr)

  // Bloc central du titre du projet
  #align(center)[
    #box(
      fill: emsi-bg,
      stroke: 0.8pt + emsi-border,
      inset: (x: 14pt, y: 5pt),
      radius: 12pt,
    )[
      #text(size: 9.5pt, weight: "bold", fill: emsi-dark, tracking: 1pt)[
        RAPPORT DE PROJET .NET
      ]
    ]
    #v(1.2em)
    #block(
      width: 100%,
      fill: emsi-soft,
      stroke: (left: 4.5pt + emsi-dark, rest: 0.7pt + emsi-border),
      inset: (x: 20pt, y: 22pt),
      radius: (right: 8pt, left: 2pt),
    )[
      #align(center)[
        #text(size: 22pt, weight: "bold", fill: emsi-dark)[
          Atlas Horizon Voyages
        ] \
        #v(0.45em)
        #text(size: 13pt, weight: "semibold", fill: emsi-teal, hyphenate: false)[
          Application Web de Gestion d'Agence de Voyage
        ] \
        #v(0.8em)
        #line(length: 55%, stroke: 0.7pt + emsi-border)
        #v(0.65em)
        #text(size: 9.5pt, fill: muted)[
          ASP.NET Core MVC (.NET 10)  •  Entity Framework Core  •  ASP.NET Core Identity  •  SQLite  •  QuestPDF
        ]
      ]
    ]
  ]

  #v(1.3fr)

  // Bloc membres & encadrement (répartition 100% égalitaire)
  #block(
    width: 100%,
    fill: white,
    stroke: 0.8pt + emsi-border,
    inset: (x: 18pt, y: 15pt),
    radius: 6pt,
  )[
    #grid(
      columns: (1.15fr, 1fr),
      gutter: 16pt,
      [
        #text(size: 9.5pt, weight: "bold", fill: emsi-dark, tracking: 0.5pt)[RÉALISÉ PAR]
        #v(0.45em)
        #set text(size: 10.5pt)
        • #text(weight: "medium")[Abderrahmane Drissi] \
        • #text(weight: "medium")[Zakaria Mastari] \
        • #text(weight: "medium")[Anas Hadi] \
        • #text(weight: "medium")[Ilyass Manlaykhaf]
      ],
      [
        #text(size: 9.5pt, weight: "bold", fill: emsi-dark, tracking: 0.5pt)[ENCADRÉ PAR]
        #v(0.45em)
        #text(size: 10.5pt, weight: "medium")[Mme. AIT BENNACER Fatima-Ezzahra]
        #v(1em)
        #text(size: 9.5pt, weight: "bold", fill: emsi-dark, tracking: 0.5pt)[FILIÈRE & GROUPE]
        #v(0.3em)
        #text(size: 9.8pt, fill: muted)[4IIR — Groupe G18]
      ],
    )
  ]

  #v(1fr)

  // Pied de page de garde
  #align(center)[
    #line(length: 100%, stroke: 0.8pt + emsi-border)
    #v(0.45em)
    #text(size: 9.5pt, weight: "semibold", fill: muted)[
      Année Universitaire : 2026 – 2027
    ]
  ]

  #place(bottom + left, dx: -2.1cm, dy: 1.6cm, rect(width: 21cm, height: 6pt, fill: emsi-mid))
]

// =========================================================================
// MISE EN PAGE DU CORPS DU RAPPORT
// =========================================================================
#set page(
  paper: "a4",
  margin: (top: 2.1cm, bottom: 2cm, x: 2cm),
  numbering: "1 / 1",
  number-align: right,
  header: [
    #set text(size: 8.3pt, fill: muted)
    #grid(
      columns: (1fr, 1fr),
      align: (left, right),
      [EMSI 4IIR-G18 — Projet .NET],
      [Atlas Horizon Voyages — Rapport de Projet],
    )
    #v(-0.5em)
    #line(length: 100%, stroke: 0.5pt + emsi-border)
  ],
)
#counter(page).update(1)

#set heading(numbering: "1.1.")

#show heading.where(level: 1): it => {
  v(0.6em)
  block(
    width: 100%,
    inset: (bottom: 5pt),
    stroke: (bottom: 1.4pt + emsi-dark),
    text(size: 13.5pt, weight: "bold", fill: emsi-dark, it),
  )
  v(0.35em)
}

#show heading.where(level: 2): it => {
  v(0.55em)
  text(size: 11pt, weight: "bold", fill: emsi-teal, it)
  v(0.2em)
}

#show heading.where(level: 3): it => {
  v(0.35em)
  text(size: 10.2pt, weight: "bold", fill: emsi-mid, it)
  v(0.1em)
}

#set raw(theme: "code_theme.tmTheme")

#show raw.where(block: true): it => block(
  width: 100%,
  fill: rgb("#f7f9fa"),
  stroke: (left: 3pt + emsi-teal, rest: 0.5pt + rgb("#d8e1e8")),
  inset: 8pt,
  radius: 4pt,
  breakable: false,
  text(size: 7.7pt, it),
)

#show outline.entry.where(level: 1): it => {
  v(0.25em, weak: true)
  strong(text(fill: emsi-dark, it))
}

#let note-box(title, body) = {
  block(
    width: 100%,
    fill: emsi-soft,
    stroke: (left: 3pt + emsi-dark, rest: 0.6pt + emsi-border),
    inset: 9pt,
    radius: 4pt,
    breakable: false,
  )[
    #text(weight: "bold", fill: emsi-dark)[#title]
    #v(0.25em)
    #body
  ]
  v(0.4em)
}

// =========================================================================
// PAGE 2 : TABLE DES MATIÈRES & LISTE DES FIGURES
// =========================================================================
#outline(
  title: [Table des matières],
  indent: 1.2em,
  depth: 3,
)

#v(1.2em)

#outline(
  title: [Liste des figures],
  target: figure.where(kind: image),
)

#pagebreak()

// =========================================================================
// CHAPITRE 1 : INTRODUCTION, CONTEXTE ET OBJECTIFS
// =========================================================================
= Introduction, contexte et objectifs

== Contexte et problématique

La gestion quotidienne d'une agence de voyage implique de coordonner en permanence plusieurs flux d'informations : le catalogue des séjours organisés, les prestataires partenaires (hôtels, compagnies aériennes, transporteurs, organisateurs d'excursions), les dossiers clients, la disponibilité des places, les encaissements multiples (acomptes, soldes, remboursements) ainsi que l'édition des documents contractuels et comptables.

Lorsque ce suivi est réalisé de façon manuelle ou dispersée (feuilles de calcul, documents Word édités à la main), plusieurs risques apparaissent rapidement : surréservation de places déjà vendues, double réservation d'un même client sur des dates incompatibles, erreurs dans le calcul du reste à payer, ou encore incohérences lors des annulations.

== Objectifs du projet

Dans le cadre du module *Développement .NET* en 4#super[ème] année IIR à l'EMSI, notre équipe a conçu et réalisé *Atlas Horizon Voyages*, une application web complète développée avec *ASP.NET Core MVC (.NET 10)*, *Entity Framework Core* et *SQLite*. Ses objectifs principaux sont :

- *Digitaliser l'ensemble des processus métier* : gestion des partenaires, des offres de voyage, des clients, des réservations et des paiements au sein d'une base de données relationnelle cohérente.
- *Sécuriser l'accès par rôles* avec *ASP.NET Core Identity* en distinguant un espace voyageur (`Client`), un back-office opérationnel (`Agent`) et un niveau d'administration (`Admin`).
- *Garantir l'intégrité des règles métier* : contrôle strict des places disponibles, prévention des chevauchements de dates pour un même client, gestion contrôlée des transitions de statut et calcul automatique des totaux et soldes.
- *Automatiser l'édition des documents officiels* : génération instantanée de *Contrats de voyage* et de *Factures détaillées* au format PDF grâce à *QuestPDF*.
- *Offrir une interface claire et exploitable* avec validation des formulaires, recherche multicritères, filtres persistants et tableau de bord synthétique.

== Organisation du groupe et répartition équitable du travail

Le projet a été mené de manière collaborative et équilibrée par les quatre membres du groupe *4IIR-G18*, chacun prenant en charge un lot complet (modèles, contrôleurs, vues et tests associés) :

#table(
  columns: (1.25fr, 2.75fr),
  inset: 7pt,
  stroke: 0.5pt + emsi-border,
  fill: (col, row) => if row == 0 { emsi-bg } else { white },
  [*Membre*], [*Modules et contributions*],
  [*Abderrahmane Drissi*], [Conception du contexte EF Core (`ApplicationDbContext`), migrations SQLite, jeu de données initial (`DbSeeder`), service de génération des Contrats & Factures PDF (`PdfService`) et structuration technique.],
  [*Zakaria Mastari*], [Authentification et autorisation avec ASP.NET Core Identity (`ApplicationUser`, `AccountController`, rôles `Admin`/`Agent`/`Client`), contrôle d'accès, page de gestion des utilisateurs et tableau de bord KPI (`HomeController`).],
  [*Anas Hadi*], [Gestion complète (CRUD) des partenaires (`PartenairesController`) et du catalogue des offres de voyage (`OffresController`), validation métier `IValidatableObject`, recherche et filtrage multicritères.],
  [*Ilyass Manlaykhaf*], [Gestion complète (CRUD) des clients (`ClientsController`), portail client « Mes réservations », moteur de règles métier des réservations et suivi des paiements (`ReservationService`, `ReservationsController`, `PaiementsController`).],
)

#pagebreak()

// =========================================================================
// CHAPITRE 2 : ANALYSE ET CONCEPTION
// =========================================================================
= Analyse et conception

== Acteurs et matrice des autorisations

L'application définit quatre profils d'utilisation, dont trois rôles authentifiés via ASP.NET Core Identity :

#table(
  columns: (2.2fr, 0.7fr, 0.7fr, 0.7fr, 0.7fr),
  inset: 6pt,
  stroke: 0.5pt + emsi-border,
  align: (left, center, center, center, center),
  fill: (col, row) => if row == 0 { emsi-bg } else { white },
  [*Fonctionnalité*], [*Visiteur*], [*Client*], [*Agent*], [*Admin*],
  [Consulter et filtrer le catalogue des offres], [Oui], [Oui], [Oui], [Oui],
  [Créer un compte client / Se connecter], [Oui], [Oui], [Oui], [Oui],
  [Réserver une offre pour soi-même], [—], [Oui], [—], [—],
  [Consulter / Annuler ses propres réservations], [—], [Oui], [Oui], [Oui],
  [Télécharger Contrat & Facture PDF (propres dossiers)], [—], [Oui], [Oui], [Oui],
  [Tableau de bord KPI et gestion Clients / Offres / Partenaires], [—], [—], [Oui], [Oui],
  [Créer, modifier et confirmer toute réservation], [—], [—], [Oui], [Oui],
  [Enregistrer des paiements et consulter l'historique], [—], [—], [Oui], [Oui],
  [Rembourser un paiement unitaire et suppressions définitives], [—], [—], [—], [Oui],
  [Gérer les utilisateurs et attribuer les rôles Identity], [—], [—], [—], [Oui],
)

== Diagramme de cas d'utilisation (UML)

Le diagramme de cas d'utilisation ci-dessous modélise les quatre acteurs et les relations de généralisation (`Client` hérite de `Visiteur` ; `Admin` hérite d'`Agent`) ainsi que le découpage fonctionnel du système :

#figure(
  image("uml_use_case.svg", width: 98%),
  caption: [Diagramme de cas d'utilisation complet d'Atlas Horizon Voyages.],
)

#pagebreak()

== Diagramme de classes (UML) et dictionnaire des données

Le modèle de données s'appuie sur cinq entités métier relationnelles reliées entre elles, complétées par `ApplicationUser` (extension d'`IdentityUser`). Un compte utilisateur de rôle `Client` est relié optionnellement à sa fiche `Client` par la clé étrangère `ApplicationUserId`.

#figure(
  image("uml_classes.svg", width: 100%),
  caption: [Diagramme de classes UML et relations Entity Framework Core.],
)

=== Dictionnaire synthétique des tables métier

#table(
  columns: (1.05fr, 1.55fr, 2.4fr),
  inset: 6pt,
  stroke: 0.5pt + emsi-border,
  fill: (col, row) => if row == 0 { emsi-bg } else { white },
  [*Table*], [*Clés et index*], [*Attributs principaux et contraintes*],
  [`Partenaires`], [`PK: Id`], [`Nom`, `TypePartenaire` (enum), `Email`, `Telephone`, `Ville`, `Pays`, `EstActif`. Suppression bloquée (`Restrict`) si des offres y sont liées.],
  [`OffresVoyages`], [`PK: Id`, `FK: PartenaireId`], [`Titre`, `Destination`, `Pays`, `Description`, `DateDepart`, `DateRetour` (`> DateDepart`), `PrixUnitaire`, `PlacesTotales`, `PlacesDisponibles` (`<= PlacesTotales`), `Statut`.],
  [`Clients`], [`PK: Id`, `UQ: Email`, `FK?: ApplicationUserId`], [`Nom`, `Prenom`, `Email`, `Telephone`, `CIN`, `NumeroPasseport`, `Adresse`, `DateInscription`. `DeleteBehavior.SetNull` si l'utilisateur Identity est supprimé.],
  [`Reservations`], [`PK: Id`, `UQ: Reference`, `FK: ClientId, OffreVoyageId`], [`Reference` (`RES-YYYY-XXXX`), `DateReservation`, `NombrePersonnes`, `MontantTotal`, `Statut` (`EnAttente`, `Confirmee`, `Annulee`), `Notes`. Propriétés calculées : `MontantPaye`, `ResteAPayer`, `EstSoldee`.],
  [`Paiements`], [`PK: Id`, `UQ: Reference`, `FK: ReservationId`], [`Reference` (`PAY-YYYY-XXXX`), `Montant`, `DatePaiement`, `ModePaiement` (Carte, Virement, Espèces, Chèque), `Statut` (`Valide`, `Rembourse`), `Remarque`.],
)

== Architecture applicative MVC et couche Services

L'application suit le patron *Modèle-Vue-Contrôleur (MVC)* enrichi d'une *couche Services* injectée par dépendance (`IReservationService`, `IPdfService`). Cette séparation évite d'alourdir les contrôleurs avec de la logique métier complexe et garantit que les règles critiques (disponibilités, chevauchements, transitions de statut, calculs financiers) sont appliquées de manière identique quel que soit le point d'entrée (portail `Client` ou back-office `Agent`/`Admin`).

#figure(
  image("architecture_mvc.svg", width: 98%),
  caption: [Architecture en couches de l'application Atlas Horizon Voyages.],
)

#pagebreak()

// =========================================================================
// CHAPITRE 3 : DOCUMENTATION TECHNIQUE DU CODE (PARTIE PRINCIPALE)
// =========================================================================
= Documentation technique du code

Cette partie constitue l'essentiel du rapport. Elle détaille la structure des fichiers et explique, fonctionnalité par fonctionnalité, le rôle des classes clés avec des extraits commentés pour permettre à tout développeur de reprendre, configurer ou étendre l'application.

== Arborescence complète du projet

#block(breakable: true)[
```text
AgenceVoyage/
├── AgenceVoyage.csproj               # Projet .NET 10 (EF Core, Identity, QuestPDF)
├── Program.cs                        # DI, Identity, SQLite, QuestPDF et seed auto
├── appsettings.json                  # Chaîne de connexion SQLite (DefaultConnection)
├── dotnet-tools.json                 # Outil local dotnet-ef 10.0.15
├── Properties/launchSettings.json    # Profils HTTP (5139) et HTTPS (7251)
├── Data/
│   ├── ApplicationDbContext.cs       # IdentityDbContext + 5 DbSets + Fluent API
│   └── DbSeeder.cs                   # Migration auto + rôles, comptes & données démo
├── Migrations/
│   └── 20261230170602_InitialCreate  # Migration initiale (Identity + 5 tables métier)
├── Models/
│   ├── ApplicationUser.cs            # Extension IdentityUser (Nom, Prenom)
│   ├── Enums.cs & EnumExtensions.cs  # Énumérations métier et libellés [Display]
│   ├── Partenaire.cs                 # Entité Partenaire + DataAnnotations
│   ├── OffreVoyage.cs                # Entité OffreVoyage + IValidatableObject
│   ├── Client.cs                     # Entité Client + lien ApplicationUser
│   ├── Reservation.cs                # Entité Reservation + MontantPaye/ResteAPayer
│   ├── Paiement.cs                   # Entité Paiement (Mode, Statut, Référence)
│   └── ViewModels.cs                 # Dashboard, Login, Register, Booking, UserRole
├── Services/
│   ├── ReservationService.cs         # IReservationService : 4 règles métier
│   └── PdfService.cs                 # IPdfService : Contrat & Facture PDF (QuestPDF)
├── Controllers/
│   ├── HomeController.cs             # Tableau de bord KPI & vitrine voyageur
│   ├── AccountController.cs          # Login, Register, Logout, gestion rôles Admin
│   ├── PartenairesController.cs      # CRUD Partenaires + filtres (type, statut)
│   ├── OffresController.cs           # Catalogue public + CRUD + filtres multicritères
│   ├── ClientsController.cs          # CRUD Clients + recherche + unicité email
│   ├── ReservationsController.cs     # CRUD Réservations, portail Client, PDFs
│   └── PaiementsController.cs        # Suivi paiements, règlement, remboursement Admin
└── Views/ & wwwroot/css/site.css     # Vues Razor Bootstrap 5 organisées par module
```
]

== Configuration, démarrage et initialisation de la base

*Fichiers concernés :* `appsettings.json`, `Program.cs`, `Data/DbSeeder.cs`.

Le fichier `appsettings.json` définit une base SQLite locale sans configuration serveur :

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=AgenceVoyage.db"
  }
}
```

Dans `Program.cs`, les services sont enregistrés dans le conteneur d'injection de dépendances : le contexte `ApplicationDbContext` configuré sur SQLite, ASP.NET Core Identity avec gestion des rôles et politique de mots de passe, le cookie d'authentification redirigeant vers `/Account/Login` et `/Account/AccessDenied`, ainsi que nos deux services métier (`IReservationService` et `IPdfService`). La licence communautaire de QuestPDF est initialisée avant la construction de l'application :

```cs
// Program.cs (extrait)
QuestPDF.Settings.License = LicenseType.Community;

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.User.RequireUniqueEmail = true;
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddScoped<IReservationService, ReservationService>();
builder.Services.AddScoped<IPdfService, PdfService>();

var app = builder.Build();
await DbSeeder.SeedAsync(app.Services);
```

Au démarrage, `DbSeeder.SeedAsync` est totalement *idempotent* : il applique automatiquement les migrations EF Core (`context.Database.MigrateAsync()`), garantit l'existence des trois rôles (`Admin`, `Agent`, `Client`) et des trois comptes de démonstration, puis insère un jeu de données réaliste (5 partenaires, 5 offres de voyage à dates futures, 4 clients, 3 réservations et 4 paiements) uniquement si les tables sont vides.

== Modèles, relations EF Core et validation

*Fichiers concernés :* `Data/ApplicationDbContext.cs`, `Models/OffreVoyage.cs`, `Models/Reservation.cs`, `Models/Enums.cs`, `Models/EnumExtensions.cs`.

=== Configuration Fluent API (`ApplicationDbContext.cs`)

`ApplicationDbContext` hérite d'`IdentityDbContext<ApplicationUser>`, ce qui regroupe les tables d'authentification (`AspNetUsers`, `AspNetRoles`, etc.) et les tables métier dans la même base relationnelle. Dans `OnModelCreating`, les contraintes d'intégrité référentielle et les index uniques sont déclarés explicitement :

```cs
// Data/ApplicationDbContext.cs (extrait)
builder.Entity<Client>().HasIndex(c => c.Email).IsUnique();
builder.Entity<Reservation>().HasIndex(r => r.Reference).IsUnique();
builder.Entity<Paiement>().HasIndex(p => p.Reference).IsUnique();

builder.Entity<OffreVoyage>()
    .HasOne(o => o.Partenaire).WithMany(p => p.Offres)
    .HasForeignKey(o => o.PartenaireId)
    .OnDelete(DeleteBehavior.Restrict);

builder.Entity<Reservation>()
    .HasOne(r => r.Client).WithMany(c => c.Reservations)
    .HasForeignKey(r => r.ClientId)
    .OnDelete(DeleteBehavior.Restrict);

builder.Entity<Paiement>()
    .HasOne(p => p.Reservation).WithMany(r => r.Paiements)
    .HasForeignKey(p => p.ReservationId)
    .OnDelete(DeleteBehavior.Cascade);
```

=== Validation croisée (`IValidatableObject`) et propriétés calculées

En plus des attributs `DataAnnotations` (`[Required]`, `[Range]`, `[EmailAddress]`, `[Phone]`, `[StringLength]`), l'entité `OffreVoyage` implémente `IValidatableObject` pour contrôler des règles portant sur plusieurs propriétés simultanément :

```cs
// Models/OffreVoyage.cs (extrait)
public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
{
    if (DateRetour.Date <= DateDepart.Date)
        yield return new ValidationResult(
            "La date de retour doit être strictement postérieure à la date de départ.",
            new[] { nameof(DateRetour) });

    if (PlacesDisponibles > PlacesTotales)
        yield return new ValidationResult(
            "Les places disponibles ne peuvent pas dépasser les places totales.",
            new[] { nameof(PlacesDisponibles) });
}
```

Sur `Reservation`, les indicateurs financiers ne sont pas dupliqués en base pour éviter toute désynchronisation : ils sont calculés dynamiquement en `[NotMapped]` à partir des paiements au statut `Valide` :

```cs
// Models/Reservation.cs (extrait)
[NotMapped]
public decimal MontantPaye => Paiements
    .Where(p => p.Statut == StatutPaiement.Valide).Sum(p => p.Montant);

[NotMapped]
public decimal ResteAPayer => Math.Max(0, MontantTotal - MontantPaye);

[NotMapped]
public bool EstSoldee => MontantTotal > 0 && ResteAPayer == 0;
```

Enfin, la classe utilitaire `EnumExtensions.GetDisplayName()` exploite l'attribut `[Display(Name = "...")]` défini sur chaque valeur de `Enums.cs` pour afficher des libellés français accentués dans toute l'interface (`Confirmée`, `En attente`, `Compagnie aérienne`, `Carte bancaire`, `Remboursé`).

== Authentification, autorisation et isolation des données

*Fichiers concernés :* `Controllers/AccountController.cs`, `Controllers/ReservationsController.cs`, `Views/Account/Login.cshtml`, `Views/Account/Users.cshtml`.

L'authentification et les rôles reposent sur `UserManager<ApplicationUser>` et `SignInManager<ApplicationUser>`. Les fonctionnalités sensibles sont protégées à deux niveaux :

1. *Protection déclarative par rôle :* `[Authorize(Roles = "Admin,Agent")]` sur les contrôleurs de gestion (`Clients`, `Partenaires`, `Paiements`), et `[Authorize(Roles = "Admin")]` sur les actions de suppression, de remboursement unitaire et de gestion des rôles (`/Account/Users`).
2. *Liaison compte / fiche client et isolation :* lors de l'inscription sur `/Account/Register`, un compte `ApplicationUser` au rôle `Client` est créé et associé automatiquement à une fiche `Client` en base (ou relié à une fiche existante portant le même e-mail). Sur `/Reservations/Details`, `/Annuler`, `/ContratPdf` et `/FacturePdf`, la méthode `CanAccessReservationAsync` garantit qu'un client ne peut consulter que ses propres dossiers :

```cs
// Controllers/ReservationsController.cs (extrait)
private async Task<bool> CanAccessReservationAsync(Reservation reservation)
{
    if (IsStaff) return true;
    var client = await GetCurrentClientAsync();
    return client != null && reservation.ClientId == client.Id;
}
```

Sur `Views/Account/Login.cshtml`, trois boutons d'accès rapide (`Admin`, `Agent`, `Client`) pré-remplissent les champs de connexion côté client en JavaScript afin de fluidifier les tests et la démonstration en soutenance, sans contourner le formulaire ni la validation anti-CSRF (`[ValidateAntiForgeryToken]`).

== Moteur de règles métier (`Services/ReservationService.cs`)

*Fichiers concernés :* `Services/ReservationService.cs`.

Le service `ReservationService` retourne un type résultat uniforme `ServiceResult<T>(bool Success, string Message, T? Data)` qui permet aux contrôleurs d'afficher directement des messages d'erreur ou de succès explicites dans l'interface. Toutes les opérations critiques s'exécutent dans une transaction SQLite (`BeginTransactionAsync`).

=== Règles 1, 2 et 4 : Création d'une réservation (`CreateReservationAsync`)

Avant d'enregistrer une réservation, le service exécute quatre vérifications séquentielles :
1. L'offre existe, son statut est `Ouverte` et sa date de départ est strictement future.
2. *Disponibilités :* `nombrePersonnes <= offre.PlacesDisponibles`.
3. *Prévention des chevauchements :* recherche d'une réservation active (`Statut != Annulee`) du même client dont l'intervalle `[DateDepart, DateRetour]` intersecte celui de l'offre demandée (`A.Depart < B.Retour && B.Depart < A.Retour`).
4. *Calcul serveur du total et décrémentation :* `MontantTotal = offre.PrixUnitaire * nombrePersonnes`, génération d'une référence unique `RES-YYYY-XXXX`, décrémentation de `PlacesDisponibles` et bascule automatique de l'offre en statut `Complete` si `PlacesDisponibles == 0`.

```cs
// Services/ReservationService.cs (extrait CreateReservationAsync)
if (nombrePersonnes > offre.PlacesDisponibles)
    return new(false, $"Places insuffisantes : seulement {offre.PlacesDisponibles} place(s) disponible(s).");

var chevauchement = await _context.Reservations
    .Include(r => r.OffreVoyage)
    .Where(r => r.ClientId == clientId && r.Statut != StatutReservation.Annulee)
    .Where(r => r.OffreVoyage != null
        && r.OffreVoyage.DateDepart < offre.DateRetour
        && offre.DateDepart < r.OffreVoyage.DateRetour)
    .FirstOrDefaultAsync();

if (chevauchement != null)
    return new(false, $"Chevauchement détecté : ce client possède déjà {chevauchement.Reference}.");

using var tx = await _context.Database.BeginTransactionAsync();
var montantTotal = offre.PrixUnitaire * nombrePersonnes;
offre.PlacesDisponibles -= nombrePersonnes;
if (offre.PlacesDisponibles == 0) offre.Statut = StatutOffre.Complete;
// Ajout de la réservation, SaveChangesAsync et CommitAsync
```

=== Règle 3 : Modification, confirmation et annulation (`Update`, `Confirm`, `Cancel`)

- `UpdateReservationAsync` autorise un `Agent`/`Admin` à modifier le nombre de voyageurs d'une réservation non annulée : il calcule l'écart `delta`, vérifie les places supplémentaires si `delta > 0`, empêche le nouveau total de descendre sous le montant déjà encaissé et réajuste automatiquement `PlacesDisponibles`.
- `ConfirmReservationAsync` impose la transition stricte `EnAttente → Confirmee`.
- `CancelReservationAsync` bloque l'annulation si la réservation est déjà annulée ou si le départ a déjà eu lieu. Dans une transaction, elle passe le statut à `Annulee`, restitue `NombrePersonnes` sur `OffreVoyage`, ré-ouvre l'offre si elle était `Complete`, et passe tous les paiements `Valide` associés en statut `Rembourse` :

```cs
// Services/ReservationService.cs (extrait CancelReservationAsync)
reservation.Statut = StatutReservation.Annulee;

if (reservation.OffreVoyage != null)
{
    reservation.OffreVoyage.PlacesDisponibles = Math.Min(
        reservation.OffreVoyage.PlacesTotales,
        reservation.OffreVoyage.PlacesDisponibles + reservation.NombrePersonnes);

    if (reservation.OffreVoyage.Statut == StatutOffre.Complete && reservation.OffreVoyage.PlacesDisponibles > 0)
        reservation.OffreVoyage.Statut = StatutOffre.Ouverte;
}

foreach (var p in reservation.Paiements.Where(p => p.Statut == StatutPaiement.Valide))
    p.Statut = StatutPaiement.Rembourse;
```

=== Contrôle des paiements et auto-confirmation (`RecordPaymentAsync`)

`RecordPaymentAsync` refuse tout paiement sur une réservation annulée, déjà soldée ou dont le montant dépasse `ResteAPayer`. Si le versement solde exactement la réservation (`resteAPayer - montant == 0`) et qu'elle était `EnAttente`, le statut bascule automatiquement vers `Confirmee` :

```cs
// Services/ReservationService.cs (extrait RecordPaymentAsync)
if (montant > resteAPayer)
    return new(false, $"Le montant ({montant:N2} MAD) dépasse le reste à payer ({resteAPayer:N2} MAD).");

_context.Paiements.Add(paiement);

if (resteAPayer - montant == 0 && reservation.Statut == StatutReservation.EnAttente)
    reservation.Statut = StatutReservation.Confirmee;

await _context.SaveChangesAsync();
```

== Contrôleurs CRUD, recherche, filtrage et ergonomie

*Fichiers concernés :* `PartenairesController.cs`, `OffresController.cs`, `ClientsController.cs`, `ReservationsController.cs`, `PaiementsController.cs` et leurs vues Razor.

Chaque liste dispose d'un formulaire de filtrage en méthode `GET` combinant plusieurs critères traduits en requêtes SQL paramétrées par Entity Framework Core (via `IQueryable<T>`), et conservant l'état des filtres sélectionnés après soumission :

- *Offres (`OffresController.Index`) :* recherche par mot-clé (`Titre`, `Destination`, `Description`), pays, prix maximum, partenaire et statut (les visiteurs voient par défaut les offres ouvertes/complètes).
- *Partenaires (`PartenairesController.Index`) :* recherche texte (`Nom`, `Ville`, `Pays`, `Email`), type de partenaire et statut actif/inactif.
- *Clients (`ClientsController.Index`) :* recherche sur `Nom`, `Prenom`, `Email`, `CIN` et `Telephone` + contrôle d'unicité de l'e-mail à la création et à l'édition.
- *Réservations et Paiements :* filtrage par référence, nom client, destination, statut et mode de paiement. Côté interface, `Reservations/Create` et `Reserver` affichent une *estimation dynamique en temps réel* du montant total, et `Paiements/Create` pré-remplit automatiquement le champ `Montant` avec le `ResteAPayer` du dossier sélectionné (avec bouton « Solder le reste »).

```cs
// Controllers/OffresController.cs (extrait du filtrage multicritères)
var query = _context.OffresVoyages.Include(o => o.Partenaire).AsQueryable();

if (!string.IsNullOrWhiteSpace(search))
{
    var term = search.Trim().ToLower();
    query = query.Where(o => o.Titre.ToLower().Contains(term)
        || o.Destination.ToLower().Contains(term)
        || o.Description.ToLower().Contains(term));
}
if (!string.IsNullOrWhiteSpace(pays))
    query = query.Where(o => o.Pays.ToLower().Contains(pays.Trim().ToLower()));
if (prixMax.HasValue) query = query.Where(o => o.PrixUnitaire <= prixMax.Value);
if (statut.HasValue) query = query.Where(o => o.Statut == statut.Value);
if (partenaireId.HasValue) query = query.Where(o => o.PartenaireId == partenaireId.Value);
```

== Génération des Contrats et Factures en PDF

*Fichiers concernés :* `Services/PdfService.cs`, `Controllers/ReservationsController.cs` (`ContratPdf`, `FacturePdf`).

La génération des documents PDF repose sur *QuestPDF* (API déclarative C\# compilant directement vers un flux binaire PDF A4 sans dépendre d'un navigateur headless). Le service expose deux méthodes :

- `GenerateContratPdf(Reservation)` : génère un contrat de voyage numéroté `CTR-RES-YYYY-XXXX` comportant l'en-tête officiel de l'agence (licence, ICE, adresse), deux encadrés récapitulatifs (identité complète du client avec CIN/passeport, détails du séjour et partenaire), le descriptif du voyage, le tableau tarifaire TTC, les conditions générales de vente/annulation et deux zones de signature.
- `GenerateFacturePdf(Reservation)` : génère une facture numérotée `FAC-RES-YYYY-XXXX` avec badge coloré dynamique (`SOLDÉE` en vert, `PAIEMENT PARTIEL` ou `EN ATTENTE` en ambre, `ANNULÉE` en rouge), détail de la prestation, tableau complet de l'historique des règlements et bloc récapitulatif (`Total TTC`, `Total encaissé`, `Reste à payer`).

```cs
// Controllers/ReservationsController.cs (téléchargement sécurisé des PDF)
[HttpGet]
public async Task<IActionResult> FacturePdf(int id)
{
    var reservation = await LoadReservationFullAsync(id);
    if (reservation == null) return NotFound();
    if (!await CanAccessReservationAsync(reservation)) return Forbid();

    var pdfBytes = _pdfService.GenerateFacturePdf(reservation);
    return File(pdfBytes, "application/pdf", $"Facture_{reservation.Reference}.pdf");
}
```

// =========================================================================
// CHAPITRE 4 : VERSIONS, CONFIGURATION ET GUIDE D'EXÉCUTION
// =========================================================================
= Versions, configuration et exécution

== Environnement et versions des packages

#table(
  columns: (2.45fr, 0.85fr, 1.7fr),
  inset: 6.5pt,
  stroke: 0.5pt + emsi-border,
  fill: (col, row) => if row == 0 { emsi-bg } else { white },
  [*Composant / Package NuGet*], [*Version*], [*Rôle*],
  [.NET SDK / TargetFramework (`net10.0`)], [`10.0.405`], [Plateforme ASP.NET Core MVC],
  [#text(size: 8.5pt)[`Microsoft.EntityFrameworkCore` / `.Sqlite`]], [`10.0.15`], [ORM EF Core et pilote SQLite],
  [#text(size: 8.2pt)[`Microsoft.AspNetCore.Identity.EntityFrameworkCore`]], [`10.0.15`], [Authentification, rôles et utilisateurs],
  [#text(size: 8.5pt)[`Microsoft.EntityFrameworkCore.Tools` / `Design`]], [`10.0.15`], [Gestion des migrations EF Core],
  [`QuestPDF`], [`2026.9.2`], [Génération Contrats & Factures PDF],
  [`dotnet-ef` (outil local `dotnet-tools.json`)], [`10.0.15`], [CLI migrations base de données],
  [Base de données & Front-end], [SQLite 3 / BS 5], [Stockage local `AgenceVoyage.db` & UI],
)

== Paramètres à configurer

- *Chaîne de connexion (`appsettings.json`) :* `ConnectionStrings:DefaultConnection` pointe vers `Data Source=AgenceVoyage.db`. Ce fichier SQLite est créé automatiquement à la racine du projet au premier lancement.
- *Ports d'écoute (`Properties/launchSettings.json`) :* profil `http` sur `http://localhost:5139` et profil `https` sur `https://localhost:7251`.
- *Licence QuestPDF (`Program.cs`) :* configurée via `QuestPDF.Settings.License = LicenseType.Community;` (utilisation gratuite en cadre académique/open-source).

== Étapes pour configurer et lancer l'application

=== Lancement standard (Windows / Visual Studio / Linux / macOS)

Prérequis : installer le *SDK .NET 10*.

```bash
# 1. Cloner le dépôt et se placer dans le projet
git clone https://github.com/nyxar77/atlas-horizon-agence-voyage.git
cd atlas-horizon-agence-voyage

# 2. Restaurer les dépendances NuGet et les outils locaux
dotnet restore
dotnet tool restore

# 3. Appliquer les migrations SQLite (optionnel : exécuté automatiquement au démarrage)
dotnet ef database update

# 4. Compiler et lancer le serveur web
dotnet run
```

=== Lancement sur NixOS (environnement reproductible `flake.nix`)

```bash
nix develop .. --command dotnet run
```

Une fois le serveur démarré, ouvrir un navigateur sur `http://localhost:5139`.

#note-box("Comptes de démonstration pré-créés (DbSeeder.cs)", [
  Des boutons d'accès rapide sur `/Account/Login` permettent de pré-remplir ces comptes en un clic :
  - *Admin :* `admin@agence.ma` / `Admin@123` — accès complet, suppressions, remboursements et gestion des rôles.
  - *Agent :* `agent@agence.ma` / `Agent@123` — gestion des clients, partenaires, offres, réservations, paiements et PDF.
  - *Client :* `client@agence.ma` / `Client@123` — portail voyageur (lié à *Salma Bennani*, titulaire de `RES-2026-0001`).
])

// =========================================================================
// CHAPITRE 5 : TESTS, RÉSULTATS ET BILAN
// =========================================================================
= Tests, résultats et bilan

== Résultats des tests fonctionnels et de sécurité

L'application a été compilée sans erreur (`0 Error(s)`) et validée par des tests de bout en bout (requêtes HTTP authentifiées sur chaque rôle, vérification des règles métier et contrôle visuel des documents générés) :

#table(
  columns: (2fr, 2.2fr, 0.75fr),
  inset: 6pt,
  stroke: 0.5pt + emsi-border,
  fill: (col, row) => if row == 0 { emsi-bg } else { white },
  [*Cas de test*], [*Résultat observé*], [*Statut*],
  [Compilation et migration initiale `InitialCreate`], [Build réussi (`0` erreur), création des 12 tables (Identity + 5 métier) et peuplement automatique], [*Réussi*],
  [Accès visiteur non connecté à `/Clients`], [Redirection automatique HTTP `302` vers `/Account/Login`], [*Réussi*],
  [Isolation rôle `Client` sur `/Clients` et sur un dossier tiers (`/Reservations/Details/2`)], [Accès refusé (`AccessDenied`), accès autorisé uniquement sur son propre dossier (`Details/1` → `200`)], [*Réussi*],
  [Connexion Admin et navigation complète], [HTTP `200` sur `/`, `/Partenaires`, `/Offres`, `/Clients`, `/Reservations`, `/Paiements`, `/Account/Users`], [*Réussi*],
  [Règle d'anti-chevauchement (`client@agence.ma` réservant *Dakhla* aux mêmes dates qu'*Istanbul*)], [Réservation refusée avec message détaillé citant la référence `RES-2026-0001`], [*Réussi*],
  [Règle de disponibilités & édition de dossier], [Décrémentation exacte de `PlacesDisponibles`, refus si dépassement, bascule en `Complète` à `0`], [*Réussi*],
  [Règle paiement & auto-confirmation (`RES-2026-0002`)], [Refus des trop-perçus ; règlement du solde (`7 600 MAD`) passant automatiquement le dossier à `Confirmée`], [*Réussi*],
  [Annulation avant départ], [Statut `Annulée`, places restituées sur l'offre et paiements validés passés en `Remboursé`], [*Réussi*],
  [Persistance des filtres & recherche multicritères], [Filtrage SQL correct et conservation de la valeur sélectionnée dans chaque liste déroulante], [*Réussi*],
  [Génération PDF (`/ContratPdf/1` & `/FacturePdf/1`)], [HTTP `200`, documents PDF valides (`60 Ko` et `56 Ko`) avec mise en page A4 complète], [*Réussi*],
)

== Aperçu des interfaces de l'application

Les captures d'écran ci-dessous illustrent les principaux écrans de l'application en fonctionnement réel (connexion avec accès rapide démo, tableau de bord administrateur, catalogue filtrable, fiche dossier et vérification en direct d'une règle métier) :

#grid(
  columns: (1fr, 1fr),
  gutter: 10pt,
  figure(
    box(stroke: 0.7pt + luma(180), radius: 3pt, clip: true, image("screen_login.png", width: 100%)),
    caption: [Page de connexion avec boutons d'accès rapide démo.],
  ),
  figure(
    box(stroke: 0.7pt + luma(180), radius: 3pt, clip: true, image("screen_dashboard.png", width: 100%)),
    caption: [Tableau de bord Admin : KPI et dernières réservations.],
  ),
)

#v(0.4em)

#grid(
  columns: (1fr, 1fr),
  gutter: 10pt,
  figure(
    box(stroke: 0.7pt + luma(180), radius: 3pt, clip: true, image("screen_offres.png", width: 100%)),
    caption: [Catalogue des offres de voyage et filtrage multicritères.],
  ),
  figure(
    box(stroke: 0.7pt + luma(180), radius: 3pt, clip: true, image("screen_reservation_details.png", width: 100%)),
    caption: [Détails d'un dossier : paiements et boutons PDF.],
  ),
)

#v(0.4em)

#align(center)[
  #figure(
    box(stroke: 0.7pt + luma(180), radius: 3pt, clip: true, image("screen_overlap_rule.png", width: 78%)),
    caption: [Blocage automatique en cas de chevauchement de dates pour un même client.],
  )
]

== Aperçu des documents PDF générés par l'application

Les figures suivantes présentent le rendu réel du *Contrat de Voyage* et de la *Facture* produits dynamiquement par `PdfService` pour la réservation `RES-2026-0001` :

#grid(
  columns: (1fr, 1fr),
  gutter: 12pt,
  figure(
    box(stroke: 0.7pt + luma(180), radius: 3pt, clip: true, image("contrat_preview.png", width: 100%)),
    caption: [Contrat de voyage PDF généré (`CTR-RES-2026-0001`).],
  ),
  figure(
    box(stroke: 0.7pt + luma(180), radius: 3pt, clip: true, image("facture_preview.png", width: 100%)),
    caption: [Facture PDF générée (`FAC-RES-2026-0001`, statut SOLDÉE).],
  ),
)

== Bilan et perspectives

Le projet *Atlas Horizon Voyages* répond à l'ensemble des exigences fonctionnelles et techniques demandées :
- Architecture ASP.NET Core MVC claire et maintenable, séparant la logique métier dans des services dédiés (`ReservationService`, `PdfService`).
- Base relationnelle SQLite gérée via EF Core Code-First avec 5 entités liées, contraintes d'intégrité et migrations versionnées.
- Authentification et autorisation robustes avec ASP.NET Core Identity (3 rôles, isolation des données client, gestion des rôles par l'administrateur).
- Quatre règles métier transactionnelles opérationnelles et génération professionnelle de contrats et factures en PDF.

*Perspectives d'amélioration :* envoi automatique des contrats et factures PDF par e-mail (SMTP), ajout d'une suite de tests unitaires automatisés (`xUnit`), intégration de graphiques analytiques (évolution mensuelle du chiffre d'affaires) et export Excel/CSV des états comptables.
