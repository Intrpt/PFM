# PFM – Personal Finance Manager

Eine kleine Single-User-Anwendung, mit der man persönliche Einnahmen und Ausgaben erfasst. Jede Transaktion
gehört zu einer Einnahmen- oder Ausgabenkategorie, und Ausgabenkategorien können ein monatliches Budget
(Ausgabenlimit) bekommen. Die Monatsübersicht zeigt Gesamteinnahmen und -ausgaben, die Summen pro Kategorie,
Budget vs. Ist und die Kategorie mit den höchsten Ausgaben. Das Backend ist eine ASP.NET Core 10 REST API mit
EF Core und SQLite, das Frontend eine Angular 22 Single-Page-App mit Angular Material.

## Funktionen

| Anforderung | Umsetzung |
| --- | --- |
| Transaktionen | Einnahmen- und Ausgabentransaktionen anlegen, bearbeiten, löschen und auflisten. Jede Transaktion hat einen Namen, ein Datum, einen positiven Betrag in EUR und eine Kategorie; der Typ der Kategorie entscheidet, ob sie als Einnahme oder Ausgabe zählt. Filter nach Monat oder Jahr, Kategorie und Name. |
| Kategorien | Kategorien vom Typ `Income` oder `Expense` anlegen, aktualisieren, löschen und auflisten. |
| Budgets | Ein Ausgabenlimit pro Ausgabenkategorie und Monat. Jedes Budget wird mit den tatsächlichen Ausgaben zurückgegeben (`spent`, `remaining`, `isExceeded`, `exceededBy`); Überschreitungen werden in der UI hervorgehoben, z. B. "Budget €300.00, spent €310.00 – over by €10.00". |
| Monatsübersicht | Gesamteinnahmen, Gesamtausgaben, Saldo, Summen pro Kategorie, Budget vs. Ist für jedes Budget des Monats und die Ausgabenkategorie mit den höchsten Ausgaben. |
| API-Testsammlung | Swagger UI und eine Postman Collection mit Tests für jeden Endpoint sowie einem End-to-End-Szenario. |
| Deployment | `docker compose up` startet Backend und Frontend; alternativ lassen sich beide wie unten beschrieben lokal starten. |

Zusätzliche Funktionen:

