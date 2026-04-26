# 🌸 FleurShop - Index de Documentation

Bienvenue dans la documentation complète de FleurShop, votre plateforme e-commerce de vente de fleurs!

## 📚 Documentation Disponible

### 🚀 Pour Démarrer

1. **[DEMARRAGE_RAPIDE.md](DEMARRAGE_RAPIDE.md)** ⭐ **COMMENCEZ ICI!**
   - Guide de démarrage rapide en 3 options
   - Configuration SQL Server simplifiée
   - Vérifications et tests
   - Résolution rapide des problèmes

2. **[README.md](README.md)**
   - Vue d'ensemble du projet
   - Fonctionnalités principales
   - Installation et utilisation
   - Structure du projet

### 🗄️ Configuration SQL Server

3. **[GUIDE_SQL_SERVER.md](GUIDE_SQL_SERVER.md)**
   - Guide complet et détaillé
   - Toutes les options de configuration
   - Commandes Entity Framework Core
   - Résolution approfondie des problèmes

4. **[MIGRATION_SQL_SERVER.md](MIGRATION_SQL_SERVER.md)**
   - Résumé des modifications effectuées
   - Comparaison InMemory vs SQL Server
   - Fichiers modifiés
   - Structure de la base de données

### 💾 Scripts SQL

5. **[CreateDatabase.sql](CreateDatabase.sql)**
   - Script de création manuelle de la base de données
   - Création de toutes les tables
   - Insertion des données de test
   - Création des index

6. **[RequetesUtiles.sql](RequetesUtiles.sql)**
   - Collection de requêtes SQL utiles
   - Statistiques et rapports
   - Gestion du stock
   - Analyse des ventes

## 🎯 Guides par Scénario

### Scénario 1 : Premier Lancement
```
1. Lisez DEMARRAGE_RAPIDE.md
2. Choisissez l'option de démarrage (A, B ou C)
3. Lancez l'application
4. Testez dans le navigateur
```

### Scénario 2 : Configuration SQL Server Détaillée
```
1. Lisez GUIDE_SQL_SERVER.md
2. Vérifiez l'installation de SQL Server
3. Configurez la chaîne de connexion
4. Créez les migrations
5. Lancez l'application
```

### Scénario 3 : Création Manuelle de la Base
```
1. Ouvrez SSMS ou Azure Data Studio
2. Exécutez CreateDatabase.sql
3. Vérifiez les tables créées
4. Lancez l'application
```

### Scénario 4 : Analyse des Données
```
1. Ouvrez RequetesUtiles.sql
2. Connectez-vous à FleurShopDb
3. Exécutez les requêtes souhaitées
4. Analysez les résultats
```

## 📁 Structure du Projet

```
FleurShop/
│
├── 📄 Documentation
│   ├── README.md                    # Vue d'ensemble
│   ├── DEMARRAGE_RAPIDE.md         # ⭐ Démarrage rapide
│   ├── GUIDE_SQL_SERVER.md         # Guide SQL Server
│   ├── MIGRATION_SQL_SERVER.md     # Résumé des modifications
│   ├── INDEX.md                    # Ce fichier
│   ├── CreateDatabase.sql          # Script création DB
│   └── RequetesUtiles.sql          # Requêtes SQL
│
├── 🎮 Controllers/
│   ├── FleursController.cs         # CRUD des fleurs
│   ├── PanierController.cs         # Gestion panier
│   └── HomeController.cs           # Page d'accueil
│
├── 📊 Models/
│   ├── Fleur.cs                    # Modèle Fleur
│   ├── PanierItem.cs               # Modèle Panier
│   ├── Commande.cs                 # Modèle Commande
│   └── ErrorViewModel.cs           # Gestion erreurs
│
├── 🗄️ Data/
│   ├── ApplicationDbContext.cs     # Contexte EF Core
│   └── DbInitializer.cs            # Initialisation DB
│
├── 🎨 Views/
│   ├── Fleurs/                     # Vues des fleurs
│   │   ├── Index.cshtml            # Liste
│   │   ├── Create.cshtml           # Créer
│   │   ├── Edit.cshtml             # Modifier
│   │   ├── Details.cshtml          # Détails
│   │   └── Delete.cshtml           # Supprimer
│   ├── Panier/                     # Vues du panier
│   │   ├── Index.cshtml            # Panier
│   │   ├── Commander.cshtml        # Commande
│   │   └── Confirmation.cshtml     # Confirmation
│   └── Shared/
│       └── _Layout.cshtml          # Layout principal
│
├── ⚙️ Configuration
│   ├── Program.cs                  # Configuration app
│   ├── appsettings.json            # Paramètres
│   └── FleurShop.csproj            # Fichier projet
│
└── 🌐 wwwroot/                     # Fichiers statiques
    ├── css/
    ├── js/
    └── lib/
```

