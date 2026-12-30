// Rapport de Projet .NET — EMSI 4IIR-G18
#let doc-type = "RAPPORT DE PROJET .NET"
#let project-title = "Atlas Horizon Voyages : Application de Gestion d'Agence de Voyage"
#let professor = "Mme. AIT BENNACER Fatima-Ezzahra"

#let emsi-dark = rgb("#006e3a")
#let emsi-mid = rgb("#008f4c")
#let emsi-bg = rgb("#eef7f2")
#let emsi-soft = rgb("#f5fbf7")
#let emsi-border = rgb("#cde5d6")

#set document(
  title: doc-type + " - " + project-title,
  author: "Abderrahmane Drissi, Zakaria Mastari, Anas Hadi, Ilyass Manlaykhaf",
)

#set text(
  font: "New Computer Modern",
  size: 10pt,
  lang: "fr",
)

#set par(
  justify: true,
  leading: 0.62em,
)

// --- Page 1 : Page de garde uniquement ---
#page(
  paper: "a4",
  margin: (x: 2cm, y: 2cm),
  header: none,
  numbering: none,
)[
  #v(1fr)
  #align(center)[
    #block(
      width: 100%,
      fill: emsi-bg,
      stroke: 1.2pt + emsi-dark,
      inset: (x: 20pt, y: 22pt),
      radius: 6pt,
    )[
      #align(center)[
        #text(weight: "bold", size: 12pt, fill: emsi-dark)[
          École Marocaine des Sciences de l'Ingénieur (EMSI)
        ] \
        #v(0.2em)
        #text(size: 9.5pt, fill: luma(80))[
          Module : Développement .NET (ASP.NET Core MVC & Entity Framework Core)
        ]
      ]
      #v(1em)
      #grid(
        columns: (0.85fr, 1.45fr),
        align: (left, right),
        [
          #text(weight: "bold")[Filière :] 4IIR \
          #text(weight: "bold")[Groupe :] G18 \
          #text(weight: "bold")[Année :] 2026–2027
        ],
        [
          #text(weight: "bold")[Encadrante :] #professor \
          #v(0.3em)
          #text(weight: "bold")[Réalisé par :] \
          *Abderrahmane Drissi* _(Chef de projet)_ \
          Zakaria Mastari \
          Anas Hadi \
          Ilyass Manlaykhaf
        ],
      )
      #v(1.2em)
      #line(length: 100%, stroke: 0.6pt + emsi-border)
      #v(1em)
      #align(center)[
        #text(size: 16.5pt, weight: "bold", fill: emsi-dark)[
          #doc-type
        ] \
        #v(0.35em)
        #text(size: 11.5pt, weight: "semibold", fill: emsi-mid, hyphenate: false)[
          #project-title
        ]
      ]
    ]
  ]
  #v(1.5fr)
]

// --- Mise en page du contenu (à partir de la page 2) ---
#set page(
  paper: "a4",
  margin: (x: 1.9cm, y: 1.9cm),
  numbering: "1 / 1",
  number-align: right,
  header: align(right)[
    #set text(size: 8.3pt, fill: luma(110))
    Projet .NET — Atlas Horizon Voyages | A. Drissi, Z. Mastari, A. Hadi, I. Manlaykhaf (4IIR-G18)
  ],
)
#counter(page).update(1)

#set heading(numbering: "1.1.")

#show heading.where(level: 1): it => {
  v(0.75em)
  block(
    width: 100%,
    inset: (bottom: 4pt),
    stroke: (bottom: 1.2pt + emsi-dark),
    text(size: 12pt, weight: "bold", fill: emsi-dark, it),
  )
  v(0.25em)
}

#show heading.where(level: 2): it => {
  v(0.45em)
  text(size: 10.5pt, weight: "bold", fill: emsi-mid, it)
  v(0.15em)
}

#show raw.where(block: true): it => block(
  width: 100%,
  fill: luma(246),
  stroke: 0.6pt + luma(210),
  inset: 7pt,
  radius: 4pt,
  breakable: true,
  text(size: 8pt, it),
)

#let info-box(title, body) = {
  block(
    width: 100%,
    fill: emsi-soft,
    stroke: (left: 3pt + emsi-dark, rest: 0.5pt + emsi-border),
    inset: 8pt,
    radius: 3pt,
    breakable: false,
  )[
    #text(weight: "bold", fill: emsi-dark)[#title]
    #v(0.25em)
    #body
  ]
  v(0.35em)
}

