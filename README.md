# Plateforme de vidéos

Plateforme web où chaque utilisateur peut téléverser, stocker et gérer ses vidéos dans un espace personnel.

## Fonctionnalités

- Créer un compte et se connecter
- Téléverser une vidéo MP4 ou WebM (500 Mo au maximum) avec une barre de progression
- Regarder, télécharger, modifier et supprimer ses vidéos
- Rechercher et trier ses vidéos
- Suivre l'espace utilisé (2 Go par personne)

## Technologies

- C# et ASP.NET Core (Razor Pages, .NET 10)
- Authentification par cookie, mots de passe hachés
- HTML, CSS et JavaScript sans bibliothèque externe

## Sécurité

- Une vidéo n'est accessible qu'à son propriétaire
- Les fichiers sont stockés hors du dossier public
- Le contenu du fichier est vérifié, pas seulement son extension
- Formulaires protégés contre les attaques CSRF, essais de connexion limités

## Lancer le projet

Il faut le [SDK .NET 10](https://dotnet.microsoft.com/download).

```bash
dotnet run
```

Le site s'ouvre sur http://localhost:5002.

## Structure

- `Program.cs` : configuration et adresse protégée des vidéos
- `Models/` : utilisateur et vidéo
- `Services/` : enregistrement des données et des fichiers
- `Pages/` : pages du site
- `wwwroot/` : style et script

## Limites

Les comptes et les fiches des vidéos sont enregistrés dans un fichier JSON (`App_Data/data.json`). Pour une vraie mise en ligne, il faudrait une base de données et un stockage de fichiers dédié.
