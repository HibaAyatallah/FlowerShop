-- Requêtes SQL Utiles pour FleurShop
-- Utilisez ces requêtes dans SSMS ou Azure Data Studio

USE FleurShopDb;
GO

-- ========================================
-- CONSULTATION DES DONNÉES
-- ========================================

-- Voir toutes les fleurs
SELECT * FROM Fleurs;

-- Voir les fleurs disponibles uniquement
SELECT * FROM Fleurs WHERE Disponible = 1;

-- Voir les fleurs par catégorie
SELECT Categorie, COUNT(*) as Nombre, AVG(Prix) as PrixMoyen
FROM Fleurs
GROUP BY Categorie
ORDER BY Nombre DESC;

-- Voir les fleurs en rupture de stock
SELECT * FROM Fleurs WHERE Stock < 10;

-- Voir les fleurs les plus chères
SELECT TOP 5 * FROM Fleurs ORDER BY Prix DESC;

-- ========================================
-- STATISTIQUES
-- ========================================

-- Statistiques générales
SELECT 
    COUNT(*) as NombreFleurs,
    SUM(Stock) as StockTotal,
    AVG(Prix) as PrixMoyen,
    MIN(Prix) as PrixMin,
    MAX(Prix) as PrixMax
FROM Fleurs;

-- Valeur totale du stock
SELECT 
    SUM(Prix * Stock) as ValeurTotaleStock,
    AVG(Prix * Stock) as ValeurMoyenneParFleur
FROM Fleurs;

-- Fleurs par catégorie avec statistiques
SELECT 
    Categorie,
    COUNT(*) as Nombre,
    SUM(Stock) as StockTotal,
    AVG(Prix) as PrixMoyen,
    MIN(Prix) as PrixMin,
    MAX(Prix) as PrixMax
FROM Fleurs
GROUP BY Categorie
ORDER BY Nombre DESC;

-- ========================================
-- COMMANDES
-- ========================================

-- Voir toutes les commandes
SELECT * FROM Commandes ORDER BY DateCommande DESC;

-- Voir les commandes avec détails
SELECT 
    c.Id,
    c.NomClient,
    c.Email,
    c.MontantTotal,
    c.DateCommande,
    c.Statut,
    COUNT(ci.Id) as NombreArticles
FROM Commandes c
LEFT JOIN CommandeItems ci ON c.Id = ci.CommandeId
GROUP BY c.Id, c.NomClient, c.Email, c.MontantTotal, c.DateCommande, c.Statut
ORDER BY c.DateCommande DESC;

-- Détails d'une commande spécifique (remplacez 1 par l'ID de la commande)
SELECT 
    c.Id as CommandeId,
    c.NomClient,
    c.Email,
    c.Telephone,
    c.AdresseLivraison,
    c.DateCommande,
    c.Statut,
    f.Nom as Fleur,
    ci.Quantite,
    ci.PrixUnitaire,
    (ci.Quantite * ci.PrixUnitaire) as SousTotal
FROM Commandes c
INNER JOIN CommandeItems ci ON c.Id = ci.CommandeId
INNER JOIN Fleurs f ON ci.FleurId = f.Id
WHERE c.Id = 1;

-- Chiffre d'affaires total
SELECT 
    SUM(MontantTotal) as ChiffreAffairesTotal,
    AVG(MontantTotal) as PanierMoyen,
    COUNT(*) as NombreCommandes
FROM Commandes;

-- Chiffre d'affaires par jour
SELECT 
    CAST(DateCommande AS DATE) as Date,
    COUNT(*) as NombreCommandes,
    SUM(MontantTotal) as ChiffreAffaires
FROM Commandes
GROUP BY CAST(DateCommande AS DATE)
ORDER BY Date DESC;

-- Top 5 des clients
SELECT TOP 5
    NomClient,
    Email,
    COUNT(*) as NombreCommandes,
    SUM(MontantTotal) as TotalDepense
