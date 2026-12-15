# Auto Rent — Web API RESTful (TP Séance 3)

Conversion de l'application MVC du TP Séance 2 en **API REST** : ASP.NET Core Web API, Entity Framework Core,
SQL Server LocalDB, **Swagger UI** et **collection Postman**. La couche de données (modèles, `DbContext`, repositories)
est reprise du TP 2 ; seuls les contrôleurs changent. Ils exposent des endpoints épurés : un attribut de méthode HTTP par action.

**Membres du groupe :** Nom Prénom 1 — Nom Prénom 2 *(à remplacer avant le dépôt)*

## Prérequis

| Outil | Remarque |
|---|---|
| **.NET 10 SDK** + **Visual Studio 2026** | Configuration par défaut du projet (comme au TP 2). |
| *ou* **.NET 8 LTS** + Visual Studio 2022 | L'énoncé l'autorise : dans `AutoRent.Api.csproj`, mettez `net8.0` et `<EfCoreVersion>8.0.*</EfCoreVersion>`. |
| **SQL Server LocalDB** | Fourni avec Visual Studio. Test : `sqllocaldb info`. |
| **Postman** (+ Newman en option) | Pour la collection de la partie 5. |

## Démarrage

1. Ouvrez `AutoRent.Api.sln` (la restauration NuGet est automatique).
2. **Créez la base** (étape 2.4) : Outils > Gestionnaire de package NuGet > Console du Gestionnaire de package :

   ```powershell
   Add-Migration InitialApiMigration
   Update-Database
   ```

   (ou en terminal : `dotnet ef migrations add InitialApiMigration` puis `dotnet ef database update`). Le dossier `Migrations/`
   n'est pas fourni : il se génère à partir du modèle. La base s'appelle `AutoRentApiDb`, **distincte de celle du TP 2**
   (sinon `Update-Database` échouerait : les tables existent déjà).
3. *(Facultatif)* `"Seed": { "DemoData": true }` dans `appsettings.json` pour obtenir 3 catégories et 4 véhicules au démarrage.
4. **Ctrl + F5** : le navigateur s'ouvre sur `https://localhost:7090/swagger`.

## Les endpoints

| Méthode | URL | Corps | Succès | Erreurs |
|---|---|---|---|---|
| GET | `/api/categories` | — | 200 + tableau JSON | — |
| GET | `/api/categories/{id}` | — | 200 | 404 |
| POST | `/api/categories` | JSON | **201** + en-tête `Location` | 400 |
| PUT | `/api/categories/{id}` | JSON avec `"id"` | **204** | 400 (id différent ou JSON invalide), 404 |
| DELETE | `/api/categories/{id}` | — | **204** | 404 |
| GET | `/api/voitures` | — | 200 (chaque voiture contient `categoryVoiture`) | — |
| GET | `/api/voitures/{id}` | — | 200 | 404 |
| GET | `/api/voitures/category/{categoryId}` | — | 200 (voitures de cette catégorie) | — |
| POST | `/api/voitures` | JSON | **201** + `Location` | 400 (validation, catégorie inconnue, matricule déjà pris) |
| PUT | `/api/voitures/{id}` | JSON avec `"id"` | **204** | 400, 404 |
| DELETE | `/api/voitures/{id}` | — | **204** | 404 |

Les erreurs 400 et 404 sont des objets *problem details* (RFC 7807), par exemple :

```json
{ "title": "One or more validation errors occurred.", "status": 400,
  "errors": { "Matricule": ["Ce matricule est déjà utilisé par un autre véhicule."] } }
```

Exemple de création (étape 4.2) :

```bash
curl -k -X POST https://localhost:7090/api/voitures -H "Content-Type: application/json" -d '{
  "marque": "Renault", "modele": "Clio 5", "matricule": "220-TN-1045",
  "annee": 2023, "prixJour": 85.00, "estDisponible": true, "categoryVoitureId": 1 }'
```

## Tester dans Swagger UI (étapes 3.2 et 4.2)

1. `POST /api/categories` ×3 (ex. Économique, Berline, Commerciale) : statut **201** et en-tête `Location`.
2. `GET /api/categories`, puis `GET /api/categories/1` (200) et `GET /api/categories/999` (**404**).
3. `PUT /api/categories/1` avec `"id": 1` dans le corps : **204**. Avec un autre id : **400**.
4. `POST /api/voitures` avec `categoryVoitureId` : 201 ; `GET /api/voitures` : chaque voiture contient son objet `categoryVoiture` ;
   `GET /api/voitures/category/1` : seulement les véhicules de la catégorie 1.
5. `DELETE` : **204**. Attention : supprimer une catégorie supprime aussi ses voitures (cascade, comme au TP 2).

## Postman (partie 5)

Le fichier `AutoRent_API.postman_collection.json` (Collection v2.1, à la racine) contient **26 requêtes** et **45 tests** `pm.test`.

