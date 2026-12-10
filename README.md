# ZpotOn – Backend (REST API)

ZpotOn viser, hvor mange ledige parkeringspladser der er i hver zone på Zealands parkeringsplads.
Dette repo indeholder backenden: et REST API i C# (ASP.NET Core, .NET 10), som modtager data fra en
Raspberry Pi, gemmer dem i en SQL-database og leverer data til frontenden.

**Live API (Azure):** https://sem3-backend-ghgzb0d0cec4hwfx.norwayeast-01.azurewebsites.net
**Swagger:** https://sem3-backend-ghgzb0d0cec4hwfx.norwayeast-01.azurewebsites.net/swagger

## Arkitektur

Raspberry Pi (kamera/sensor) → REST API på Azure → SQL Server-database → Vue-frontend

Koden er delt op i lag:
- `api/Controllers` – modtager HTTP-requests (Car, ParkingSpot, Auth)
- `api/Services` – forretningslogik, fx kald til tredjeparts-API'et Nummerplade.net
- `api/Repositories` – adgang til databasen via Entity Framework Core
- `api/Data` – `ZpotOnDbContext` (forbindelsen til databasen)
- `api/Migrations` – opretter tabellerne i databasen
- `api_xunit` – unit tests med xUnit

## Endpoints

| Metode | Endpoint | Beskrivelse |
|---|---|---|
| GET | `/api/ParkingSpot` | Alle zoner med kapacitet og ledige pladser |
| GET | `/api/ParkingSpot/{id}` | Én zone ud fra id |
| GET | `/api/ParkingSpot/zone/{zone}` | Én zone ud fra navn (fx A) |
| POST | `/api/ParkingSpot/signal` | Signal fra Raspberry Pi, når en bil kører ind/ud |
| GET | `/api/Car` | Alle registrerede biler |
| GET | `/api/Car/{id}` | Én bil ud fra id |
| POST | `/api/Car` | Registrér en bil (nummerplade) |

## Kør projektet lokalt

**Krav:** Visual Studio 2022 (eller nyere) med .NET 10 SDK og adgang til en SQL Server-database.

1. Klon repoet:
   ```
   git clone https://github.com/ddnoergaard/sem3_exam_backend.git
   ```
2. Åbn `backend.slnx` i Visual Studio.
3. Tilføj en connection string og API-nøgle i `api/appsettings.Development.json`
   (de ligger ikke i repoet af sikkerhedshensyn):
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "<din connection string>"
   },
   "API_KEYS": {
     "NummerpladeNET": "<din API-nøgle fra nummerplade.net>"
   }
   ```
4. Opret tabellerne i databasen: Åbn **Tools → NuGet Package Manager → Package Manager Console** og kør:
   ```
   Update-Database
   ```
5. Tryk **F5** for at starte API'et. Swagger åbner på https://localhost:7200/swagger

## Kør testene

Åbn **Test → Test Explorer** i Visual Studio og klik **Run All Tests**.

Integrationstests er lavet i Postman, og UI-tests med Selenium ligger i repoet
[sem3_exam_uiTest](https://github.com/ddnoergaard/sem3_exam_uiTest).