- Ausgewählter Monat und ausgewählte Kategorie stehen in der URL (`?month=YYYY-MM&category=<id>`) und und überstehen ein Neuladen.
- Suche nach Transaktionen per Name (serverseitige Teilstring-Suche).
- Kategorie-Chips mit Warnsymbol, wenn das Budget der Kategorie im ausgewählten Monat überschritten ist. Ist eine Kategorie ausgewählt, zeigt die App ihr Budget, den verbleibenden Betrag und bei Überschreitung einen Hinweis.
- Dialog mit der Monatsübersicht und einem `Print` Button.
- Eingabe in Fremdwährung: Beim Anlegen oder Bearbeiten einer Transaktion kann ein Betrag in einer anderen Währung eingegeben werden. Der Wechselkurs zu EUR für das Transaktionsdatum wird von der öffentlichen [Frankfurter API](https://frankfurter.dev) (`api.frankfurter.dev/v2`, ohne API-Key) geladen und lässt sich von Hand anpassen. Gespeichert wird der umgerechnete EUR-Betrag, denn das Backend kennt nur EUR.

## Tech-Stack

- Backend: .NET 10 / ASP.NET Core 10 (Controller), EF Core 10 mit SQLite, integriertes OpenAPI-Dokument + Swagger UI (Swashbuckle.AspNetCore.SwaggerUI)
- Frontend: Angular 22 (Standalone Components, Signals, `httpResource`), Angular Material 22, TypeScript 6

## Schnellstart mit Docker

Voraussetzung ist Docker mit Docker Compose. Im Wurzelverzeichnis des Repositorys:

```bash
docker compose up
```

| URL | Inhalt |
| --- | --- |
| http://localhost:4200 | Angular-App |
| http://localhost:5191/swagger | Swagger UI der API |

Services:

- `backend` – gebaut aus `PFM.Backend/PFM.Backend.Startup/Dockerfile` (Build-Kontext `PFM.Backend`), Port 5191 → 8080. Die SQLite-Datenbank liegt im benannten Volume `pfm-data` (gemountet unter `/app/data`) und wird beim ersten Start mit Demodaten befüllt.
- `frontend` – gebaut aus `PFM.Frontend/Dockerfile`: Angular-Produktions-Build, ausgeliefert von nginx, Port 4200 → 80. nginx leitet `/api` an das Backend weiter. Der Browser spricht dadurch nur mit einem Origin, CORS ist nicht nötig.

Komponenten:

```mermaid
flowchart LR
    browser["Browser<br/>(Angular-App)"]
    frankfurter["Frankfurter API<br/>api.frankfurter.dev"]

    subgraph compose["Docker Compose"]
        subgraph fe["Frontend-Container"]
            nginx["nginx<br/>Reverse Proxy<br/>:80 → Host :4200"]
            static["Angular-Produktions-Build<br/>(statische Dateien)"]
        end
        subgraph be["Backend-Container"]
            api["ASP.NET Core API<br/>:8080 → Host :5191"]
        end
        db[("SQLite-Datenbank<br/>Volume pfm-data<br/>/app/data")]
    end

    browser -- "HTTP :4200" --> nginx
    nginx -- "/ (statische Dateien)" --> static
    nginx -- "/api/* (proxy_pass)" --> api
    api -- "EF Core" --> db
    browser -. "Swagger UI :5191/swagger" .-> api
    browser -. "Wechselkurse (HTTPS)" .-> frankfurter
```

Um die Daten zu löschen und mit frischen Demodaten neu zu starten:
```bash
docker compose down -v
```

## Lokal ausführen

### Backend

```bash
dotnet run --project PFM.Backend/PFM.Backend.Startup --launch-profile https
```

- API: https://localhost:7292 (auch http://localhost:5191)
- Swagger UI: https://localhost:7292/swagger (wird vom Launch-Profil automatisch geöffnet), OpenAPI-Dokument unter `/openapi/v1.json`
- Die SQLite-Datei `pfm.db` wird in `PFM.Backend/PFM.Backend.Startup` angelegt. Beim Start wendet das Backend die EF-Core-Migrationen automatisch an und befüllt eine leere Datenbank mit Demodaten (siehe [Konfiguration](#konfiguration)).

### Frontend

```bash
cd PFM.Frontend
npm ci
npm start
```

- App: http://localhost:4200 (`ng serve` mit dem Standard-Dev-Server, ohne TLS)
- Der Development-Build verwendet `src/environments/environment.development.ts`, das auf `https://localhost:7292/api` zeigt. Die CORS-Policy des Backends erlaubt `http://localhost:4200` und `https://localhost:4200`.

## Demodaten

Wenn Seeding aktiviert ist und die Datenbank noch keine Kategorien enthält, legt das Backend Folgendes an:

- Kategorien: `Salary` (Income), `Rent`, `Groceries`, `Shopping`, `Leisure` (Expense)
- Ein `Shopping`-Budget von 250 EUR für jeden der letzten fünf Monate (inklusive des aktuellen Monats)
- Transaktionen für diese fünf Monate: monatliches Gehalt (3.200 EUR) und Miete (950 EUR) sowie Buchungen für Lebensmittel, Shopping und Freizeit mit zufälligen Beträgen. Pro Monat gibt es drei bis fünf Shopping-Buchungen von 20–110 EUR. 

## API

Basispfad: `/api`. JSON verwendet camelCase, Enums sind Strings (`"Income"` / `"Expense"`), Datumsangaben haben das Format `YYYY-MM-DD`, alle Beträge sind in EUR. Die vollständige Dokumentation zum Ausprobieren steht in der Swagger UI.

### Kategorien

| Methode | Route | Zweck |
| --- | --- | --- |
| GET | `/api/categories` | Alle Kategorien auflisten (sortiert nach Typ, dann Name) |
| GET | `/api/categories/{id}` | Eine Kategorie abrufen |
| POST | `/api/categories` | Kategorie anlegen (`name`, `type`) → 201 |
| PUT | `/api/categories/{id}` | Name und Typ aktualisieren → 204 |
| DELETE | `/api/categories/{id}` | Kategorie samt ihren Budgets löschen → 204; 409, solange sie Transaktionen hat |

### Transaktionen

| Methode | Route | Zweck |
| --- | --- | --- |
| GET | `/api/transactions?year=&month=&categoryId=&name=` | Transaktionen auflisten, neueste zuerst. Alle Filter sind optional, `year` allein liefert das ganze Jahr, `month` nur zusammen mit `year`, `name` ist eine Teilstring-Suche |
| GET | `/api/transactions/{id}` | Eine Transaktion abrufen |
| POST | `/api/transactions` | Transaktion anlegen (`name`, `date`, `amount`, `categoryId`) → 201 |
| PUT | `/api/transactions/{id}` | Alle Felder einer Transaktion ersetzen → 204 |
| DELETE | `/api/transactions/{id}` | Transaktion löschen → 204 |

### Budgets

| Methode | Route | Zweck |
| --- | --- | --- |
| GET | `/api/budgets?year=&month=&categoryId=` | Budgets mit ihrem Status auflisten. Filter ist optional, `year` allein liefert das ganze Jahr, `month` nur zusammen mit `year` |
| GET | `/api/budgets/{id}` | Ein Budget mit seinem Status abrufen |
| POST | `/api/budgets` | Budget anlegen (`categoryId`, `year`, `month`, `amount`) → 201 |
| PUT | `/api/budgets/{id}` | Limit ändern (`amount`) → 204; Kategorie und Monat können nicht geändert werden |
| DELETE | `/api/budgets/{id}` | Budget löschen → 204 |

Budget Status enthält `limit`, `spent`, `remaining` (negativ bei Überschreitung), `isExceeded` und `exceededBy`.

### Übersichten

| Methode | Route | Zweck |
| --- | --- | --- |
| GET | `/api/summaries/{year}/{month}` | Monatsübersicht, z. B. `/api/summaries/2025/3` |

Die Response enthält `totalIncome`, `totalExpenses`, `balance`, `categories` (Summen pro Kategorie, höchste zuerst), `budgets` (Budget vs. Ist für jedes Budget des Monats) und `topExpenseCategory` (`null`, wenn nichts ausgegeben wurde).

### Fehler

Fehler werden als RFC 9457 Problem Details (`application/problem+json`) zurückgegeben:

| Status | Wann |
| --- | --- |
| 400 Bad Request | Validierungsfehler, mit den ungültigen Feldern in `errors` (fehlende oder zu lange Felder, Betrag ≤ 0, Monat/Jahr außerhalb des gültigen Bereichs, unbekannte `categoryId` im Request-Body, Budget für eine Einnahmenkategorie, `month` ohne `year`) |
| 404 Not Found | Die Ressource in der URL existiert nicht |
| 409 Conflict | Doppelter Kategoriename, doppeltes Budget für dieselbe Kategorie und denselben Monat, Ändern des Typs einer Kategorie, die Budgets hat |

### Postman

`PFM.Backend/PFM.postman_collection.json` in Postman importieren.

- Die Collection geht davon aus, dass das Backend mit `docker compose up` läuft: Die Collection-Variable `baseUrl` steht auf `http://localhost:5191`. Für ein lokal gestartetes Backend `baseUrl` auf `https://localhost:7292` ändern.
- Ordner: `Categories`, `Budgets`, `Transactions`, `Summaries` und `Scenario – budget overrun & monthly summary`. Jeder Request hat Tests, auch die Fehlerfälle 400, 404 und 409.
- Die gesamte Collection kann mit dem Collection Runner in der vorgegebenen Reihenfolge ausgeführt werden. Ein Pre-Request-Script auf Collection-Ebene setzt `currentYear`, `currentMonth` und `today` anhand des lokalen Datums.
- Die Requests hängen von dieser Reihenfolge und von den Demodaten ab: `Categories / Get all categories` speichert die IDs der geseedeten Kategorien, die spätere Ordner verwenden (z. B. `Groceries` in `Transactions`), und Create-Requests speichern die IDs, die von den nachfolgenden Requests genutzt werden. Jeder Ordner löscht, was er angelegt hat.
- Der Szenario-Ordner legt eigene Kategorien an, setzt ein Budget von 300 EUR, bucht ein Gehalt und zwei Ausgaben von insgesamt 310 EUR, prüft "überschritten um 10 EUR" und die Monatsübersicht und räumt anschließend auf. Er hängt nicht von den vorhandenen Daten ab.
- Nur beim lokalen Backend über https: Falls Postman das Entwicklungszertifikat ablehnt, das Zertifikat als vertrauenswürdig einstufen (`dotnet dev-certs https --trust`) oder die SSL-Zertifikatsprüfung in Postman deaktivieren.

## Geschäftsregeln und Validierung

- **Kategorien**: Der name ist Pflicht, höchstens 100 Zeichen, wird getrimmt und ist eindeutig (ohne Berücksichtigung der Groß-/Kleinschreibung). Typ ist `Income` oder `Expense`. Der Typ kann nur geändert werden, solange die Kategorie keine Budgets hat (sonst 409), denn Budgets gibt es nur für Ausgabe-Kategorien. Transaktionen sperren die Änderung nicht: Sie zählen danach als der neue Typ, auch in vergangenen Monaten. Beim Löschen einer Kategorie werden auch ihre Transaktionen und Budgets gelöscht (Cascade Delete in der Datenbank); das Frontend lässt sich das vorher bestätigen.
- **Transaktionen**: Name Pflicht (max. 200 Zeichen), Datum Pflicht, Betrag > 0, Kategorie muss existieren. Beträge sind immer positiv; ob eine Transaktion Einnahme oder Ausgabe ist, ergibt sich aus dem Typ ihrer Kategorie, es gibt kein separates Typ-Feld.
- **Budgets**: nur für Ausgabenkategorien (HTTP Error 400 für Einnahmenkategorien). Höchstens ein Budget pro Kategorie und Monat (409, zusätzlich durch einen Unique-Index in der Datenbank sichergestellt). Limit > 0. Nur das Limit kann aktualisiert werden; um ein Budget in einen anderen Monat zu verschieben, muss es gelöscht und neu angelegt werden. `spent` ist die Summe der Transaktionen der Kategorie in diesem Monat.
- **Monate**: Jahr 2000–2100, Monat 1–12, für Filter, Budgets und Übersichten. Das Frontend beschränkt seine Monatsauswahl auf denselben Bereich.
- **Monatsübersicht**: Einnahmen und Ausgaben werden pro Kategorie summiert; die Top-Ausgabenkategorie ist die Ausgabenkategorie mit der höchsten Summe; die Budgets des Monats sind mit ihrem Status enthalten.

## Projektstruktur

```
.
├── compose.yaml                      Docker Compose: backend + frontend
├── PFM.Backend/
│   ├── PFM.Backend.slnx              Solution
│   ├── PFM.postman_collection.json   Postman collection
│   ├── PFM.Backend.Startup/          Host: Program.cs, configuration, CORS, migrations at startup, Swagger UI, Dockerfile
│   ├── PFM.Backend.Api/              Controllers and global error handling (business exceptions -> problem details)
│   ├── PFM.Backend.Business/         Managers (business rules), DTOs and request validation, business exceptions
│   ├── PFM.Backend.DataAccess/       Generic and entity-specific data access services on top of EF Core
│   └── PFM.Backend.Data/             EF Core DbContext, entity models and configurations, migrations, demo data seeder
└── PFM.Frontend/                     Angular app
    └── src/app/
        ├── pages/                    Transactions page (the only route)
        ├── components/               Filters, transaction list, totals, dialogs (category, transaction, budget, monthly summary)
        ├── core/                     API services, httpResource wrappers, models, URL-backed state (month, category)
        └── shared/                   Currency pipe and small utilities
```

## Konfiguration

Die Backend-Einstellungen liegen in `PFM.Backend/PFM.Backend.Startup/appsettings.json` und können über Umgebungsvariablen überschrieben werden (`__` als Trennzeichen):

| Einstellung | Standardwert | Umgebungsvariable | Zweck |
| --- | --- | --- | --- |
| `ConnectionStrings:Default` | `Data Source=pfm.db` | `ConnectionStrings__Default` | SQLite-Connection-String; ein relativer Pfad wird relativ zum Arbeitsverzeichnis aufgelöst |
| `Seeding:SeedData` | `true` | `Seeding__SeedData` | Eine leere Datenbank beim Start mit Demodaten befüllen |

Das Seeding läuft nur, wenn die Datenbank keine Kategorien enthält, und verändert deshalb keine vorhandenen Daten. Die Ports für die lokale Entwicklung sind in `PFM.Backend/PFM.Backend.Startup/Properties/launchSettings.json` definiert.

Frontend-API-URL: `PFM.Frontend/src/environments/environment.development.ts` wird von `ng serve` verwendet (`https://localhost:7292/api`), `environment.ts` vom Produktions-Build (`/api`, relativ, für den nginx-Proxy in Docker).


## Hinweise und Einschränkungen

- Single-User, keine Authentifizierung oder Autorisierung.
- Eine Währung: Das Backend speichert und summiert ausschließlich EUR. Beträge in Fremdwährung werden vor dem Speichern im Frontend umgerechnet; die ursprüngliche Währung wird nicht gespeichert.
- Budgets gelten jeweils für einen einzelnen Monat; wiederkehrende Budgets gibt es nicht.
- Noch keine automatisierten Tests; die API wird mit der Postman Collection getestet.
- SQLite, weil es keine Einrichtung braucht. Ein einzelner User erzeugt wenig Daten, deshalb berechnet das Backend die Übersichten im Speicher.