// =========================================================================
= Objectifs et conception
// =========================================================================

L'objectif du projet est de concevoir et développer *Atlas Horizon Voyages*, une application web ASP.NET Core MVC permettant de digitaliser la gestion complète d'une agence de voyage : gestion du catalogue d'offres et des partenaires, suivi des clients, gestion du cycle de vie des réservations et paiements, ainsi que la génération automatique des contrats et factures au format PDF.

== Fonctionnalités réalisées et répartition de l'équipe

L'application couvre cinq entités relationnelles liées (`Partenaire`, `OffreVoyage`, `Client`, `Reservation`, `Paiement`) et trois rôles applicatifs gérés par ASP.NET Core Identity (`Admin`, `Agent`, `Client`).

#table(
  columns: (1.25fr, 2.75fr),
  inset: 6pt,
  stroke: 0.5pt + emsi-border,
  fill: (col, row) => if row == 0 { emsi-bg } else { white },
  [*Membre*], [*Responsabilités & modules développés*],
  [*Abderrahmane Drissi* \ _(Chef de projet)_], [Architecture MVC & EF Core (`ApplicationDbContext`, migrations SQLite, `DbSeeder`), moteur de règles métier (`ReservationService`), génération des Contrats & Factures PDF (`PdfService` / QuestPDF), intégration finale et tests.],
  [Zakaria Mastari], [Authentification et autorisation avec ASP.NET Core Identity (`AccountController`, rôles `Admin`/`Agent`/`Client`), page de gestion des utilisateurs et tableau de bord (`HomeController`).],
  [Anas Hadi], [CRUD complet des partenaires (`PartenairesController`) et du catalogue des offres de voyage (`OffresController`), recherche multicritères et filtres dynamiques.],
  [Ilyass Manlaykhaf], [CRUD des clients (`ClientsController`), vues de suivi des réservations et paiements (`Reservations`, `Paiements`), validation des formulaires et scénarios de test.],
)

== Diagramme de cas d'utilisation (UML)

Le diagramme ci-dessous résume les interactions selon le rôle connecté. Le rôle `Admin` hérite des opérations de l'`Agent` et dispose en plus des suppressions définitives, remboursements unitaires et de l'attribution des rôles.

#figure(
  image("uml_use_case.svg", width: 96%),
  caption: [Diagramme de cas d'utilisation d'Atlas Horizon Voyages.],
)

== Diagramme de classes (UML)

Les entités métier sont reliées par des clés étrangères configurées avec `DeleteBehavior.Restrict` pour préserver l'intégrité des dossiers (un partenaire lié à des offres ou un client ayant des réservations ne peut pas être supprimé), et `DeleteBehavior.Cascade` entre `Reservation` et `Paiement`.

#figure(
  image("uml_classes.svg", width: 98%),
  caption: [Diagramme de classes du domaine et relations Entity Framework Core.],
)

// =========================================================================
= Documentation du code
// =========================================================================

Cette section constitue le cœur du rapport : elle permet à un développeur qui découvre le dépôt de comprendre l'organisation du projet, les mécanismes clés et la façon de l'exécuter.

== Arborescence du projet

