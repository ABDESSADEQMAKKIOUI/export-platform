# Guide de Configuration — Plateforme Export

## Prérequis

Avant de démarrer le projet, assurez-vous d'avoir installé :

| Outil | Version requise | Vérification |
|---|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download) | 10.0 ou supérieur | `dotnet --version` |
| [Docker Desktop](https://www.docker.com/products/docker-desktop) | Dernière version | `docker --version` |
| [Git](https://git-scm.com/) | Toute version | `git --version` |
| Un IDE | VS Code ou Visual Studio 2022+ | — |

---

## Étape 1 — Cloner le projet

```bash
git clone <url-du-repo>
cd export-platform
```

---

## Étape 2 — Démarrer la base de données (Docker)

Le projet utilise **SQL Server 2022** via Docker.

```bash
docker-compose up -d
```

Cela démarre le conteneur `plateforme-export-db` avec :
- **Port :** 1433
- **Utilisateur SA :** `sa`
- **Mot de passe SA :** `Dev@Passw0rd!`
- **Volume persistant :** `sqlserver_data`

Vérifier que le conteneur tourne :

```bash
docker ps
```

Vous devez voir `plateforme-export-db` avec le statut `Up`.

---

## Étape 3 — Créer la base de données

Attendez environ **10 secondes** après le démarrage du conteneur, puis exécutez :

```bash
docker exec plateforme-export-db /opt/mssql-tools18/bin/sqlcmd \
  -S localhost -U sa -P "Dev@Passw0rd!" -C \
  -i /dev/stdin <<'EOF'
CREATE DATABASE PlateformeExport;
EOF
```

Puis créer toutes les tables avec le script SQL du projet :

**Sur Windows (PowerShell) :**

```powershell
$sql = Get-Content "database.sql" -Raw
docker exec -i plateforme-export-db /opt/mssql-tools18/bin/sqlcmd `
  -S localhost -U sa -P "Dev@Passw0rd!" -C -Q $sql
```

**Alternative — copier et exécuter le script directement :**

```powershell
docker exec plateforme-export-db /opt/mssql-tools18/bin/sqlcmd `
  -S localhost -U sa -P "Dev@Passw0rd!" -C -Q "
USE PlateformeExport;

CREATE TABLE Roles (
    RoleId INT PRIMARY KEY IDENTITY(1,1),
    Nom    NVARCHAR(50) NOT NULL
);

CREATE TABLE Utilisateurs (
    UtilisateurId INT           PRIMARY KEY IDENTITY(1,1),
    RoleId        INT           NOT NULL,
    Nom           NVARCHAR(100) NOT NULL,
    Prenom        NVARCHAR(100) NOT NULL,
    Email         NVARCHAR(150) NOT NULL UNIQUE,
    MotDePasse    NVARCHAR(256) NOT NULL,
    CONSTRAINT FK_Utilisateurs_Roles FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
);

CREATE TABLE Clients (
    ClientId  INT PRIMARY KEY IDENTITY(1,1),
    Nom       NVARCHAR(150) NOT NULL,
    Email     NVARCHAR(150) NOT NULL,
    Pays      NVARCHAR(100) NOT NULL,
    Telephone NVARCHAR(50)  NOT NULL
);

CREATE TABLE Produits (
    ProduitId   INT PRIMARY KEY IDENTITY(1,1),
    Reference   NVARCHAR(50)  NOT NULL,
    Designation NVARCHAR(200) NOT NULL,
    Poids       DECIMAL(10,2) NOT NULL,
    Unite       NVARCHAR(20)  NOT NULL
);

CREATE TABLE Transitaires (
    TransitaireId INT PRIMARY KEY IDENTITY(1,1),
    Nom           NVARCHAR(150) NOT NULL,
    Pays          NVARCHAR(100) NOT NULL,
    Contact       NVARCHAR(150) NOT NULL
);

CREATE TABLE Commandes (
    CommandeId            INT PRIMARY KEY IDENTITY(1,1),
    UtilisateurId         INT           NULL,
    DateCommande          DATETIME      NOT NULL DEFAULT GETDATE(),
    Statut                NVARCHAR(50)  NOT NULL DEFAULT 'Demande recue',
    CommentaireCommercial NVARCHAR(500) NULL,
    PrixTransport         DECIMAL(10,2) NULL,
    CommentaireTransport  NVARCHAR(500) NULL,
    PrixOffert            DECIMAL(10,2) NULL,
    CommentaireOffre      NVARCHAR(500) NULL,
    TransitaireId         INT           NULL,
    CONSTRAINT FK_Commandes_Utilisateurs FOREIGN KEY (UtilisateurId) REFERENCES Utilisateurs(UtilisateurId),
    CONSTRAINT FK_Commandes_Transitaires FOREIGN KEY (TransitaireId) REFERENCES Transitaires(TransitaireId)
);

CREATE TABLE DemandesExport (
    DemandeId     INT PRIMARY KEY IDENTITY(1,1),
    ClientId      INT NULL,
    ProduitId     INT NULL,
    UtilisateurId INT NULL,
    Quantite      INT          NOT NULL,
    DateDemande   DATETIME     NOT NULL DEFAULT GETDATE(),
    Statut        NVARCHAR(50) NOT NULL DEFAULT 'Creee',
    CONSTRAINT FK_DemandesExport_Clients      FOREIGN KEY (ClientId)      REFERENCES Clients(ClientId),
    CONSTRAINT FK_DemandesExport_Produits     FOREIGN KEY (ProduitId)     REFERENCES Produits(ProduitId),
    CONSTRAINT FK_DemandesExport_Utilisateurs FOREIGN KEY (UtilisateurId) REFERENCES Utilisateurs(UtilisateurId)
);

CREATE TABLE Cotations (
    CotationId    INT PRIMARY KEY IDENTITY(1,1),
    DemandeId     INT           NULL,
    TransitaireId INT           NULL,
    CommandeId    INT           NULL,
    Prix          DECIMAL(10,2) NOT NULL,
    DateCotation  DATETIME      NOT NULL DEFAULT GETDATE(),
    Commentaire   NVARCHAR(500) NULL,
    CONSTRAINT FK_Cotations_Demandes   FOREIGN KEY (DemandeId)     REFERENCES DemandesExport(DemandeId),
    CONSTRAINT FK_Cotations_Trans      FOREIGN KEY (TransitaireId) REFERENCES Transitaires(TransitaireId),
    CONSTRAINT FK_Cotations_Commandes  FOREIGN KEY (CommandeId)    REFERENCES Commandes(CommandeId)
);

CREATE TABLE CommandeLignes (
    LigneId    INT PRIMARY KEY IDENTITY(1,1),
    CommandeId INT NOT NULL,
    ProduitId  INT NULL,
    Quantite   INT NOT NULL,
    CONSTRAINT FK_CommandeLignes_Commandes FOREIGN KEY (CommandeId) REFERENCES Commandes(CommandeId) ON DELETE CASCADE,
    CONSTRAINT FK_CommandeLignes_Produits  FOREIGN KEY (ProduitId)  REFERENCES Produits(ProduitId)
);

CREATE TABLE HistoriqueCommandes (
    HistoriqueId     INT PRIMARY KEY IDENTITY(1,1),
    CommandeId       INT           NOT NULL,
    AncienStatut     NVARCHAR(100) NULL,
    NouveauStatut    NVARCHAR(100) NOT NULL,
    ModifiePar       NVARCHAR(200) NOT NULL,
    DateModification DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_HistoriqueCommandes_Commandes FOREIGN KEY (CommandeId) REFERENCES Commandes(CommandeId) ON DELETE CASCADE
);

INSERT INTO Roles (Nom) VALUES (N'Admin'), (N'Commercial'), (N'Logisticien'), (N'Client');

INSERT INTO Utilisateurs (RoleId, Nom, Prenom, Email, MotDePasse) VALUES
(1, N'Admin',      N'System',     N'admin@plateforme.com',       N'3b612c75a7b5048a435fb6ec81e52ff92d6d795a8b5a9c17070f6a63c97a53b2'),
(2, N'Elmakkioui', N'Abdessadeq', N'commercial@plateforme.com',  N'3b612c75a7b5048a435fb6ec81e52ff92d6d795a8b5a9c17070f6a63c97a53b2'),
(3, N'Merbouhi',   N'Meriem',     N'logisticien@plateforme.com', N'3b612c75a7b5048a435fb6ec81e52ff92d6d795a8b5a9c17070f6a63c97a53b2'),
(4, N'Client',     N'Demo',       N'client@plateforme.com',      N'3b612c75a7b5048a435fb6ec81e52ff92d6d795a8b5a9c17070f6a63c97a53b2');

INSERT INTO Transitaires (Nom, Pays, Contact) VALUES
(N'Maroc Express Transit',  N'Maroc',   N'contact@marocexpress.ma'),
(N'Euro Freight Solutions', N'France',  N'info@eurofreight.fr'),
(N'Global Transit Ltd',     N'Espagne', N'support@globaltransit.es');
"
```

---

## Étape 4 — Configurer la connexion à la base de données

Le fichier `appsettings.Development.json` est déjà configuré pour Docker :

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=PlateformeExport;User Id=sa;Password=Dev@Passw0rd!;TrustServerCertificate=True;"
  }
}
```

> Si vous utilisez **SQL Server local** (sans Docker), modifiez `appsettings.json` :
> ```json
> "DefaultConnection": "Server=localhost;Database=PlateformeExport;Trusted_Connection=True;TrustServerCertificate=True;"
> ```

---

## Étape 5 — Restaurer les dépendances NuGet

```bash
dotnet restore PlateformeExport.csproj
```

Packages installés automatiquement :
- `Microsoft.EntityFrameworkCore.SqlServer` 10.0.7
- `Microsoft.EntityFrameworkCore.Tools` 10.0.7
- `Microsoft.EntityFrameworkCore.Design` 10.0.7

---

## Étape 6 — Lancer l'application

```bash
dotnet run --project PlateformeExport.csproj
```

L'application démarre sur :
- **HTTP :** `http://localhost:5000`
- **HTTPS :** `https://localhost:5001`

