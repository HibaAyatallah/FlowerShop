# Configuration SQL Server - Résumé Rapide

## ✅ Ce qui a été fait

Votre projet FleurShop a été configuré pour utiliser **SQL Server** au lieu de la base de données en mémoire.

### Modifications effectuées :

1. **FleurShop.csproj** - Packages mis à jour :
   - ✅ `Microsoft.EntityFrameworkCore.SqlServer` (pour SQL Server)
   - ✅ `Microsoft.EntityFrameworkCore.Tools` (pour les migrations)
   - ✅ `Microsoft.EntityFrameworkCore.Design` (pour les outils de conception)

2. **appsettings.json** - Chaîne de connexion ajoutée :
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=FleurShopDb;..."
   }
   ```

3. **Program.cs** - Configuration mise à jour :
   - Utilise maintenant `UseSqlServer` au lieu de `UseInMemoryDatabase`
   - Utilise `DbInitializer` pour l'initialisation des données

4. **DbInitializer.cs** - Nouvelle classe créée :
   - Initialise la base de données automatiquement
   - Ajoute 8 fleurs de test

5. **CreateDatabase.sql** - Script SQL manuel créé :
   - Permet de créer la base de données manuellement si nécessaire

## 🚀 Comment démarrer (3 options)

### Option 1 : Démarrage Automatique (Recommandé)

L'application créera automatiquement la base de données au premier lancement :

```powershell
cd c:\Users\hibaa\dotnet\FleurShop
dotnet build
dotnet run
```

✅ **Avantages** : Simple, rapide, aucune configuration manuelle
❌ **Inconvénients** : Pas de contrôle sur les migrations

### Option 2 : Utiliser les Migrations EF Core (Professionnel)

Pour un contrôle total avec les migrations :

```powershell
# 1. Installer l'outil EF Core (une seule fois)
dotnet tool install --global dotnet-ef

# 2. Créer la migration initiale
dotnet ef migrations add InitialCreate

# 3. Appliquer la migration
dotnet ef database update

# 4. Lancer l'application
dotnet run
```

✅ **Avantages** : Contrôle total, historique des changements, déploiement professionnel
❌ **Inconvénients** : Nécessite l'installation de dotnet-ef

### Option 3 : Script SQL Manuel

Si vous préférez créer la base de données manuellement :

1. Ouvrez **SQL Server Management Studio** ou **Azure Data Studio**
2. Connectez-vous à votre serveur SQL
3. Ouvrez le fichier `CreateDatabase.sql`
4. Exécutez le script
5. Lancez l'application : `dotnet run`

✅ **Avantages** : Contrôle total, personnalisation facile
❌ **Inconvénients** : Plus manuel, nécessite un outil SQL

## 🔧 Modifier la Chaîne de Connexion

Éditez `appsettings.json` selon votre configuration :

### Pour SQL Server LocalDB (par défaut) :
```json
"Server=(localdb)\\mssqllocaldb;Database=FleurShopDb;Trusted_Connection=True;..."
```

### Pour SQL Server Express :
```json
"Server=localhost\\SQLEXPRESS;Database=FleurShopDb;Trusted_Connection=True;..."
```

### Pour SQL Server avec authentification :
```json
"Server=localhost;Database=FleurShopDb;User Id=sa;Password=VotreMotDePasse;..."
```

### Pour SQL Server Azure :
```json
"Server=votreserveur.database.windows.net;Database=FleurShopDb;User Id=admin;Password=MotDePasse;..."
```

## 📊 Structure de la Base de Données

Votre base de données `FleurShopDb` contiendra :

### Tables :
- **Fleurs** - Catalogue des fleurs (8 fleurs de test)
- **PanierItems** - Articles dans les paniers des utilisateurs
- **Commandes** - Commandes passées
- **CommandeItems** - Détails des articles commandés

### Relations :
- `PanierItems.FleurId` → `Fleurs.Id`
- `CommandeItems.FleurId` → `Fleurs.Id`
- `CommandeItems.CommandeId` → `Commandes.Id`

## 🔍 Vérifier que ça fonctionne

### 1. Vérifier la connexion SQL Server

```powershell
# Pour LocalDB
sqllocaldb info
sqllocaldb start mssqllocaldb
```

### 2. Compiler le projet

```powershell
dotnet build
```

Si vous voyez "Build succeeded", c'est bon ! ✅

### 3. Lancer l'application

```powershell
dotnet run
```

Ouvrez : `https://localhost:5001`

### 4. Vérifier la base de données

Avec SQL Server Management Studio :
1. Connectez-vous à `(localdb)\mssqllocaldb`
2. Explorez `FleurShopDb` → Tables
3. Clic droit sur `Fleurs` → "Select Top 1000 Rows"
4. Vous devriez voir 8 fleurs ! 🌸

## ❓ Résolution des Problèmes

### Erreur : "Cannot open database"
**Solution** : SQL Server LocalDB n'est pas démarré
```powershell
sqllocaldb start mssqllocaldb
```

### Erreur : "Login failed"
**Solution** : Vérifiez votre chaîne de connexion dans `appsettings.json`

### Erreur : "dotnet ef not found"
**Solution** : Installez l'outil
```powershell
dotnet tool install --global dotnet-ef
```

### Erreur : "A network-related error occurred"
**Solution** : SQL Server n'est pas installé
- Installez SQL Server LocalDB : https://aka.ms/ssdtfullsetup

### La base de données est vide
**Solution** : Vérifiez que `DbInitializer.Initialize()` est appelé dans `Program.cs`

## 📚 Commandes Utiles

```powershell
# Voir les migrations
dotnet ef migrations list

# Créer une nouvelle migration
dotnet ef migrations add NomMigration

# Appliquer les migrations
dotnet ef database update

# Supprimer la dernière migration
dotnet ef migrations remove

# Supprimer la base de données
dotnet ef database drop

# Générer un script SQL
dotnet ef migrations script -o migration.sql
```

## 🎯 Prochaines Étapes

Une fois que tout fonctionne :

1. ✅ Testez l'ajout de fleurs
2. ✅ Testez le panier d'achat
3. ✅ Passez une commande de test
4. 📊 Vérifiez les données dans SQL Server
5. 🔒 Ajoutez l'authentification (optionnel)
6. 🚀 Déployez votre application (optionnel)

## 📖 Documentation Complète

Pour plus de détails, consultez :
- **GUIDE_SQL_SERVER.md** - Guide complet et détaillé
- **README.md** - Documentation du projet
- **CreateDatabase.sql** - Script SQL manuel

## 🆘 Besoin d'aide ?

Si vous rencontrez des problèmes :
1. Vérifiez les logs dans la console
2. Consultez le GUIDE_SQL_SERVER.md
3. Vérifiez que SQL Server est installé et démarré
4. Testez la chaîne de connexion

---

**Bon développement ! 🌸**
