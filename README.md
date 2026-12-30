# Atlas Horizon Voyages — Application de Gestion d'Agence de Voyage

Projet académique **.NET 10 (ASP.NET Core MVC + Entity Framework Core + Identity + SQLite + QuestPDF)** réalisé à l'**EMSI (4IIR — Groupe G18)**.

## Équipe (4IIR — Groupe G18)
- **Abderrahmane Drissi** — Modèle de données EF Core, migrations SQLite, génération PDF (`PdfService`) et documentation technique
- **Zakaria Mastari** — Authentification & autorisation ASP.NET Core Identity, gestion des rôles (`AccountController`) et tableau de bord
- **Anas Hadi** — Gestion des partenaires et catalogue des offres de voyage (`PartenairesController`, `OffresController`), recherche et filtrage
- **Ilyass Manlaykhaf** — Gestion des clients, moteur de réservations et suivi des paiements (`ClientsController`, `ReservationsController`, `PaiementsController`)

## Fonctionnalités principales
- **Authentification & Rôles (ASP.NET Core Identity)** : `Admin`, `Agent`, `Client` (avec boutons d'accès rapide démo sur la page de connexion).
- **5 entités relationnelles (CRUD complet)** : `Partenaire`, `OffreVoyage`, `Client`, `Reservation`, `Paiement`.
- **Recherche et filtrage multicritères** sur l'ensemble des listes + validation côté client et serveur.
- **Règles métier** (`Services/ReservationService.cs`) :
  - Vérification des disponibilités et mise à jour automatique de `PlacesDisponibles` / statut `Complete`.
  - Prévention des chevauchements de dates de voyage pour un même client.
  - Gestion des transitions de statut (`EnAttente` → `Confirmee` / `Annulee`) avec restitution des places et remboursement automatique des paiements lors d'une annulation.
  - Calcul serveur du montant total et confirmation automatique dès que la réservation est soldée.
- **Génération PDF** (`Services/PdfService.cs`, QuestPDF) : Contrats de voyage et Factures détaillées téléchargeables en un clic.

## Prérequis & Lancement

### Option 1 — Standard (Windows / Linux / macOS)
Prérequis : [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
```bash
dotnet restore
dotnet ef database update
dotnet run
```
Puis ouvrir `http://localhost:5139` *(la base SQLite `AgenceVoyage.db` est automatiquement migrée et initialisée au démarrage)*.

### Option 2 — NixOS (avec `flake.nix` du dossier parent)
```bash
nix develop .. --command dotnet run
```

## Comptes de démonstration
| Rôle | Email | Mot de passe |
|---|---|---|
| **Admin** | `admin@agence.ma` | `Admin@123` |
| **Agent** | `agent@agence.ma` | `Agent@123` |
| **Client** | `client@agence.ma` | `Client@123` |
