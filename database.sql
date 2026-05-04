CREATE DATABASE PlateformeExport;
GO

USE PlateformeExport;
GO

CREATE TABLE Roles (
    RoleId INT PRIMARY KEY IDENTITY(1,1),
    Nom NVARCHAR(50) NOT NULL
);

CREATE TABLE Utilisateurs (
    UtilisateurId INT PRIMARY KEY IDENTITY(1,1),
    RoleId INT NOT NULL FOREIGN KEY REFERENCES Roles(RoleId),
    Nom NVARCHAR(100) NOT NULL,
    Prenom NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    MotDePasse NVARCHAR(256) NOT NULL
);

CREATE TABLE Clients (
    ClientId INT PRIMARY KEY IDENTITY(1,1),
    Nom NVARCHAR(150) NOT NULL,
    Email NVARCHAR(150) NOT NULL,
    Pays NVARCHAR(100) NOT NULL,
    Telephone NVARCHAR(50) NOT NULL
);

CREATE TABLE Produits (
    ProduitId INT PRIMARY KEY IDENTITY(1,1),
    Reference NVARCHAR(50) NOT NULL,
    Designation NVARCHAR(200) NOT NULL,
    Poids DECIMAL(10,2) NOT NULL,
    Unite NVARCHAR(20) NOT NULL
);

CREATE TABLE Transitaires (
    TransitaireId INT PRIMARY KEY IDENTITY(1,1),
    Nom NVARCHAR(150) NOT NULL,
    Pays NVARCHAR(100) NOT NULL,
    Contact NVARCHAR(150) NOT NULL
);

CREATE TABLE DemandesExport (
    DemandeId INT PRIMARY KEY IDENTITY(1,1),
    ClientId INT NOT NULL FOREIGN KEY REFERENCES Clients(ClientId),
    ProduitId INT NOT NULL FOREIGN KEY REFERENCES Produits(ProduitId),
    UtilisateurId INT NOT NULL FOREIGN KEY REFERENCES Utilisateurs(UtilisateurId),
    Quantite INT NOT NULL,
    DateDemande DATETIME NOT NULL DEFAULT GETDATE(),
    Statut NVARCHAR(50) NOT NULL DEFAULT 'Créée'
);

CREATE TABLE Cotations (
    CotationId INT PRIMARY KEY IDENTITY(1,1),
    DemandeId INT NOT NULL FOREIGN KEY REFERENCES DemandesExport(DemandeId),
    TransitaireId INT NOT NULL FOREIGN KEY REFERENCES Transitaires(TransitaireId),
    Prix DECIMAL(10,2) NOT NULL,
    DateCotation DATETIME NOT NULL DEFAULT GETDATE(),
    Commentaire NVARCHAR(500) NULL
);
GO

-- Seed roles
INSERT INTO Roles (Nom) VALUES ('Admin'), ('Commercial'), ('Logisticien');

-- Seed admin user (password: Admin123 hashed in SHA256)
INSERT INTO Utilisateurs (RoleId, Nom, Prenom, Email, MotDePasse)
VALUES (1, 'Admin', 'System', 'admin@plateforme.com',
        '3b612c75a7b5048a435fb6ec81e52ff92d6d795a8b5a9c17070f6a63c97a53b2');

-- Seed sample commercial
INSERT INTO Utilisateurs (RoleId, Nom, Prenom, Email, MotDePasse)
VALUES (2, 'Elmakkioui', 'Abdessadeq', 'commercial@plateforme.com',
        '3b612c75a7b5048a435fb6ec81e52ff92d6d795a8b5a9c17070f6a63c97a53b2');

-- Seed sample logisticien
INSERT INTO Utilisateurs (RoleId, Nom, Prenom, Email, MotDePasse)
VALUES (3, 'Merbouhi', 'Meriem', 'logisticien@plateforme.com',
        '3b612c75a7b5048a435fb6ec81e52ff92d6d795a8b5a9c17070f6a63c97a53b2');

-- password for all seed users is: Admin123
GO

-- ─── MIGRATIONS ──────────────────────────────────────────────────────────────
-- Run these once against an existing database to apply the new schema changes.

USE PlateformeExport;
GO

-- 1. Make DemandeId nullable in Cotations (was NOT NULL)
ALTER TABLE Cotations DROP CONSTRAINT FK__Cotations__Deman__5CD6CB2B;
ALTER TABLE Cotations ALTER COLUMN DemandeId INT NULL;
ALTER TABLE Cotations ADD CONSTRAINT FK__Cotations__Deman__5CD6CB2B
    FOREIGN KEY (DemandeId) REFERENCES DemandesExport(DemandeId);

-- 2. Make TransitaireId nullable in Cotations (was NOT NULL)
ALTER TABLE Cotations DROP CONSTRAINT FK__Cotations__Trans__5DCAEF64;
ALTER TABLE Cotations ALTER COLUMN TransitaireId INT NULL;
ALTER TABLE Cotations ADD CONSTRAINT FK__Cotations__Trans__5DCAEF64
    FOREIGN KEY (TransitaireId) REFERENCES Transitaires(TransitaireId);

-- 3. Add CommandeId to Cotations (links a cotation to a Commande)
ALTER TABLE Cotations ADD CommandeId INT NULL;
ALTER TABLE Cotations ADD CONSTRAINT FK_Cotations_Commandes
    FOREIGN KEY (CommandeId) REFERENCES Commandes(CommandeId);

-- 4. Add TransitaireId to Commandes (assigned at expedition step)
ALTER TABLE Commandes ADD TransitaireId INT NULL;
ALTER TABLE Commandes ADD CONSTRAINT FK_Commandes_Transitaires
    FOREIGN KEY (TransitaireId) REFERENCES Transitaires(TransitaireId);

-- 5. Seed sample transitaires for testing
INSERT INTO Transitaires (Nom, Pays, Contact) VALUES
    (N'Maroc Express Transit', N'Maroc',   N'contact@marocexpress.ma'),
    (N'Euro Freight Solutions', N'France', N'info@eurofreight.fr'),
    (N'Global Transit Ltd',     N'Espagne',N'support@globaltransit.es');
GO
