# Guide Vidéo — Plateforme Export (Groupe G16)

**Membres :** Abdessadeq Elmakkioui · Meriem Merbouhi · Asma Znine · Mohamed Aitbassidi
**Dossier :** D4_G16_ELMAKKIOUI_MERBOUHI_ZNINE_AITBASSIDI

---

## Ordre de présentation recommandé (≈ 15 min)

### Partie 1 — Architecture du projet (1 min)
- Montrer la structure des dossiers dans VS Code / Visual Studio
- Pointer : `Controllers/`, `Models/`, `Views/`, `Data/`, `database.sql`
- Mentionner : ASP.NET Core MVC + Entity Framework + SQL Server (Docker)

---

### Partie 2 — Connexion et rôles (2 min)
→ Fichier : `01_AccountController.md`

- Ouvrir `Controllers/AccountController.cs`
- Montrer `Login()` GET et POST
- Lancer l'application → se connecter avec chaque rôle
- Montrer les redirections différentes selon le rôle

---

### Partie 3 — Espace Admin (2 min)
→ Fichiers : `02_AdminController.md`, `04_ProduitsController.md`, `06_UtilisateursController.md`

**Connexion :** `admin@plateforme.com` / `Admin123`

1. Dashboard → montrer les 6 statistiques (`AdminController.Index`)
2. Produits → liste + recherche + ajouter un produit (`ProduitsController`)
3. Utilisateurs → créer un utilisateur Client (`UtilisateursController`)

---

### Partie 4 — Espace Commercial (3 min)
→ Fichiers : `03_ClientsController.md`, `08_DemandesExportController.md`, `10_DashboardController.md`

**Connexion :** `commercial@plateforme.com` / `Admin123`

1. Dashboard Commercial → montrer les cartes de stats et commandes urgentes
2. Clients → liste + recherche + ajouter un client
3. Demandes Export → créer une demande export

---

### Partie 5 — Workflow complet des commandes (5 min)
→ Fichier : `07_CommandesController.md`

C'est la partie principale — montrer les 8 étapes en direct :

| Étape | Rôle | Action | Statut résultant |
|---|---|---|---|
| 1 | Client | Passer une commande | Demande reçue |
| 2 | Commercial | Valider le stock | Stock vérifié |
| 3 | Commercial | Demander tarifs | Tarifs demandés |
| 4 | Logisticien | Soumettre cotation | Cotation reçue |
| 5 | Commercial | Envoyer offre | Offre envoyée |
| 6 | Client | Confirmer commande | Confirmée |
| 7 | Commercial | Préparer documents | Documents préparés |
| 8 | Logisticien | Assigner + Expédier | Expédiée |

**À la fin :** montrer l'historique des statuts + cliquer "Imprimer"

---

### Partie 6 — Fonctionnalités ajoutées (2 min)

**Recherche & Pagination** (Meriem)
- Montrer la barre de recherche sur Clients, Produits, Transitaires, Commandes
- Montrer le filtre par statut sur les commandes
- Si assez de données : montrer la pagination

**Tableau de bord Commercial & Logisticien** (Asma)
- Déjà montré partie 4 — insister sur le calcul du chiffre d'affaires

**Historique des statuts** (Mohamed)
- Sur la commande expédiée → dérouler la timeline
- Cliquer "Imprimer / Exporter" → montrer la fiche imprimable

**Profil utilisateur** (Abdessadeq)
→ Fichier : `11_ProfilController.md`
- Cliquer sur le nom dans la navbar → modifier le prénom → voir le changement instantané
- Montrer la section changement de mot de passe

---

## Comptes de démonstration

| Email | Mot de passe | Rôle |
|---|---|---|
| admin@plateforme.com | Admin123 | Admin |
| commercial@plateforme.com | Admin123 | Commercial |
| logisticien@plateforme.com | Admin123 | Logisticien |
| client@plateforme.com | Admin123 | Client |

---

## Base de données (10 tables)

| Table | Rôle |
|---|---|
| Roles | Les 4 rôles |
| Utilisateurs | Comptes de connexion |
| Clients | Contacts clients |
| Produits | Catalogue de produits |
| Transitaires | Entreprises de transport |
| Commandes | Commandes du workflow |
| CommandeLignes | Produits d'une commande |
| DemandesExport | Demandes export (Commercial) |
| Cotations | Devis de transport |
| **HistoriqueCommandes** | Traçabilité des statuts (nouveau) |
