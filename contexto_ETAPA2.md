# SYSTEM PROMPT & PROJECT CONTEXT FOR "ANTIGRAVITY"

## 1. Project Overview

**System Name:** A la Vuelta (Cultural Social Network & Recommendation Engine).
**Stack:** ASP.NET Core MVC (C#), Entity Framework Core (Code-First), SQL Server.
**Architecture:** N-Tier MVC (Controllers, Services/Business Logic, Repositories), Dependency Injection.

## 2. Current State

- Basic Authentication / Login is implemented.
- Basic CRUD scaffolding exists but lacks strict business rules, complex relational integrity, and advanced UI interactions.

## 3. Immediate Implementation Tasks (Sprint 1 - Admin MVC)

The current focus is building a robust "Admin MVC" module for Cultural Managers to input data. **You must strictly implement the following rules:**

### A. Cascading Dropdowns (Foreign Key Integrity)

No manual text inputs are allowed for related data. You must implement AJAX-driven cascading dropdowns in the Views and the corresponding endpoints in the Controllers.

- **Location Cascade:** `Provincia` -> `Cantón` -> `Parroquia`. (e.g., Selecting "Pichincha" loads "Quito", selecting "Quito" loads "Centro Histórico").
- **Category Cascade:** `Categoría Principal` (e.g., Artes Escénicas) -> `Subcategoría` (e.g., Teatro de Sombras).

### B. Strict Backend Validations (Sensitive Data)

JavaScript validation is insufficient. You must implement strict C# backend validations (using Data Annotations and explicit Controller/Service logic) before calling `SaveChanges()`.

- **Aforo (Capacity):** Must be strictly greater than 0.
- **Fechas (Dates):** `FechaInicio` cannot be in the past (`< DateTime.Now`). `FechaFin` must be `>= FechaInicio`.
- **RUC/Identificación:** Must validate format and length for the Event Organizer.
- **State:** Return `ModelState` errors to the View if any backend validation fails.

## 4. The Core Architecture (Advanced Mechanics to Implement)

The system's core is not a simple CRUD. You must design the Entity Framework models and Service layer logic to support the following advanced cores:

### Core 1: Collaborative Filtering Engine (Matchmaking)

- **Logic:** Suggest events based on the historical overlap between a User, their `Squad` (friend group), and the events they attended together.
- **Requirement:** Create junction tables that record `CheckIns` linked to both the `User`, the `Evento`, and the `Squad` present at the time.

### Core 2: Social Graph Analysis (Connection Weights)

- **Logic:** Friendships are not binary. The system must model a graph where "Edges" (connections between users) gain "Weight" (strength) every time they attend an event together.
- **Requirement:** The DB schema must support a self-referencing `Amistad` table with a `PesoAfinidad` column that recalculates asynchronously.

### Core 3: Probabilistic Modeling (Vibe/Aforo Prediction)

- **Logic:** The system must predict if an event will be overcrowded or match the "vibe" by running probabilistic queries on past similar events.
- **Requirement:** Implement LINQ aggregation queries in the Service layer to calculate historical averages of attendance for specific venues, days, and categories.

### Core 4: Finite State Machine (Event Traceability)

- **Logic:** An Event cannot simply be "Created". It must follow a strict lifecycle flow.
- **Requirement:** Implement a State Machine pattern for the `Evento` entity: `Borrador` (Draft) -> `PendienteRevisión` -> `Publicado` -> `Concluido` -> `Cancelado`. Backend logic must block illegal state transitions (e.g., a Draft cannot jump to Concluded).

## 5. Coding Directives for Antigravity

1.  **Always use ViewModels/DTOs:** Never pass raw EF Core entities directly to the MVC Views.
2.  **AJAX Endpoints:** Generate clean `[HttpGet]` endpoints returning JSON for the cascading dropdowns.
3.  **Entity Framework:** Ensure proper Fluent API configurations for the complex relationships (Graphs, State Machine, Junction tables).
4.  **Error Handling:** Implement `try-catch` blocks in controllers and log potential DB concurrency issues.