```text
AgenceVoyage/
├── AgenceVoyage.csproj            # Dépendances (.NET 10, EF Core SQLite, Identity, QuestPDF)
├── Program.cs                     # Injection de dépendances, Identity, pipeline HTTP, seed auto
├── appsettings.json               # Chaîne de connexion SQLite (DefaultConnection)
├── dotnet-tools.json              # Outil local dotnet-ef 10.0.15
├── Data/
│   ├── ApplicationDbContext.cs    # DbContext Identity + 5 DbSets + règles Fluent API
│   ├── DbSeeder.cs                # Migration auto + rôles, comptes démo et données initiales
│   └── Migrations/                # Migration EF Core InitialCreate
├── Models/
│   ├── ApplicationUser.cs         # Extension d'IdentityUser (Nom, Prenom, DateCreation)
│   ├── Partenaire.cs              # Entité Partenaire (Hôtel, Compagnie, Excursion...)
│   ├── OffreVoyage.cs             # Entité OffreVoyage + IValidatableObject (dates & places)
│   ├── Client.cs                  # Entité Client (liée optionnellement à ApplicationUser)
│   ├── Reservation.cs             # Entité Reservation + propriétés calculées (MontantPaye...)
│   ├── Paiement.cs                # Entité Paiement (Mode, Statut, Référence unique)
│   ├── Enums.cs & EnumExtensions.cs  # Énumérations métier et libellés français [Display]
│   └── ViewModels.cs              # DashboardViewModel, LoginViewModel, Register, Booking...
├── Services/
│   ├── ReservationService.cs      # Règles métier (places, chevauchements, statuts, totaux)
│   └── PdfService.cs              # Génération Contrat de Voyage & Facture PDF (QuestPDF)
├── Controllers/
│   ├── HomeController.cs          # Tableau de bord KPI (staff) & vitrine (visiteurs/clients)
│   ├── AccountController.cs       # Login, Register (+ création fiche Client), Users/Roles
│   ├── PartenairesController.cs   # CRUD Partenaires + filtres (type, statut, recherche)
│   ├── OffresController.cs        # Catalogue public + CRUD staff + filtres multicritères
│   ├── ClientsController.cs       # CRUD Clients + recherche + unicité email
│   ├── ReservationsController.cs  # CRUD Réservations, portail Client, Confirmer/Annuler, PDFs
│   └── PaiementsController.cs     # Suivi paiements, enregistrement, remboursement Admin
└── Views/                         # Vues Razor Bootstrap 5 organisées par contrôleur
```

== Configuration, démarrage et base de données

*Fichiers concernés :* `appsettings.json`, `Program.cs`, `Data/ApplicationDbContext.cs`, `Data/DbSeeder.cs`.

Dans `appsettings.json`, la base SQLite locale est configurée via `DefaultConnection` (`Data Source=AgenceVoyage.db`). Au lancement, `Program.cs` configure `ApplicationDbContext`, ASP.NET Core Identity (avec rôles et redirection vers `/Account/Login`), enregistre les services métier en mode `Scoped`, active la licence communautaire QuestPDF puis exécute `DbSeeder.SeedAsync` qui applique automatiquement les migrations et crée les données de démonstration.

```csharp
// Program.cs (extrait)
QuestPDF.Settings.License = LicenseType.Community;

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => {
    options.SignIn.RequireConfirmedAccount = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddScoped<IReservationService, ReservationService>();
builder.Services.AddScoped<IPdfService, PdfService>();

var app = builder.Build();
await DbSeeder.SeedAsync(app.Services);
```

Dans `ApplicationDbContext.cs`, la méthode `OnModelCreating` impose des index uniques sur `Client.Email`, `Reservation.Reference` et `Paiement.Reference`, ainsi que des contraintes `DeleteBehavior.Restrict` pour éviter les suppressions en cascade involontaires.

== Authentification, rôles et isolation des données

*Fichiers concernés :* `Models/ApplicationUser.cs`, `Controllers/AccountController.cs`, `Controllers/ReservationsController.cs`, `Views/Account/Login.cshtml`.

L'autorisation repose sur les attributs `[Authorize(Roles = "Admin,Agent")]` et `[Authorize(Roles = "Admin")]`. Lorsqu'un utilisateur s'inscrit via `/Account/Register`, un compte `ApplicationUser` au rôle `Client` est créé et automatiquement lié à une fiche `Client` en base. Sur les réservations et les PDF, un contrôle de propriété empêche un client d'accéder aux dossiers d'un autre client :

```csharp
// Controllers/ReservationsController.cs (extrait)
private async Task<bool> CanAccessReservationAsync(Reservation reservation)
{
    if (IsStaff) return true;
    var client = await GetCurrentClientAsync();
    return client != null && reservation.ClientId == client.Id;
}
```

La page `Views/Account/Login.cshtml` intègre également trois boutons d'accès rapide démo (`Admin`, `Agent`, `Client`) qui pré-remplissent les identifiants de test pour faciliter la démonstration.

== Moteur de règles métier (Réservations et Paiements)

*Fichiers concernés :* `Services/ReservationService.cs`, `Models/OffreVoyage.cs`, `Models/Reservation.cs`.

Toute la logique critique est centralisée dans `ReservationService` (injecté via `IReservationService`) afin d'éviter la duplication dans les contrôleurs et garantir la cohérence via des transactions SQLite. Quatre règles métier majeures y sont implémentées :