1. Postman > **Import** > sélectionnez le fichier.
2. Settings > General > **SSL certificate verification = OFF** (certificat de développement auto-signé).
3. Collection > **Variables** : vérifiez `baseUrl` (`https://localhost:7090`, ou l'URL de votre projet). `categoryId`, `voitureId`
   et `matricule` sont renseignées automatiquement par les requêtes.
4. Lancez l'API puis **Run collection** : les dossiers s'enchaînent.

| Dossier | Contenu |
|---|---|
| `01 - Categories` | GET liste (les 3 tests de l'étape 5.4), POST, GET, 404, 400 de validation, PUT, PUT avec id incohérent, vérification, DELETE d'une catégorie temporaire |
| `02 - Voitures` | GET liste (avec `categoryVoiture`), POST, matricule en double (400), catégorie inconnue (400), tarif invalide (400), GET, 404, GET par catégorie, PUT, vérification, DELETE |
| `03 - Nettoyage` | Supprime la catégorie de test : la base retrouve son état initial, la collection est rejouable |

Le test « < 500 ms » est celui de l'énoncé ; le tout premier appel après le démarrage peut le dépasser (démarrage à froid) : renvoyez la requête.

Sans interface graphique, avec Newman : `npx newman run AutoRent_API.postman_collection.json --env-var "baseUrl=https://localhost:7090" --insecure`.

Le dépôt demande le nom `LocationVoitures_API.postman_collection.json` : renommez le fichier si votre enseignant attend exactement ce nom.

## Architecture

```
AutoRent-API/
├── AutoRent.Api.sln
├── AutoRent_API.postman_collection.json
└── AutoRent.Api/
    ├── Program.cs               contrôleurs + JSON, Swagger, DbContext, repositories (Scoped), pipeline
    ├── appsettings.json         chaîne de connexion LocalDB (AutoRentApiDb), option Seed:DemoData
    ├── AutoRent.Api.http        requêtes de test pour Visual Studio
    ├── Controllers/             CategoriesController, VoituresController (épurés)
    ├── Models/                  CategoryVoiture, Voiture (relation 1-N)
    ├── Data/                    ApplicationDbContext, DbSeeder
    ├── Repositories/            I… + implémentations EF Core (repris du TP 2)
    └── Infrastructure/          LowercaseParameterTransformer (URL en minuscules)
```

## Ce qui change par rapport au TP 2, et pourquoi

- **`ImageFile` supprimé** : en API, le client envoie `imageUrl` (texte), il ne téléverse pas de fichier (comme l'énoncé l'autorise).
- **`[JsonIgnore]` sur `CategoryVoiture.Voitures`** : le JSON d'une catégorie contient `id, libelle, description, imageUrl` (la forme montrée dans l'énoncé) et plus de boucle
  voiture → catégorie → voitures. `ReferenceHandler.IgnoreCycles` reste configuré comme filet de sécurité.
- **Routes en minuscules** : `/api/categories` (et non `/api/Categories`), y compris dans Swagger et dans `Location`.

## Garde-fous ajoutés aux contrôleurs

- L'`id` envoyé dans un POST est ignoré (`Id = 0`) : SQL Server le génère. Sans cela, un client qui poste un id déclenche une erreur 500.
- Pour une voiture : la catégorie doit exister (sinon 400 au lieu d'une erreur 500 de clé étrangère), le matricule est unique et normalisé (sans espaces, en majuscules),
  et l'objet `categoryVoiture` éventuellement renvoyé par le client est ignoré (on n'utilise que `categoryVoitureId`), pour qu'un `PUT` ne modifie pas la catégorie par ricochet.
- Le `201 Created` d'une voiture renvoie l'objet relu en base : il contient donc son `categoryVoiture`.
- `AddProblemDetails()` + `UseExceptionHandler()` : une exception non prévue donne un 500 au format JSON, sans trace technique en production.

## Dépannage

| Symptôme | Cause / solution |
|---|---|
| `Invalid object name 'CategoriesVoitures'` | Migration non appliquée : `Update-Database`. |
| `There is already an object named 'CategoriesVoitures'` | Vous utilisez la base du TP 2 : gardez `AutoRentApiDb`. |
| Postman : `SSL Error / self signed certificate` | Désactivez « SSL certificate verification » (étape 5.1). |
| Postman : `ECONNREFUSED` | L'API n'est pas lancée, ou le port de `baseUrl` ne correspond pas à celui de `launchSettings.json` (7090). |
| `net10.0` refusé | Visual Studio 2022 : passez le projet à `net8.0` (voir Prérequis). |

## Rendu GitHub

```bash
git init
git add .
git commit -m "TP Séance 3 - Web API RESTful, Swagger et Postman"
git branch -M main
git remote add origin https://github.com/<VOTRE_COMPTE>/<VOTRE_DEPOT>.git
git push -u origin main
```

Versionnez aussi le dossier `Migrations/` (après `Add-Migration`) et la collection Postman. Si vous avez complété la collection dans Postman,
ré-exportez-la (Export > Collection v2.1) à la racine du projet.
