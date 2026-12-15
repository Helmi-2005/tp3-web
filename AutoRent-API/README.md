# Auto Rent — Web API RESTful (TP Séance 3)
**Membres du groupe :helmi adoini
## Architecture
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
