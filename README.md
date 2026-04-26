# 🌸 FleurShop - Plateforme E-Commerce de Fleurs

## Description
FleurShop est une application web e-commerce développée en ASP.NET Core MVC pour la vente de fleurs en ligne. L'application offre une gestion complète des produits (CRUD), un système de panier d'achat et un processus de commande.

## Fonctionnalités

### 🌺 Gestion des Fleurs (CRUD)
- **Créer** : Ajouter de nouvelles fleurs avec nom, description, prix, catégorie, stock et image
- **Lire** : Afficher la liste des fleurs avec recherche et filtrage par catégorie
- **Mettre à jour** : Modifier les informations d'une fleur existante
- **Supprimer** : Retirer une fleur du catalogue

### 🛒 Panier d'Achat
- Ajouter des fleurs au panier
- Modifier les quantités
- Supprimer des articles
- Vider le panier
- Calcul automatique du total
- Gestion par session utilisateur

### 📦 Système de Commande
- Formulaire de commande avec validation
- Informations de livraison (nom, email, téléphone, adresse)
- Récapitulatif de commande
- Page de confirmation
- Mise à jour automatique du stock

## Technologies Utilisées

- **Framework** : ASP.NET Core 9.0 MVC
- **Langage** : C#
- **Base de données** : Entity Framework Core InMemory
- **Frontend** : 
  - Bootstrap 5
  - Bootstrap Icons
  - HTML5 / CSS3
  - JavaScript / jQuery
- **Architecture** : MVC (Model-View-Controller)

## Structure du Projet

```
FleurShop/
├── Controllers/
│   ├── FleursController.cs      # CRUD des fleurs
│   └── PanierController.cs      # Gestion du panier et commandes
├── Models/
│   ├── Fleur.cs                 # Modèle de fleur
│   ├── PanierItem.cs            # Item du panier
│   └── Commande.cs              # Commande et items de commande
├── Data/
│   └── ApplicationDbContext.cs  # Contexte EF Core
├── Views/
│   ├── Fleurs/
│   │   ├── Index.cshtml         # Liste des fleurs
│   │   ├── Create.cshtml        # Créer une fleur
│   │   ├── Edit.cshtml          # Modifier une fleur
│   │   ├── Details.cshtml       # Détails d'une fleur
│   │   └── Delete.cshtml        # Supprimer une fleur
│   ├── Panier/
│   │   ├── Index.cshtml         # Panier d'achat
│   │   ├── Commander.cshtml     # Formulaire de commande
│   │   └── Confirmation.cshtml  # Confirmation de commande
│   └── Shared/
│       └── _Layout.cshtml       # Layout principal
└── Program.cs                   # Configuration de l'application
```

## Installation et Exécution

### Prérequis
- .NET 9.0 SDK ou supérieur
- Un éditeur de code (Visual Studio, VS Code, Rider, etc.)

### Étapes d'installation

1. **Cloner ou télécharger le projet**
   ```bash
   cd c:\Users\hibaa\dotnet\FleurShop
   ```

2. **Restaurer les packages NuGet**
   ```bash
   dotnet restore
   ```

3. **Compiler le projet**
   ```bash
   dotnet build
   ```

4. **Lancer l'application**
   ```bash
   dotnet run
   ```

5. **Accéder à l'application**
   - Ouvrez votre navigateur
   - Accédez à : `https://localhost:5001` ou `http://localhost:5000`

## Utilisation

### Parcourir les Fleurs
1. La page d'accueil affiche toutes les fleurs disponibles
2. Utilisez la barre de recherche pour trouver des fleurs spécifiques
3. Filtrez par catégorie (Roses, Tulipes, Orchidées, etc.)

### Ajouter une Fleur (Admin)
1. Cliquez sur "Ajouter une fleur" dans la navigation
2. Remplissez le formulaire avec les informations
3. Cliquez sur "Créer"

### Acheter des Fleurs
1. Cliquez sur "Panier" sur une fleur pour l'ajouter au panier
2. Accédez au panier via l'icône dans la navigation
3. Ajustez les quantités si nécessaire
4. Cliquez sur "Passer la commande"
5. Remplissez vos informations de livraison
6. Confirmez la commande

## Données de Test

L'application est pré-chargée avec 5 fleurs :
- Rose Rouge - 3,50€
- Tulipe Jaune - 2,75€
- Orchidée Blanche - 15,99€
- Lys Oriental - 8,50€
- Tournesol - 4,25€

## Modèles de Données

### Fleur
- Id (int)
- Nom (string)
- Description (string)
- Prix (decimal)
- Categorie (string)
- Stock (int)
- ImageUrl (string)
- Disponible (bool)
- DateAjout (DateTime)

### PanierItem
- Id (int)
- FleurId (int)
- Quantite (int)
- PrixUnitaire (decimal)
- SessionId (string)
- DateAjout (DateTime)

### Commande
- Id (int)
- NomClient (string)
- Email (string)
- Telephone (string)
- AdresseLivraison (string)
- MontantTotal (decimal)
- DateCommande (DateTime)
- Statut (string)
- Items (List<CommandeItem>)

## Fonctionnalités Avancées

- **Validation des formulaires** : Validation côté serveur et client
- **Messages de feedback** : Notifications de succès/erreur avec TempData
- **Gestion du stock** : Mise à jour automatique lors des commandes
- **Sessions** : Panier persistant par session utilisateur
- **Design responsive** : Compatible mobile, tablette et desktop
- **Interface moderne** : Utilisation de gradients et animations

## Améliorations Futures

- [ ] Authentification et autorisation utilisateur
- [ ] Base de données persistante (SQL Server, PostgreSQL)
- [ ] Upload d'images pour les fleurs
- [ ] Système de paiement en ligne
- [ ] Historique des commandes
- [ ] Gestion des stocks avancée
- [ ] Système de notation et avis
- [ ] Newsletter et promotions
- [ ] Tableau de bord administrateur

## Auteur

Projet créé pour démontrer les capacités de développement d'une application e-commerce avec ASP.NET Core MVC.

## Licence

Ce projet est à usage éducatif et de démonstration.
