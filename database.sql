IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'PlateformeExport')
    CREATE DATABASE PlateformeExport;
GO

USE PlateformeExport;
GO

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
    ClientId  INT           PRIMARY KEY IDENTITY(1,1),
    Nom       NVARCHAR(150) NOT NULL,
    Email     NVARCHAR(150) NOT NULL,
    Pays      NVARCHAR(100) NOT NULL,
    Telephone NVARCHAR(50)  NOT NULL
);

CREATE TABLE Produits (
    ProduitId   INT           PRIMARY KEY IDENTITY(1,1),
    Reference   NVARCHAR(50)  NOT NULL,
    Designation NVARCHAR(200) NOT NULL,
    Poids       DECIMAL(10,2) NOT NULL,
    Unite       NVARCHAR(20)  NOT NULL
);

CREATE TABLE Transitaires (
    TransitaireId INT           PRIMARY KEY IDENTITY(1,1),
    Nom           NVARCHAR(150) NOT NULL,
    Pays          NVARCHAR(100) NOT NULL,
    Contact       NVARCHAR(150) NOT NULL
);

CREATE TABLE DemandesExport (
    DemandeId     INT          PRIMARY KEY IDENTITY(1,1),
    ClientId      INT          NULL,
    ProduitId     INT          NULL,
    UtilisateurId INT          NULL,
    Quantite      INT          NOT NULL,
    DateDemande   DATETIME     NOT NULL DEFAULT GETDATE(),
    Statut        NVARCHAR(50) NOT NULL DEFAULT 'Creee',
    CONSTRAINT FK_DemandesExport_Clients      FOREIGN KEY (ClientId)      REFERENCES Clients(ClientId),
    CONSTRAINT FK_DemandesExport_Produits     FOREIGN KEY (ProduitId)     REFERENCES Produits(ProduitId),
    CONSTRAINT FK_DemandesExport_Utilisateurs FOREIGN KEY (UtilisateurId) REFERENCES Utilisateurs(UtilisateurId)
);

CREATE TABLE Commandes (
    CommandeId            INT           PRIMARY KEY IDENTITY(1,1),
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

CREATE TABLE Cotations (
    CotationId    INT           PRIMARY KEY IDENTITY(1,1),
    DemandeId     INT           NULL,
    TransitaireId INT           NULL,
    CommandeId    INT           NULL,
    Prix          DECIMAL(10,2) NOT NULL,
    DateCotation  DATETIME      NOT NULL DEFAULT GETDATE(),
    Commentaire   NVARCHAR(500) NULL,
    CONSTRAINT FK__Cotations__Deman__5CD6CB2B FOREIGN KEY (DemandeId)     REFERENCES DemandesExport(DemandeId),
    CONSTRAINT FK__Cotations__Trans__5DCAEF64 FOREIGN KEY (TransitaireId) REFERENCES Transitaires(TransitaireId),
    CONSTRAINT FK_Cotations_Commandes         FOREIGN KEY (CommandeId)    REFERENCES Commandes(CommandeId)
);

CREATE TABLE CommandeLignes (
    LigneId    INT PRIMARY KEY IDENTITY(1,1),
    CommandeId INT NOT NULL,
    ProduitId  INT NULL,
    Quantite   INT NOT NULL,
    CONSTRAINT FK_CommandeLignes_Commandes FOREIGN KEY (CommandeId) REFERENCES Commandes(CommandeId) ON DELETE CASCADE,
    CONSTRAINT FK_CommandeLignes_Produits  FOREIGN KEY (ProduitId)  REFERENCES Produits(ProduitId)
);
GO

CREATE TABLE HistoriqueCommandes (
    HistoriqueId      INT           PRIMARY KEY IDENTITY(1,1),
    CommandeId        INT           NOT NULL,
    AncienStatut      NVARCHAR(100) NULL,
    NouveauStatut     NVARCHAR(100) NOT NULL,
    ModifiePar        NVARCHAR(200) NOT NULL,
    DateModification  DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_HistoriqueCommandes_Commandes FOREIGN KEY (CommandeId) REFERENCES Commandes(CommandeId) ON DELETE CASCADE
);
GO

INSERT INTO Roles (Nom) VALUES (N'Admin'), (N'Commercial'), (N'Logisticien'), (N'Client');

-- password for all seed users: Admin123
INSERT INTO Utilisateurs (RoleId, Nom, Prenom, Email, MotDePasse) VALUES
(1, N'Admin',      N'System',     N'admin@plateforme.com',       N'3b612c75a7b5048a435fb6ec81e52ff92d6d795a8b5a9c17070f6a63c97a53b2'),
(2, N'Elmakkioui', N'Abdessadeq', N'commercial@plateforme.com',  N'3b612c75a7b5048a435fb6ec81e52ff92d6d795a8b5a9c17070f6a63c97a53b2'),
(3, N'Merbouhi',   N'Meriem',     N'logisticien@plateforme.com', N'3b612c75a7b5048a435fb6ec81e52ff92d6d795a8b5a9c17070f6a63c97a53b2'),
(4, N'Client',     N'Demo',       N'client@plateforme.com',      N'3b612c75a7b5048a435fb6ec81e52ff92d6d795a8b5a9c17070f6a63c97a53b2');

INSERT INTO Transitaires (Nom, Pays, Contact) VALUES
(N'Maroc Express Transit',  N'Maroc',   N'contact@marocexpress.ma'),
(N'Euro Freight Solutions', N'France',  N'info@eurofreight.fr'),
(N'Global Transit Ltd',     N'Espagne', N'support@globaltransit.es');
GO