## 🔧 Commandes Rapides

### Compilation et Exécution
```powershell
# Compiler
dotnet build

# Exécuter
dotnet run

# Restaurer les packages
dotnet restore
```

### Entity Framework Core
```powershell
# Créer une migration
dotnet ef migrations add NomMigration

# Appliquer les migrations
dotnet ef database update

# Lister les migrations
dotnet ef migrations list

# Supprimer la dernière migration
dotnet ef migrations remove

# Supprimer la base de données
dotnet ef database drop
```

### SQL Server LocalDB
```powershell
# Voir les instances
sqllocaldb info

# Démarrer LocalDB
sqllocaldb start mssqllocaldb

# Arrêter LocalDB
sqllocaldb stop mssqllocaldb
```

## 🎓 Concepts Clés

### CRUD (Create, Read, Update, Delete)
- **Create** : Ajouter de nouvelles fleurs
- **Read** : Afficher et rechercher des fleurs
- **Update** : Modifier les informations
- **Delete** : Supprimer des fleurs

### Panier d'Achat
- Gestion par session utilisateur
- Calcul automatique des totaux
- Modification des quantités
- Validation du stock

### Base de Données
- **Entity Framework Core** : ORM pour .NET
- **SQL Server** : Système de gestion de base de données
- **Migrations** : Gestion des changements de schéma
- **DbContext** : Point d'accès à la base de données

## 📖 Ressources Externes

### Documentation Officielle
- [ASP.NET Core MVC](https://docs.microsoft.com/aspnet/core/mvc/)
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
- [SQL Server](https://docs.microsoft.com/sql/)
- [Bootstrap 5](https://getbootstrap.com/docs/5.0/)

### Outils Recommandés
- [Visual Studio 2022](https://visualstudio.microsoft.com/)
- [Visual Studio Code](https://code.visualstudio.com/)
- [SQL Server Management Studio](https://aka.ms/ssmsfullsetup)
- [Azure Data Studio](https://aka.ms/azuredatastudio)

## ❓ FAQ Rapide

### Comment démarrer l'application?
```powershell
cd c:\Users\hibaa\dotnet\FleurShop
dotnet run
```

### Où est la base de données?
- LocalDB : `(localdb)\mssqllocaldb`
- Nom : `FleurShopDb`

### Comment voir les données?
- Utilisez SSMS ou Azure Data Studio
- Connectez-vous à `(localdb)\mssqllocaldb`
- Explorez la base `FleurShopDb`

### Comment ajouter des fleurs?
1. Lancez l'application
2. Cliquez sur "Ajouter une fleur"
3. Remplissez le formulaire
4. Cliquez sur "Créer"

### Comment tester le panier?
1. Sur la page d'accueil, cliquez sur "Panier" sur une fleur
2. Accédez au panier via la navigation
3. Modifiez les quantités
4. Cliquez sur "Passer la commande"

## 🆘 Besoin d'Aide?

### Problèmes Courants

1. **"Cannot open database"**
   - Solution : `sqllocaldb start mssqllocaldb`

2. **"Build failed"**
   - Solution : `dotnet restore` puis `dotnet build`

3. **"dotnet ef not found"**
   - Solution : `dotnet tool install --global dotnet-ef`

4. **Page blanche**
   - Vérifiez la console pour les erreurs
   - Vérifiez que la base de données est créée

### Où Chercher?

1. **DEMARRAGE_RAPIDE.md** - Problèmes de démarrage
2. **GUIDE_SQL_SERVER.md** - Problèmes SQL Server
3. **Console de l'application** - Messages d'erreur
4. **Logs SQL Server** - Erreurs de base de données

## 🎯 Checklist de Démarrage

- [ ] SQL Server LocalDB installé
- [ ] Packages NuGet restaurés (`dotnet restore`)
- [ ] Projet compilé (`dotnet build`)
- [ ] Base de données créée (automatique au premier lancement)
- [ ] Application lancée (`dotnet run`)
- [ ] Navigateur ouvert sur `https://localhost:5001`
- [ ] 8 fleurs visibles sur la page d'accueil
- [ ] Test d'ajout au panier réussi
- [ ] Test de commande réussi

## 📞 Support

Pour toute question ou problème :
1. Consultez la documentation appropriée
2. Vérifiez les logs de l'application
3. Testez les requêtes SQL dans RequetesUtiles.sql
4. Vérifiez la configuration dans appsettings.json

---

**Bonne utilisation de FleurShop! 🌸**

*Dernière mise à jour : Décembre 2025*
