# CovoitTN PRO — .NET 10 Full Stack

## Nouvelles fonctionnalités PRO

| Feature | Technologie | Fichiers |
|---|---|---|
| 💬 Chat temps réel | SignalR | `Hubs/ChatHub.cs`, `Views/Chat/` |
| ⭐ Système de notes | EF Core | `Models/Rating.cs`, `Controllers/RatingsController.cs` |
| 📍 Google Maps | JS API | `Views/Offres/Details.cshtml` |
| 📱 Mobile responsive | CSS Grid + Flexbox | `wwwroot/css/site.css` |
| 🔍 Filtres avancés | LINQ | `Controllers/OffresController.cs` |

## Structure du projet

```
CovoiturageApp/
├── Controllers/
│   ├── AccountController.cs
│   ├── ChatController.cs        ← NOUVEAU
│   ├── HomeController.cs
│   ├── MessagesController.cs
│   ├── OffresController.cs      ← mis à jour (filtres avancés)
│   └── RatingsController.cs     ← NOUVEAU
├── Hubs/
│   └── ChatHub.cs               ← NOUVEAU (SignalR)
├── Models/
│   ├── ApplicationUser.cs       ← mis à jour
│   ├── ChatMessage.cs           ← NOUVEAU
│   ├── Message.cs
│   ├── Offre.cs                 ← mis à jour (coordonnées GPS)
│   └── Rating.cs                ← NOUVEAU
├── Views/
│   ├── Chat/
│   │   ├── MesConversations.cshtml   ← NOUVEAU
│   │   └── Offre.cshtml             ← NOUVEAU (chat SignalR)
│   ├── Ratings/
│   │   └── Profil.cshtml            ← NOUVEAU
│   └── Offres/Details.cshtml        ← mis à jour (map + notes)
└── wwwroot/css/site.css             ← redesign complet PRO
```

## Installation — 5 étapes

### 1. Créer le projet dans Visual Studio 2022
- New Project → ASP.NET Core Web App (MVC)
- Nom : `CovoiturageApp`, Framework : .NET 10

### 2. Copier les fichiers
Copiez tout le contenu de ce zip dans votre projet.

### 3. Installer les packages NuGet
Ouvrir **Package Manager Console** :
```
Install-Package Microsoft.AspNetCore.Identity.EntityFrameworkCore -IncludePrerelease
Install-Package Microsoft.EntityFrameworkCore.SqlServer -IncludePrerelease
Install-Package Microsoft.EntityFrameworkCore.Tools -IncludePrerelease
Install-Package Microsoft.AspNetCore.SignalR -Version 1.1.0
```

### 4. Google Maps API Key
Dans `Views/Offres/Details.cshtml` et `Views/Offres/Create.cshtml`,
remplacez `YOUR_GOOGLE_MAPS_API_KEY` par votre vraie clé :
1. Allez sur https://console.cloud.google.com
2. Activez "Maps JavaScript API" + "Directions API"
3. Créez une clé API et collez-la

### 5. Base de données
```
Add-Migration ProUpgrade
Update-Database
```

Puis **F5** !

## Notes importantes

- Le chat SignalR fonctionne en local sans configuration supplémentaire
- Les coordonnées GPS (LatDepart, LngDepart...) sont optionnelles — la carte n'apparaît que si renseignées
- Pour la production, configurez SignalR avec Azure SignalR Service