FROM Commandes
GROUP BY NomClient, Email
ORDER BY TotalDepense DESC;

-- ========================================
-- PRODUITS LES PLUS VENDUS
-- ========================================

-- Fleurs les plus vendues
SELECT 
    f.Nom,
    f.Categorie,
    SUM(ci.Quantite) as QuantiteVendue,
    SUM(ci.Quantite * ci.PrixUnitaire) as ChiffreAffaires
FROM CommandeItems ci
INNER JOIN Fleurs f ON ci.FleurId = f.Id
GROUP BY f.Nom, f.Categorie
ORDER BY QuantiteVendue DESC;

-- Catégories les plus vendues
SELECT 
    f.Categorie,
    SUM(ci.Quantite) as QuantiteVendue,
    SUM(ci.Quantite * ci.PrixUnitaire) as ChiffreAffaires,
    COUNT(DISTINCT ci.CommandeId) as NombreCommandes
FROM CommandeItems ci
INNER JOIN Fleurs f ON ci.FleurId = f.Id
GROUP BY f.Categorie
ORDER BY ChiffreAffaires DESC;

-- ========================================
-- PANIER
-- ========================================

-- Voir tous les paniers actifs
SELECT 
    SessionId,
    COUNT(*) as NombreArticles,
    SUM(Quantite) as QuantiteTotale,
    SUM(Quantite * PrixUnitaire) as MontantTotal
FROM PanierItems
GROUP BY SessionId;

-- Détails d'un panier (remplacez 'session-id' par l'ID de session)
SELECT 
    pi.Id,
    f.Nom,
    f.Prix,
    pi.Quantite,
    pi.PrixUnitaire,
    (pi.Quantite * pi.PrixUnitaire) as SousTotal
FROM PanierItems pi
INNER JOIN Fleurs f ON pi.FleurId = f.Id
WHERE pi.SessionId = 'session-id';

-- Paniers abandonnés (plus de 24h)
SELECT 
    SessionId,
    COUNT(*) as NombreArticles,
    SUM(Quantite * PrixUnitaire) as MontantPotentiel,
    MAX(DateAjout) as DerniereActivite
FROM PanierItems
WHERE DateAjout < DATEADD(DAY, -1, GETDATE())
GROUP BY SessionId;

-- ========================================
-- GESTION DU STOCK
-- ========================================

-- Alertes stock faible (moins de 10)
SELECT 
    Nom,
    Categorie,
    Stock,
    Prix,
    CASE 
        WHEN Stock = 0 THEN 'RUPTURE'
        WHEN Stock < 5 THEN 'CRITIQUE'
        WHEN Stock < 10 THEN 'FAIBLE'
    END as Alerte
FROM Fleurs
WHERE Stock < 10
ORDER BY Stock ASC;

-- Valeur du stock par catégorie
SELECT 
    Categorie,
    SUM(Stock) as StockTotal,
    SUM(Stock * Prix) as ValeurStock
FROM Fleurs
GROUP BY Categorie
ORDER BY ValeurStock DESC;

-- ========================================
-- MISE À JOUR DES DONNÉES
-- ========================================

-- Augmenter le stock d'une fleur
UPDATE Fleurs 
SET Stock = Stock + 20 
WHERE Id = 1;

-- Modifier le prix d'une fleur
UPDATE Fleurs 
SET Prix = 4.99 
WHERE Id = 1;

-- Marquer une fleur comme indisponible
UPDATE Fleurs 
SET Disponible = 0 
WHERE Id = 1;

-- Changer le statut d'une commande
UPDATE Commandes 
SET Statut = 'Livrée' 
WHERE Id = 1;

-- Appliquer une réduction de 10% sur une catégorie
UPDATE Fleurs 
SET Prix = Prix * 0.9 
WHERE Categorie = 'Roses';

-- ========================================
-- NETTOYAGE
-- ========================================

-- Supprimer les paniers abandonnés (plus de 7 jours)
DELETE FROM PanierItems 
WHERE DateAjout < DATEADD(DAY, -7, GETDATE());

