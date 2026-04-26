-- Script de création manuelle de la base de données FleurShop
-- Utilisez ce script si vous préférez créer la base de données manuellement

-- Créer la base de données
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'FleurShopDb')
BEGIN
    CREATE DATABASE FleurShopDb;
END
GO

USE FleurShopDb;
GO

-- Table Fleurs
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Fleurs')
BEGIN
    CREATE TABLE Fleurs (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Nom NVARCHAR(100) NOT NULL,
        Description NVARCHAR(500) NOT NULL,
        Prix DECIMAL(18,2) NOT NULL,
        Categorie NVARCHAR(50) NOT NULL,
        Stock INT NOT NULL,
        ImageUrl NVARCHAR(200),
        Disponible BIT NOT NULL DEFAULT 1,
        DateAjout DATETIME2 NOT NULL DEFAULT GETDATE()
    );
END
GO

-- Table PanierItems
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PanierItems')
BEGIN
    CREATE TABLE PanierItems (
        Id INT PRIMARY KEY IDENTITY(1,1),
        FleurId INT NOT NULL,
        Quantite INT NOT NULL,
        PrixUnitaire DECIMAL(18,2) NOT NULL,
        SessionId NVARCHAR(450) NOT NULL,
        DateAjout DATETIME2 NOT NULL DEFAULT GETDATE(),
        FOREIGN KEY (FleurId) REFERENCES Fleurs(Id)
    );
END
GO

-- Table Commandes
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Commandes')
BEGIN
    CREATE TABLE Commandes (
        Id INT PRIMARY KEY IDENTITY(1,1),
        NomClient NVARCHAR(100) NOT NULL,
        Email NVARCHAR(256) NOT NULL,
        Telephone NVARCHAR(20) NOT NULL,
        AdresseLivraison NVARCHAR(200) NOT NULL,
        MontantTotal DECIMAL(18,2) NOT NULL,
        DateCommande DATETIME2 NOT NULL DEFAULT GETDATE(),
        Statut NVARCHAR(50) NOT NULL DEFAULT 'En attente'
    );
END
GO

-- Table CommandeItems
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CommandeItems')
BEGIN
    CREATE TABLE CommandeItems (
        Id INT PRIMARY KEY IDENTITY(1,1),
        CommandeId INT NOT NULL,
        FleurId INT NOT NULL,
        Quantite INT NOT NULL,
        PrixUnitaire DECIMAL(18,2) NOT NULL,
        FOREIGN KEY (CommandeId) REFERENCES Commandes(Id) ON DELETE CASCADE,
        FOREIGN KEY (FleurId) REFERENCES Fleurs(Id)
    );
END
GO

-- Insérer des données de test
IF NOT EXISTS (SELECT * FROM Fleurs)
BEGIN
    INSERT INTO Fleurs (Nom, Description, Prix, Categorie, Stock, ImageUrl, Disponible, DateAjout)
    VALUES 
        ('Rose Rouge', 'Magnifique rose rouge symbolisant l''amour et la passion', 3.50, 'Roses', 50, '/images/rose-rouge.jpg', 1, GETDATE()),
        ('Tulipe Jaune', 'Tulipe jaune éclatante, parfaite pour égayer votre journée', 2.75, 'Tulipes', 40, '/images/tulipe-jaune.jpg', 1, GETDATE()),
        ('Orchidée Blanche', 'Orchidée blanche élégante et raffinée', 15.99, 'Orchidées', 20, '/images/orchidee-blanche.jpg', 1, GETDATE()),
        ('Lys Oriental', 'Lys oriental parfumé aux pétales délicats', 8.50, 'Lys', 30, '/images/lys-oriental.jpg', 1, GETDATE()),
        ('Tournesol', 'Grand tournesol lumineux apportant joie et chaleur', 4.25, 'Tournesols', 35, '/images/tournesol.jpg', 1, GETDATE()),
        ('Pivoine Rose', 'Pivoine rose délicate au parfum envoûtant', 6.99, 'Pivoines', 25, '/images/pivoine-rose.jpg', 1, GETDATE()),
        ('Gerbera Orange', 'Gerbera orange vif, symbole de joie et d''optimisme', 3.25, 'Gerberas', 45, '/images/gerbera-orange.jpg', 1, GETDATE()),
        ('Iris Bleu', 'Iris bleu majestueux, fleur de l''élégance', 4.75, 'Iris', 30, '/images/iris-bleu.jpg', 1, GETDATE());
END
GO

-- Créer des index pour améliorer les performances
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Fleurs_Categorie')
BEGIN
    CREATE INDEX IX_Fleurs_Categorie ON Fleurs(Categorie);
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Fleurs_Disponible')
BEGIN
    CREATE INDEX IX_Fleurs_Disponible ON Fleurs(Disponible);
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_PanierItems_SessionId')
BEGIN
    CREATE INDEX IX_PanierItems_SessionId ON PanierItems(SessionId);
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_CommandeItems_CommandeId')
BEGIN
    CREATE INDEX IX_CommandeItems_CommandeId ON CommandeItems(CommandeId);
END
GO

-- Vérifier les données
SELECT 'Fleurs' as TableName, COUNT(*) as NombreEnregistrements FROM Fleurs
UNION ALL
SELECT 'PanierItems', COUNT(*) FROM PanierItems
UNION ALL
SELECT 'Commandes', COUNT(*) FROM Commandes
UNION ALL
SELECT 'CommandeItems', COUNT(*) FROM CommandeItems;
GO

PRINT 'Base de données FleurShopDb créée avec succès!';
GO
