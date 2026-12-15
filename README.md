[README.md](https://github.com/user-attachments/files/36371379/README.md)
# CarParts

CarParts er et distribueret system til registrering af reservedele fra ophuggede biler. Mekanikeren lægger dele ind i databasen fra en mobilklient, og en administrator styrer medarbejdernes logins og adgang fra en desktopklient.

## Systemets dele

| Mappe | Program | Teknologi | Formål |
|---|---|---|---|
| `CarPartsAPI-master` | Web API | ASP.NET Core (.NET 10), MongoDB.Driver | Backend, som begge klienter taler med. Håndterer login (cookie), medarbejdere, opslag og statistik. |
| `carpartsflutter-master` | Mobilklient | Flutter (kører i Chrome) | Mekanikeren logger ind og opretter reservedele. Kræver en bruger med rollen **standard**. |
| `CarPartsMVVM-master` | Admin-klient | Avalonia 12 (MVVM, .NET 10) | Administratoren styrer medarbejdere og logins og ser dele og statistik. Kræver en bruger med rollen **admin**. |
| `Data til Databasen` | Testdata | JSON | Data til de tre collections i MongoDB. |

```
Flutter-klient (Chrome, port 52563) ─┐
                                      ├──>  CarParts API  ──>  MongoDB (localhost:27017, dbCarParts)
Avalonia admin-klient ───────────────┘
```

Hele systemet kører lokalt.

## Forudsætninger

Installer følgende før opsætningen:

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [MongoDB Community Server](https://www.mongodb.com/try/download/community), som skal køre på standardporten `27017`
- [MongoDB Compass](https://www.mongodb.com/products/compass) eller [MongoDB Database Tools](https://www.mongodb.com/try/download/database-tools) (`mongoimport`) til at importere data
- [Flutter SDK](https://docs.flutter.dev/get-started/install) (Dart 3.13 eller nyere) og Google Chrome
- Valgfrit: en IDE som Visual Studio 2022 eller JetBrains Rider

Kontrollér installationen:

```bash
dotnet --version
flutter doctor
```

## 1. Opsæt databasen

API'et forbinder til databasen med indstillingerne i `CarPartsAPI-master/CarPartsAPI.Server/appsettings.json`:

```json
"Mongo": {
  "ConnectionString": "mongodb://localhost:27017",
  "DatabaseName": "dbCarParts"
}
```

Opret databasen **`dbCarParts`** med tre collections. Navnene skal staves præcis sådan her, med stort forbogstav:

| Collection | Fil |
|---|---|
| `Employees` | `Data til Databasen/Employees.json` |
| `Posts` | `Data til Databasen/Posts.json` |
| `Statistics` | `Data til Databasen/Statistics.json` |

**Med MongoDB Compass:** Forbind til `mongodb://localhost:27017`, og opret databasen `dbCarParts` med de tre collections. Åbn derefter hver collection, vælg **Add Data → Import JSON or CSV file**, og vælg den tilhørende fil.

**Med terminalen** (kør kommandoerne fra projektets rodmappe):

```bash
mongoimport --db dbCarParts --collection Employees  --file "Data til Databasen/Employees.json"  --jsonArray
mongoimport --db dbCarParts --collection Posts      --file "Data til Databasen/Posts.json"      --jsonArray
mongoimport --db dbCarParts --collection Statistics --file "Data til Databasen/Statistics.json" --jsonArray
```

## 2. Start API'et (altid først)

```bash
cd CarPartsAPI-master/CarPartsAPI.Server
dotnet dev-certs https --trust     # kun første gang: stoler på udviklingscertifikatet til https
dotnet run --launch-profile https
```

API'et kører derefter på:

- `https://localhost:7525` (bruges af admin-klienten)
- `http://localhost:5444`

I udviklingstilstand vises API-beskrivelsen på `https://localhost:7525/openapi/v1.json`.

> Du kan også åbne `CarPartsAPI-master/CarPartsAPI.slnx` i Visual Studio eller Rider og starte projektet **CarPartsAPI.Server** med profilen **https**.

Lad API'et køre, og start klienterne i nye terminalvinduer.

## 3. Start admin-klienten (Avalonia)

Gå til mappen med projektet:

```bash
cd CarPartsMVVM-master/CarPartsMVVM
```

Installer DataGrid-pakken, som bruges til tabellerne i Avalonia. Kommandoen køres i terminalen i Avalonia-projektet:

```bash
dotnet add package Avalonia.Controls.DataGrid --version 12.1.1
```

Start klienten:

```bash
dotnet run
```

Log ind med en bruger, der har rollen **admin**. Se [Testbrugere](#testbrugere).

Admin-klienten forbinder til `https://localhost:7525`. Adressen er angivet i `CarPartsMVVM/App.axaml.cs`.

## 4. Start mobilklienten (Flutter)

```bash
cd carpartsflutter-master
flutter pub get
flutter run -d chrome --web-port=52563
```

Mobilklienten skal køre på port **52563**, fordi API'ets CORS-politik kun accepterer forespørgsler fra bestemte adresser, og `http://localhost:52563` er en af dem. Politikken ligger i `CarPartsAPI.Server/Configuration/WebServiceExtensions.cs`.

Log ind med en bruger, der har rollen **standard**. Se [Testbrugere](#testbrugere).

> **Bemærk:** API-adressen står i `lib/services/api_service.dart` (`baseUrl`). Den skal pege på den adresse, API'et faktisk kører på, f.eks. `http://localhost:5444`.

## Testbrugere

Testdataene i `Employees.json` indeholder disse brugere:

| Brugernavn | Adgangskode | Rolle | Kan bruges i |
|---|---|---|---|
| `aj` | `admin01` | admin | Admin-klienten |
| `mn` | `admin02` | admin | Admin-klienten |
| `lh` | `standard01` | standard | Mobilklienten |
| `sp` | `standard02` | standard | Mobilklienten |
| `ma` | `standard03` | standard | Mobilklienten |
| `cc` | `standard04` | standard | Mobilklienten |

I databasen er `Role` gemt som et tal: `0` betyder admin, og `1` betyder standard.

## Kør tests

Admin-klienten har et NUnit-testprojekt:

```bash
cd CarPartsMVVM-master/TestProject
dotnet test
```

## Fejlfinding

| Problem | Løsning |
|---|---|
| API'et kan ikke forbinde til MongoDB | Kontrollér, at MongoDB-tjenesten kører på `localhost:27017`. |
| Login virker, men der er ingen data | Kontrollér, at databasen hedder `dbCarParts`, og at collections hedder `Employees`, `Posts` og `Statistics`. |
| CORS-fejl i Chrome | Start Flutter med `--web-port=52563`. |
| Flutter får ingen forbindelse til API'et | Kontrollér, at `baseUrl` i `api_service.dart` svarer til API'ets port. |
| SSL- eller certifikatfejl i admin-klienten | Kør `dotnet dev-certs https --trust`, og start API'et med profilen `https`. |
| 401 eller 403 ved login | Brug en bruger med den rigtige rolle: admin til Avalonia og standard til Flutter. |
