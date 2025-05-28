# Integratieproject 1 - Academiejaar 2024-2025

---

## ✨ Team: Codestorm

### 👥 Teamleden

* **Said Khalaf** — Project Manager en Ontwikkelaar
* **Ka Leung** — Ontwikkelaar
* **Mark Ng** — Ontwikkelaar
* **Jori Roos** — AI Specialist
* **Anass Elhamdoaui** — Cloud en Netwerk beheerder

---

## 💡 Projectomschrijving

**PanelApp** is een uitgebreide webapplicatie, ontwikkeld als onderdeel van Integratieproject 1. Het platform stroomlijnt het beheer van burgerpanels. Kernfunctionaliteiten:

### 🔢 Functionaliteiten

* **Panelbeheer:** Aanmaken/configureren van panels (grootte, beschrijving, logo).
* **Uitnodigingen & Selectie:** Versturen van uitnodigingen, genereren van **QR-codes**, selectie o.b.v. loting/criteria.
* **Kandidatenbeheer:** Registratie & beheer van kandidaat-panelleden met demografische info.
* **Ambitieniveaus & Criteria:** Beheer van niveaus en toelatingscriteria.
* **Vergaderingen & Aanbevelingen:** Beheer van vergaderingen, agenda's, documenten, aanbevelingen met stemming.
* **Communicatie:** Posts & updates op de panelpagina.

### 🧰 Interactieve Elementen

* **Quizzen:** Test kennis/mening. Quizbeheer voor admins. Resultaten koppelen aan ambitieniveaus.
* **Enquêtes (Surveys):** Integratie met Google Forms voor het verzamelen van feedback en data. Om hiervan gebruik te maken, moet de applicatie gedeployed zijn en moet de meest recente versie van het service-account worden gebruikt.

### 🌐 Technologische Integraties

* **Cloud Opslag:** Google Cloud Storage.
* **E-maildiensten:** Resend.
* **API's:** Externe integraties (zoals geodata).

> Gebouwd met **ASP.NET Core MVC** + **Entity Framework Core** (SQLite dev / PostgreSQL prod).

---

## 🚀 Aanvullende Informatie

### 📊 Vereisten

* .NET SDK (check `global.json` of `.csproj` ≤ .NET 8)
* (Optioneel) PostgreSQL / Redis voor productie setup

### 🚜 Setup

#### 1. Repository klonen

```powershell
git clone <repository-url>
cd PanelApp
```

#### 2. Configuratie

* **SQLite database** (`PanelAppDb.db` in `UI-MVC/`) wordt automatisch aangemaakt.
* (Optioneel) `.env` bestand in `UI-MVC/.env`:

```env
ASPNETCORE_ENVIRONMENT=Development
# DATABASE_URL="Host=localhost;..." # PostgreSQL voorbeeld
# REDIS_CONNECTION="localhost:6379"
# OPENAI_API_KEY="..."
# GOOGLE_APPLICATION_CREDENTIALS="pad/naar/service-account.json"
```

**Let op:** Resend API-token is hardcoded in `Program.cs`. Verplaats naar environment variabele voor productie.

#### 3. Database Migraties

```powershell
cd "UI-MVC"
dotnet ef database update
```

> Installeer indien nodig EF CLI: `dotnet tool install --global dotnet-ef`

#### 4. Start de Applicatie

```powershell
dotnet run
```

> Beschikbaar via `https://localhost:xxxx` of `http://localhost:yyyy`

---

### 👤 Testgebruikers & Data Seeded

* `IdentitySeeder` & `DataSeeder` in `DAL/EF/` en `UI-MVC/` zorgen voor:

    * **Admin gebruiker:** Zie `IdentitySeeder.cs` voor e-mail/wachtwoord (bv. `admin@example.com` / `AdminPassword123!`).
    * **HomePage content** & **Quiz data** bij initieel gebruik.

---

## 🛠️ Technologie & Functionaliteiten

* **ASP.NET Core MVC** — Applicatiestructuur
* **Entity Framework Core** — ORM voor DB-interactie
* **SQLite / PostgreSQL** — Databases
* **Redis** — Session management in productie
* **Identity Framework** — Auth/autorisatie (Admin, Organization, PanelMember)
* **QRCoder** — QR-code uitnodigingen
* **Quiz Engine** — Beheer quizzen & suggesties
* **Survey Manager** — Google Forms integratie
* **Resend** — E-mailnotificaties
* **Google Cloud Storage** — Bestandsopslag
* **DotNetEnv** — `.env` configuratie
* **QuestPDF** — PDF generatie
* **Client-side scripting** — Interactiviteit via JavaScript

---

## 📂 Projectstructuur

* `PanelApp.sln` — Rider Solution
* `BL/` — Business Logic (services, managers)
* `DAL/` — Data Access Layer (Repositories, EF en seeders)
* `Domain/` — Domeinmodellen
* `UI-MVC/` — Webapplicatie

    * `Controllers/Api/` — API controllers
    * `wwwroot/` — CSS, JS, afbeeldingen
    * `clientApp/` — TS client-side code en vite configuratie
    * `Views/` — Razor views
    * `Models/` — ViewModels en DTO's
* `Tests/` — Unit tests (indien aanwezig)

---

## 📚 Database

Standaardconfiguratie met **SQLite** (lokale `PanelAppDb.db`) zorgt voor directe werking na:

```bash
git clone
cd UI-MVC
dotnet ef database update
dotnet run
```

Geen handmatige setup vereist.

Voor productie: configureer **PostgreSQL** via environment variabelen.