Ouvrez votre navigateur sur `https://localhost:5001` — vous arrivez directement sur la page de connexion.

---

## Comptes de démonstration

| Email | Mot de passe | Rôle | Accès |
|---|---|---|---|
| admin@plateforme.com | Admin123 | Admin | Dashboard stats, utilisateurs, produits |
| commercial@plateforme.com | Admin123 | Commercial | Dashboard, commandes, clients, demandes |
| logisticien@plateforme.com | Admin123 | Logisticien | Dashboard, cotations, transitaires |
| client@plateforme.com | Admin123 | Client | Mes commandes, profil |

---

## Vérification rapide de la base de données

```powershell
docker exec plateforme-export-db /opt/mssql-tools18/bin/sqlcmd `
  -S localhost -U sa -P "Dev@Passw0rd!" -C -Q `
  "USE PlateformeExport; SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES ORDER BY TABLE_NAME;"
```

Résultat attendu — 10 tables :
```
Clients
CommandeLignes
Commandes
Cotations
DemandesExport
HistoriqueCommandes
Produits
Roles
Transitaires
Utilisateurs
```

---

## Arrêter et relancer

```bash
# Arrêter le conteneur SQL Server
docker-compose down

# Relancer (les données sont conservées dans le volume Docker)
docker-compose up -d

# Supprimer complètement les données (reset total)
docker-compose down -v
```