1. *Vérification des disponibilités :* refuse toute réservation si l'offre n'est pas `Ouverte`, si la date de départ est passée, ou si `NombrePersonnes > PlacesDisponibles`. Décrémente les places et passe l'offre à `Complete` si le solde atteint 0.
2. *Prévention des chevauchements :* interdit à un même client de réserver deux voyages actifs dont les intervalles `[DateDepart, DateRetour]` se chevauchent.
3. *Transitions de statut et annulation :* seule une réservation `EnAttente` peut passer à `Confirmee`. L'annulation (autorisée avant le départ) restitue les places, ré-ouvre une offre `Complete` et passe les paiements validés en statut `Rembourse`.
4. *Calcul du total et contrôle des paiements :* `MontantTotal = PrixUnitaire * NombrePersonnes` est calculé côté serveur. Un paiement ne peut excéder `ResteAPayer` ; lorsqu'il solde le dossier (`ResteAPayer == 0`), la réservation passe automatiquement à `Confirmee`.

```csharp
// Services/ReservationService.cs — Prévention des chevauchements & calcul du total
var chevauchement = await _context.Reservations
    .Include(r => r.OffreVoyage)
    .Where(r => r.ClientId == clientId && r.Statut != StatutReservation.Annulee)
    .Where(r => r.OffreVoyage != null
        && r.OffreVoyage.DateDepart < offre.DateRetour
        && offre.DateDepart < r.OffreVoyage.DateRetour)
    .FirstOrDefaultAsync();

if (chevauchement != null)
    return new(false, $"Chevauchement détecté avec {chevauchement.Reference}.");

var montantTotal = offre.PrixUnitaire * nombrePersonnes;
offre.PlacesDisponibles -= nombrePersonnes;
if (offre.PlacesDisponibles == 0) offre.Statut = StatutOffre.Complete;
```

== CRUD, validation des formulaires, recherche et filtrage

*Fichiers concernés :* `Controllers/OffresController.cs`, `PartenairesController.cs`, `ClientsController.cs`, `PaiementsController.cs` et leurs vues associées.

- *Validation :* attributs `DataAnnotations` (`[Required]`, `[Range]`, `[EmailAddress]`, `[Phone]`) complétés par `IValidatableObject` sur `OffreVoyage` (vérifie `DateRetour > DateDepart` et `PlacesDisponibles <= PlacesTotales`) et par la validation unobtrusive côté client (`_ValidationScriptsPartial`).
- *Recherche et filtrage :* chaque écran `Index` accepte des paramètres `GET` combinables (mot-clé, pays, prix maximum, partenaire, statut, mode de paiement) construits dynamiquement sur `IQueryable<T>`.

```csharp
// Controllers/OffresController.cs (extrait du filtrage multicritères)
if (!string.IsNullOrWhiteSpace(search)) {
    var term = search.Trim().ToLower();
    query = query.Where(o => o.Titre.ToLower().Contains(term)
        || o.Destination.ToLower().Contains(term));
}
if (prixMax.HasValue) query = query.Where(o => o.PrixUnitaire <= prixMax.Value);
if (partenaireId.HasValue) query = query.Where(o => o.PartenaireId == partenaireId.Value);
```

== Génération des Contrats et Factures en PDF

*Fichiers concernés :* `Services/PdfService.cs`, `Controllers/ReservationsController.cs` (`ContratPdf`, `FacturePdf`).

