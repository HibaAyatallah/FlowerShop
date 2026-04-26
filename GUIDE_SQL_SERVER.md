# Guide de Configuration SQL Server pour FleurShop

## Étape 1 : Vérifier l'installation de SQL Server

Vous avez besoin de l'une des options suivantes :
- **SQL Server LocalDB** (recommandé pour le développement)
- **SQL Server Express**
- **SQL Server complet**

### Vérifier si LocalDB est installé :
```powershell
sqllocaldb info
```

Si LocalDB n'est pas installé, téléchargez-le depuis :
https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb

## Étape 2 : Options de Chaîne de Connexion

Dans `appsettings.json`, vous pouvez utiliser différentes chaînes de connexion :

### Option 1 : SQL Server LocalDB (Déjà configuré)
```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=FleurShopDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

### Option 2 : SQL Server Express
```json
"DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=FleurShopDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

### Option 3 : SQL Server avec authentification
```json
"DefaultConnection": "Server=localhost;Database=FleurShopDb;User Id=votre_utilisateur;Password=votre_mot_de_passe;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

### Option 4 : SQL Server distant
```json
"DefaultConnection": "Server=nom_serveur;Database=FleurShopDb;User Id=utilisateur;Password=mot_de_passe;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

## Étape 3 : Installer l'outil Entity Framework Core

Ouvrez PowerShell en tant qu'administrateur et exécutez :

```powershell
dotnet tool install --global dotnet-ef
```

Si déjà installé, mettez-le à jour :
```powershell
dotnet tool update --global dotnet-ef
```

## Étape 4 : Créer la Migration Initiale

Dans le répertoire du projet, exécutez :

```powershell
cd c:\Users\hibaa\dotnet\FleurShop
dotnet ef migrations add InitialCreate
```

Cette commande va créer un dossier `Migrations` avec les fichiers de migration.

## Étape 5 : Appliquer la Migration à la Base de Données

```powershell
dotnet ef database update
```

Cette commande va :
- Créer la base de données `FleurShopDb` si elle n'existe pas
- Créer toutes les tables (Fleurs, PanierItems, Commandes, CommandeItems)
- Insérer les données de test

## Étape 6 : Lancer l'Application

```powershell
dotnet run
```

Puis ouvrez votre navigateur à : `https://localhost:5001`

## Commandes Utiles

### Voir les migrations disponibles
```powershell
dotnet ef migrations list
```

### Supprimer la dernière migration (si non appliquée)
```powershell
dotnet ef migrations remove
```

### Créer une nouvelle migration après modification des modèles
```powershell
dotnet ef migrations add NomDeLaMigration
```

### Revenir à une migration spécifique
```powershell
dotnet ef database update NomDeLaMigration
```

### Supprimer la base de données
```powershell
dotnet ef database drop
```

### Générer un script SQL
```powershell
dotnet ef migrations script -o migration.sql
```

## Vérification de la Base de Données

### Avec SQL Server Management Studio (SSMS)
1. Téléchargez SSMS : https://aka.ms/ssmsfullsetup
2. Connectez-vous à `(localdb)\mssqllocaldb`
3. Explorez la base de données `FleurShopDb`

### Avec Azure Data Studio
1. Téléchargez : https://aka.ms/azuredatastudio
2. Connectez-vous à votre serveur
3. Explorez les tables

### Avec Visual Studio
1. Ouvrez "SQL Server Object Explorer"
2. Connectez-vous à `(localdb)\mssqllocaldb`
3. Naviguez vers `FleurShopDb`

## Résolution des Problèmes

### Erreur : "Cannot open database"
- Vérifiez que SQL Server LocalDB est installé
- Exécutez : `sqllocaldb start mssqllocaldb`

### Erreur : "Login failed"
- Vérifiez votre chaîne de connexion
- Assurez-vous que l'authentification Windows est activée

### Erreur : "dotnet ef not found"
- Réinstallez l'outil : `dotnet tool install --global dotnet-ef --version 9.0.0`
- Redémarrez votre terminal

### La base de données n'est pas créée
- Vérifiez que la migration a été créée : `dotnet ef migrations list`
- Appliquez manuellement : `dotnet ef database update`

## Migration depuis InMemory vers SQL Server

Si vous avez déjà des données en mémoire que vous voulez conserver :

1. Les données de test sont déjà dans `ApplicationDbContext.cs` (méthode `OnModelCreating`)
2. Elles seront automatiquement insérées lors de la première migration
3. Si vous voulez ajouter plus de données, modifiez la méthode `HasData` dans `ApplicationDbContext.cs`

## Exemple de Requête SQL Directe

Pour vérifier vos données :

```sql
-- Voir toutes les fleurs
SELECT * FROM Fleurs;

-- Voir toutes les commandes
SELECT * FROM Commandes;

-- Voir les items de commande avec détails
SELECT ci.*, f.Nom, f.Prix 
FROM CommandeItems ci
INNER JOIN Fleurs f ON ci.FleurId = f.Id;

-- Statistiques
SELECT 
    COUNT(*) as NombreFleurs,
    SUM(Stock) as StockTotal,
    AVG(Prix) as PrixMoyen
FROM Fleurs;
```

## Sauvegarde et Restauration

### Créer une sauvegarde
```powershell
dotnet ef migrations script -o backup.sql
```

### Exporter les données
Utilisez SSMS ou Azure Data Studio pour exporter vers CSV/Excel

## Prochaines Étapes

Une fois SQL Server configuré, vous pouvez :
- Ajouter des index pour améliorer les performances
- Implémenter des procédures stockées
- Ajouter des triggers pour l'audit
- Configurer la réplication pour la haute disponibilité