---

## Structure du projet

```
export-platform/
├── Controllers/          # Logique métier (11 controllers)
├── Data/
│   └── AppDbContext.cs   # Contexte Entity Framework
├── Helpers/
│   └── PasswordHelper.cs # Hashage SHA256
├── Models/               # Classes C# = tables SQL
├── Views/                # Pages Razor (.cshtml) par controller
├── docs/                 # Guides d'explication (MD)
├── wwwroot/              # CSS, JS, Bootstrap
├── Program.cs            # Point d'entrée + configuration
├── appsettings.json      # Config production (SQL Server local)
├── appsettings.Development.json  # Config dev (Docker)
├── database.sql          # Script de création de la base
├── docker-compose.yml    # Configuration Docker SQL Server
└── PlateformeExport.csproj
```

---

## Problèmes courants

### Le conteneur Docker ne démarre pas
```powershell
# Vérifier les logs Docker
docker logs plateforme-export-db
```
→ Vérifier que le port 1433 n'est pas déjà utilisé par un autre SQL Server local.

### Erreur de connexion à la base
```
Cannot open database "PlateformeExport"
```
→ La base n'a pas encore été créée. Reprendre l'étape 3.

### Erreur `mssql-tools18` introuvable
```powershell
# Essayer avec l'ancienne version des outils
docker exec plateforme-export-db /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "Dev@Passw0rd!" -Q "SELECT 1"
```

### L'application ne compile pas
```bash
dotnet build PlateformeExport.csproj
```
→ Vérifier que le SDK .NET 10 est bien installé avec `dotnet --version`.
