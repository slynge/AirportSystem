# Feedback på Lufthavns Informationssystem (Mini-projekt)

Godt arbejde med at få skabt grundlaget for jeres lufthavnssystem! Det er en god start, og I har fået styr på nogle af de helt basale modeller. Her er en gennemgang af, hvad der fungerer godt, og hvor der er plads til forbedringer i forhold til opgavebeskrivelsen.

---

## 🌟 Hvad der fungerer godt
- **Modeller:** Jeres `Departure` model ser rigtig fornuftig ud. Den indeholder de påkrævede felter (`FlightNumber`, `Destination`, `DepartureTime`, `Gate`, `Status`).
- **Brug af Enum:** Det er rigtig godt, at I har valgt at bruge en `Status` enum. Det gør koden mere læsbar og forhindrer fejl, når man skal angive flyets status (f.eks. ved at undgå stavefejl i strenge).

---

## 🛠️ Forslag til forbedring

### 1. Web API Kontroller (`AirportController`)
Lige nu er jeres `AirportController` næsten tom. I har en `Index` metode, som returnerer `null`.
- **Manglende Endpoints:** Opgaven kræver et `POST`, et `UPDATE` (PUT) og et `DELETE` endpoint.
- **Rute:** I har `[Route("api/[controller]")]`, hvilket betyder jeres endpoint vil være `api/Airport`. Overvej om det skal hedde `api/flights` for at være mere retvisende.

### 2. RabbitMQ Integration
Her mangler der desværre en del endnu.
- **Pakke:** I jeres `.csproj` fil mangler I at installere `RabbitMQ.Client` pakken via NuGet.
- **Implementering:** Der er ikke implementeret nogen logik til at sende beskeder endnu. Husk at API'et skal agere som en *Producer*, hver gang en flyafgang oprettes eller opdateres.
- **Dependency Injection:** Overvej at lave en `IRabbitMQService`, som I kan injicere i jeres controller.

### 3. Flight Info Screen (Konsol Applikation)
- **Manglende Projekt:** Jeg kan ikke se konsol-applikationen i jeres solution endnu. Husk at denne skal agere som en *Consumer*, der lytter på RabbitMQ køen og viser opdateringerne til lufthavnens gæster.

### 4. Konfiguration i `Program.cs`
- **Controller Mapping:** Husk at tilføje `app.MapControllers();` i jeres `Program.cs`, ellers vil jeres endpoints i `AirportController` ikke være tilgængelige, selvom I skriver dem færdige.

---

## 📋 Næste skridt
1. **Færdiggør API Endpoints:** Implementer logikken i `AirportController` til at håndtere flyafgange (gerne gemt i en simpel `List<Departure>` i første omgang).
2. **Opsæt RabbitMQ:** Installer pakken og implementer en simpel service, der sender en JSON-serialiseret `Departure` besked, når der sker ændringer.
3. **Opret Konsol-appen:** Start et nyt projekt i jeres solution af typen "Console Application", der forbinder til RabbitMQ og udskriver modtagne beskeder.

God arbejdslyst! Jeg glæder mig til at se den færdige integration. ✈️
