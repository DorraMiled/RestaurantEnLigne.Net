# Restaurant En Ligne - Tp4Auth

Application web de gestion de restaurant en ligne développée avec ASP.NET Core MVC.

## 📋 Description

Cette application permet de gérer un restaurant en ligne avec un système complet de gestion des produits, ingrédients, commandes et authentification des utilisateurs. Les clients peuvent parcourir le menu, ajouter des articles à leur panier et passer des commandes.

## 🛠️ Technologies Utilisées

- **Framework**: ASP.NET Core 8.0 MVC
- **Base de données**: SQL Server avec Entity Framework Core
- **Authentification**: ASP.NET Core Identity
- **IDE**: Visual Studio 2022
- **Langage**: C# 12.0
- **Frontend**: Razor Views, HTML5, CSS3, JavaScript

## ✨ Fonctionnalités

### Gestion des Produits
- Création, modification et suppression de produits
- Association d'images aux produits
- Gestion des catégories de produits
- Association des ingrédients aux produits

### Gestion des Ingrédients
- CRUD complet des ingrédients
- Suivi des ingrédients par produit

### Gestion des Commandes
- Système de panier d'achat
- Passage de commandes
- Suivi du statut des commandes
- Système d'avis et commentaires sur les commandes
- Gestion des articles de commande

### Authentification et Autorisation
- Inscription et connexion des utilisateurs
- Gestion des profils utilisateurs via ASP.NET Identity
- Sécurisation des endpoints

## 📦 Prérequis

Avant de commencer, assurez-vous d'avoir installé :

- [Visual Studio 2022](https://visualstudio.microsoft.com/) ou version ultérieure
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/sql-server) (Express ou version complète)
- [SQL Server Management Studio](https://docs.microsoft.com/sql/ssms/) (optionnel)

## 🚀 Installation

### 1. Cloner le projet

```bash
git clone [URL_DU_REPOSITORY]
cd Tp4Auth
```

### 2. Ouvrir le projet dans Visual Studio

1. Ouvrez Visual Studio 2022
2. Cliquez sur `File` → `Open` → `Project/Solution`
3. Sélectionnez le fichier `Tp4Auth.sln`

### 3. Configuration de la base de données

1. Ouvrez le fichier `appsettings.json`
2. Modifiez la chaîne de connexion selon votre configuration SQL Server :

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=RestaurantDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

### 4. Appliquer les migrations

Ouvrez la **Console du Gestionnaire de package** dans Visual Studio :
- `Tools` → `NuGet Package Manager` → `Package Manager Console`

Exécutez les commandes suivantes :

```powershell
Update-Database
```

Cela créera la base de données et appliquera toutes les migrations existantes.

### 5. Restaurer les packages NuGet

Dans Visual Studio, faites un clic droit sur la solution et sélectionnez :
- `Restore NuGet Packages`

Ou via la console :

```powershell
dotnet restore
```

## ▶️ Lancement de l'application

### Depuis Visual Studio

1. Appuyez sur `F5` ou cliquez sur le bouton `IIS Express` / `Tp4Auth`
2. L'application s'ouvrira automatiquement dans votre navigateur par défaut

### En ligne de commande

```bash
dotnet run
```

L'application sera accessible à l'adresse : `https://localhost:5001` ou `http://localhost:5000`

## 📁 Structure du Projet

```
Tp4Auth/
├── Areas/
│   └── Identity/          # Pages d'authentification personnalisées
├── Controllers/           # Contrôleurs MVC
│   ├── HomeController.cs
│   ├── IngredientsController.cs
│   ├── OrdersController.cs
│   └── ProductsController.cs
├── Data/                  # Contexte de base de données
│   ├── ApplicationDbContext.cs
│   └── Migrations/        # Migrations Entity Framework
├── Models/                # Modèles de données
│   ├── Product.cs
│   ├── Ingredient.cs
│   ├── Order.cs
│   ├── OrderItem.cs
│   ├── Category.cs
│   └── ApplicationUser.cs
├── Views/                 # Vues Razor
│   ├── Home/
│   ├── Products/
│   ├── Ingredients/
│   ├── Orders/
│   └── Shared/
├── wwwroot/              # Fichiers statiques
│   ├── css/
│   ├── js/
│   ├── images/
│   └── lib/
├── appsettings.json      # Configuration de l'application
└── Program.cs            # Point d'entrée de l'application
```

## 🗄️ Modèle de Données

### Entités Principales

- **Product** : Représente un produit du menu
- **Ingredient** : Ingrédients utilisés dans les produits
- **ProductIngredient** : Table de liaison entre produits et ingrédients
- **Category** : Catégories de produits
- **Order** : Commandes des clients
- **OrderItem** : Articles dans une commande
- **ApplicationUser** : Utilisateurs de l'application (hérite d'IdentityUser)

## 🔧 Configuration

### appsettings.json

Configurez les paramètres suivants selon votre environnement :

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Votre_Chaine_De_Connexion"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### Identity Configuration

L'authentification est configurée dans le fichier `Program.cs` avec les options par défaut d'ASP.NET Identity.

## 📝 Migrations de Base de Données

### Historique des Migrations

- `CreateIdentitySchema` : Schéma initial d'Identity
- `mg1` : Migration initiale du modèle
- `AddedImageUrl` : Ajout d'URL d'image aux produits
- `mg2` : Mise à jour du modèle
- `addOrderStatus` : Ajout du statut de commande
- `mg3` : Évolution du modèle
- `AddAvisToOrders` : Ajout du système d'avis
- `addCommentaireOrder` : Ajout des commentaires sur les commandes
- `mg4commentaire` : Mise à jour des commentaires

### Créer une nouvelle migration

```powershell
Add-Migration NomDeLaMigration
Update-Database
```

## 👥 Utilisation

### Compte Administrateur

Après le premier lancement, vous pouvez créer un compte administrateur pour gérer les produits et ingrédients.

### Flux Utilisateur

1. **Inscription/Connexion** : Créez un compte ou connectez-vous
2. **Navigation** : Parcourez les produits disponibles
3. **Panier** : Ajoutez des produits au panier
4. **Commande** : Validez votre commande
5. **Suivi** : Consultez le statut de vos commandes
6. **Avis** : Laissez un avis sur vos commandes

## 🐛 Dépannage

### Erreur de connexion à la base de données

Vérifiez que :
- SQL Server est en cours d'exécution
- La chaîne de connexion est correcte dans `appsettings.json`
- Vous avez exécuté `Update-Database`

### Erreur de packages NuGet

Exécutez :
```powershell
dotnet restore
dotnet clean
dotnet build
```

### Port déjà utilisé

Modifiez les ports dans `Properties/launchSettings.json`

## 📚 Ressources

- [Documentation ASP.NET Core](https://docs.microsoft.com/aspnet/core)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)
- [ASP.NET Core Identity](https://docs.microsoft.com/aspnet/core/security/authentication/identity)

## 📄 Licence

Ce projet est développé dans un cadre académique.

## 👨‍💻 Auteur

Développé avec Visual Studio 2022 dans le cadre du cours de Génie Logiciel - Semestre 2

---

**Note** : Assurez-vous de ne pas commiter les fichiers `appsettings.Development.json` avec des informations sensibles dans un dépôt public.