-- Supprimer les fleurs en rupture de stock depuis longtemps
DELETE FROM Fleurs 
WHERE Stock = 0 
AND Disponible = 0 
AND DateAjout < DATEADD(MONTH, -6, GETDATE());

-- ========================================
-- RAPPORTS AVANCÉS
-- ========================================

-- Rapport mensuel des ventes
SELECT 
    YEAR(DateCommande) as Annee,
    MONTH(DateCommande) as Mois,
    COUNT(*) as NombreCommandes,
    SUM(MontantTotal) as ChiffreAffaires,
    AVG(MontantTotal) as PanierMoyen
FROM Commandes
GROUP BY YEAR(DateCommande), MONTH(DateCommande)
ORDER BY Annee DESC, Mois DESC;

-- Performance par catégorie
SELECT 
    f.Categorie,
    COUNT(DISTINCT ci.CommandeId) as NombreCommandes,
    SUM(ci.Quantite) as QuantiteVendue,
    SUM(ci.Quantite * ci.PrixUnitaire) as ChiffreAffaires,
    AVG(ci.PrixUnitaire) as PrixMoyen
FROM CommandeItems ci
INNER JOIN Fleurs f ON ci.FleurId = f.Id
GROUP BY f.Categorie
ORDER BY ChiffreAffaires DESC;

-- Taux de conversion (commandes / paniers)
SELECT 
    (SELECT COUNT(DISTINCT SessionId) FROM PanierItems) as PaniersActifs,
    (SELECT COUNT(*) FROM Commandes) as CommandesPassees,
    CAST((SELECT COUNT(*) FROM Commandes) * 100.0 / 
         NULLIF((SELECT COUNT(DISTINCT SessionId) FROM PanierItems), 0) 
         AS DECIMAL(5,2)) as TauxConversion;

-- ========================================
-- VUES UTILES
-- ========================================

-- Créer une vue pour les fleurs populaires
CREATE OR ALTER VIEW VueFleursPoulaires AS
SELECT 
    f.Id,
    f.Nom,
    f.Categorie,
    f.Prix,
    f.Stock,
    ISNULL(SUM(ci.Quantite), 0) as TotalVendu,
    ISNULL(COUNT(DISTINCT ci.CommandeId), 0) as NombreCommandes
FROM Fleurs f
LEFT JOIN CommandeItems ci ON f.Id = ci.FleurId
GROUP BY f.Id, f.Nom, f.Categorie, f.Prix, f.Stock;
GO

-- Utiliser la vue
SELECT * FROM VueFleursPoulaires ORDER BY TotalVendu DESC;

-- ========================================
-- PROCÉDURES STOCKÉES
-- ========================================

-- Procédure pour obtenir le top des ventes
CREATE OR ALTER PROCEDURE sp_TopVentes
    @Limite INT = 10
AS
BEGIN
    SELECT TOP (@Limite)
        f.Nom,
        f.Categorie,
        SUM(ci.Quantite) as QuantiteVendue,
        SUM(ci.Quantite * ci.PrixUnitaire) as ChiffreAffaires
    FROM CommandeItems ci
    INNER JOIN Fleurs f ON ci.FleurId = f.Id
    GROUP BY f.Nom, f.Categorie
    ORDER BY QuantiteVendue DESC;
END
GO

-- Utiliser la procédure
EXEC sp_TopVentes @Limite = 5;

-- ========================================
-- SAUVEGARDE ET MAINTENANCE
-- ========================================

-- Vérifier la taille de la base de données
EXEC sp_spaceused;

-- Voir toutes les tables et leur taille
EXEC sp_MSforeachtable 'EXEC sp_spaceused ''?''';

-- Réindexer toutes les tables
EXEC sp_MSforeachtable 'ALTER INDEX ALL ON ? REBUILD';

-- Mettre à jour les statistiques
EXEC sp_updatestats;

PRINT 'Requêtes SQL chargées avec succès!';