Nous utilisons la bibliothèque *QuestPDF* (API fluide en C\#) pour produire deux documents A4 professionnels :
- *Contrat de voyage (`CTR-RES-YYYY-XXXX`)* : coordonnées complètes du client (CIN, passeport), détails du séjour et du partenaire, tableau tarifaire, conditions générales d'annulation et zones de signature.
- *Facture (`FAC-RES-YYYY-XXXX`)* : badge dynamique de statut (`SOLDÉE`, `PAIEMENT PARTIEL`, `EN ATTENTE`, `ANNULÉE`), détail de la prestation, tableau historique des règlements et récapitulatif TTC / encaissé / reste à payer.

```csharp
// Controllers/ReservationsController.cs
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
= Versions et exécution
// =========================================================================

== Versions des outils et packages

#table(
  columns: (2.45fr, 0.85fr, 1.7fr),
  inset: 6pt,
  stroke: 0.5pt + emsi-border,
  fill: (col, row) => if row == 0 { emsi-bg } else { white },
  [*Composant / Package*], [*Version*], [*Rôle*],
  [.NET SDK / Runtime (`net10.0`)], [`10.0.405`], [Framework ASP.NET Core MVC],
  [#text(size: 8.5pt)[`Microsoft.EntityFrameworkCore.Sqlite`]], [`10.0.15`], [ORM EF Core et fournisseur SQLite],
  [#text(size: 8.2pt)[`Microsoft.AspNetCore.Identity.EntityFrameworkCore`]], [`10.0.15`], [Authentification, rôles et utilisateurs],
  [#text(size: 8.5pt)[`Microsoft.EntityFrameworkCore.Tools` / `Design`]], [`10.0.15`], [Création et application des migrations],
  [`QuestPDF`], [`2026.9.2`], [Génération Contrats & Factures PDF],
  [Base de données], [SQLite 3], [Fichier relationnel `AgenceVoyage.db`],
)

== Étapes de configuration et lancement

*Prérequis :* installer le SDK .NET 10 (ou utiliser l'environnement Nix fourni dans le dossier parent `flake.nix`). Aucun serveur de base de données externe n'est requis grâce à SQLite.

```bash
# 1. Se placer dans le dossier du projet
cd AgenceVoyage

# 2. Restaurer les packages NuGet et appliquer la migration (optionnel : fait au démarrage)
dotnet restore
dotnet ef database update

# 3. Lancer l'application (ou sur NixOS : nix develop .. --command dotnet run)
dotnet run
```

L'application démarre sur `http://localhost:5139` (configurable dans `Properties/launchSettings.json`). La base `AgenceVoyage.db` est migrée et peuplée automatiquement avec 5 partenaires, 5 offres, 4 clients, 3 réservations et 4 paiements.

#info-box("Comptes de démonstration pré-configurés", [
  - *Admin :* `admin@agence.ma` / `Admin@123` (accès complet, suppressions, gestion des rôles)
  - *Agent :* `agent@agence.ma` / `Agent@123` (gestion quotidienne, réservations, paiements, PDF)
  - *Client :* `client@agence.ma` / `Client@123` (portail voyageur : réservations personnelles et PDF)
])

// =========================================================================
= Tests et bilan
// =========================================================================

== Résultats des tests fonctionnels

Des tests de bout en bout (compilation, requêtes HTTP authentifiées par rôle et contrôle visuel des PDF) ont été exécutés sur l'application :

#table(
  columns: (2.1fr, 2.1fr, 0.8fr),
  inset: 6pt,
  stroke: 0.5pt + emsi-border,
  fill: (col, row) => if row == 0 { emsi-bg } else { white },
  [*Scénario testé*], [*Comportement observé*], [*Résultat*],
  [Accès anonyme à `/Clients`], [Redirection HTTP `302` vers `/Account/Login`], [*OK*],
  [Isolation rôle `Client` sur `/Clients` et sur le dossier d'un autre client (`/Reservations/Details/2`)], [Accès refusé (`AccessDenied`), accès autorisé uniquement sur son propre dossier (`Details/1` → `200`)], [*OK*],
  [Prévention de chevauchement (`client@agence.ma` sur Dakhla alors qu'Istanbul est déjà réservé aux mêmes dates)], [Réservation bloquée avec message explicite mentionnant la référence `RES-2026-0001`], [*OK*],
  [Enregistrement d'un paiement soldant `RES-2026-0002`], [Paiement enregistré, `ResteAPayer` ramené à `0`, statut passé automatiquement à `Confirmée`], [*OK*],
  [Annulation d'une réservation avant départ], [Statut `Annulée`, places restituées sur l'offre, paiements validés passés en `Remboursé`], [*OK*],
  [Génération PDF (`/ContratPdf/1` et `/FacturePdf/1`)], [HTTP `200`, fichiers PDF valides (`60 Ko` et `56 Ko`) lisibles avec mise en page A4 complète], [*OK*],
)

== Bilan

L'ensemble des consignes fonctionnelles et techniques a été réalisé : architecture ASP.NET Core MVC propre, persistance EF Core/SQLite, sécurité multi-rôles Identity, CRUD complet avec recherche et filtrage, quatre règles métier transactionnelles et génération de contrats et factures PDF. Comme perspectives d'évolution, l'application pourrait être enrichie par l'envoi automatique des factures par e-mail (SMTP), des graphiques statistiques avancés sur le tableau de bord et un module de tests unitaires automatisés xUnit.
