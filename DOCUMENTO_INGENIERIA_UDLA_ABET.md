# Informe de Diseño de Ingeniería (UDLA-ABET)
## Evolución Arquitectónica, Principios SOLID, Patrones de Diseño, API REST y Portal Ciudadano SPA — **Quito Vibes / A la Vuelta**

> **Materia:** Ingeniería Web (7mo Semestre)  
> **Metodología:** Proceso de Diseño de Ingeniería (UDLA-ABET — 7 Fases)  
> **Stack Tecnológico:** ASP.NET Core 9 (MVC + Web API), Entity Framework Core (SQLite / PostgreSQL), React 18 + Vite, xUnit, Docker  
> **Repositorio / Solución:** `QuitoVibes.sln` (`QuitoVibesMvc`, `QuitoVibesMvc.Tests`, `quito-vibes-portal`)

---

## Índice (Alineado al Proceso de Diseño de Ingeniería UDLA-ABET)

1. **Fase 1 — Identificación del Problema:** Descripción del proyecto y Diagnóstico de la problemática global.
2. **Fase 2 — Investigación y Análisis del Problema:** Funcionalidad Core, restricciones identificadas, alcance y limitaciones.
3. **Fase 3 — Desarrollo de Posibles Soluciones:** Planteamiento de 3 alternativas arquitectónicas viables.
4. **Fase 4 — Selección de la Mejor Solución:** Matriz de decisión ponderada y justificación técnica.
5. **Fase 5 — Desarrollo de la Solución:**
   - Diagrama de Clases del Dominio
   - Diagrama de Estados (FSM) y Diagrama de Actividades (Check-In Social)
   - Diagnóstico a Nivel de Código de la Implementación Inicial y Mejoras con SOLID y Patrones de Diseño (con Diagramas)
6. **Fase 6 — Pruebas y Evaluación de la Solución:** Pruebas funcionales y unitarias realizadas (28/28 aprobadas).
7. **Fase 7 — Mejoras y Evolución (API REST JSON + SPA React + Despliegue):** Especificación del objeto JSON expuesto, contrato de API y arquitectura de despliegue.

---

## Fase 1: Identificación del Problema

### 1.1 Descripción del Proyecto
**Quito Vibes / A la Vuelta** es una plataforma web para la gestión, difusión y descubrimiento social de la agenda cultural del **Distrito Metropolitano de Quito (DMQ)**. El proyecto nació en una etapa previa del semestre como un aplicativo monolítico en **ASP.NET Core MVC** orientado a la administración básica de eventos (login con cookies + CRUD).

En su evolución actual, el sistema separa claramente las responsabilidades en dos experiencias conectadas a una misma base de datos y lógica de negocio:
- **Panel Administrativo MVC (`QuitoVibesMvc`)**: reservado a personal municipal (`Admin` y `GestorCultural`) para administrar eventos culturales con integridad territorial (`Provincia -> Cantón -> Parroquia`), clasificación cultural (`Categoría Principal -> Subcategoría`), validación matemática del RUC ecuatoriano (SRI) y trazabilidad por máquina de estados finitos.
- **API REST JSON + Portal Ciudadano SPA (`quito-vibes-portal` en React + Vite)**: permite a los ciudadanos explorar eventos publicados, consultar predicciones probabilísticas de aforo y vibra, registrar asistencia (*Check-In*) junto a sus grupos de amigos (*Squads*), fortalecer vínculos en su grafo social y recibir recomendaciones personalizadas.

### 1.2 Diagnóstico de la Problemática (Global)
En el ámbito cultural urbano del Distrito Metropolitano de Quito persiste un problema doble:

1. **Problemática del negocio (ciudadanía y gestión cultural):**
   - La información cultural se difunde en canales dispersos (redes sociales sin filtros geográficos ni temáticos), generando baja asistencia en eventos independientes y saturación inesperada en eventos masivos.
   - Los gestores culturales carecen de un flujo formal de revisión/aprobación antes de publicar eventos y de herramientas predictivas para anticipar riesgos de sobreaforo por parroquia y horario.
   - Los ciudadanos asisten a eventos en grupo, pero las carteleras tradicionales no aprovechan las afinidades sociales ni el historial compartido para recomendar actividades relevantes.

2. **Problemática técnica del sistema MVC inicial:**
   - El aplicativo MVC inicial mezclaba en una misma interfaz a administradores y ciudadanos sin separación de roles ni experiencia dedicada para el público final.
   - A nivel de código, los controladores accedían directamente al `DbContext`, existía una clase de servicio monolítica (`EventoService`) con múltiples responsabilidades, las reglas de negocio estaban duplicadas entre controlador y servicio, y los motores sociales (Cores 1 y 2) estaban implementados de forma aislada sin un mecanismo real de consumo ni una API REST que permitiera desacoplar nuevos clientes web o móviles.
   - Se identificó una vulnerabilidad crítica en la verificación de contraseñas (un *fallback* de comparación en texto plano en `SecurityService`).

---

## Fase 2: Investigación y Análisis del Problema

### 2.1 Funcionalidad Core del Proyecto
El sistema se articula sobre **4 Cores arquitectónicos** y un módulo administrativo con integridad referencial estricta:

| Componente | Descripción Funcional |
| :--- | :--- |
| **Módulo Admin MVC** | Registro y edición de eventos con listas en cascada AJAX (`Provincia -> Cantón -> Parroquia` y `Categoría -> Subcategoría`), validación backend de `Aforo > 0`, coherencia de fechas (`FechaInicio >= Hoy`, `FechaFin >= FechaInicio`) y validación oficial de RUC ecuatoriano (Módulo 10 y Módulo 11 del SRI). |
| **Core 1 — Collaborative Filtering Engine** | Motor de recomendación que sugiere eventos publicados vigentes aún no visitados por el usuario, combinando historial de sus amigos más afines, subcategorías frecuentadas por sus `Squads` y popularidad. |
| **Core 2 — Social Graph Analysis** | Modelado de relaciones sociales como grafo ponderado (`Amistad.PesoAfinidad` en rango `0..100`). Al registrar un Check-In en un evento, el sistema detecta coincidencias con amigos o miembros del mismo Squad e incrementa automáticamente `PesoAfinidad`. |
| **Core 3 — Probabilistic Modeling** | Estimación de ocupación esperada, riesgo de sobreaforo (*Bajo*, *Moderado*, *Alto*, *Crítico*) y *VibeMatchScore* mediante consultas LINQ agregadas sobre el histórico de asistencia, suavizadas con estimación bayesiana y ajustadas por factores de día de la semana y horario nocturno. |
| **Core 4 — Finite State Machine (FSM)** | Control estricto del ciclo de vida del evento (`Borrador -> PendienteRevision -> Publicado -> Concluido`, con rama `Cancelado`), impidiendo saltos ilegales de estado en el servidor. |

### 2.2 Restricciones Identificadas
- **Técnicas:** Backend obligatorio sobre el ecosistema `.NET 9` (ASP.NET Core MVC + EF Core); consumo de API JSON desde un framework JavaScript moderno (React); persistencia relacional compatible con despliegue en la nube (SQLite local / PostgreSQL en producción).
- **Seguridad:** Separación estricta de esquemas de autenticación (Cookies con roles `Admin`/`GestorCultural` en el panel MVC; JWT Bearer en la API REST), eliminación de comparaciones en texto plano y configuración explícita de CORS.
- **Negocio:** Ningún evento en estado `Borrador`, `PendienteRevision` o `Cancelado` puede exponerse en la cartelera pública ciudadana; un ciudadano solo puede registrar un Check-In por evento; ningún RUC inválido según algoritmo SRI puede registrarse.
- **Recursos y tiempo:** Equipo de máximo 2 integrantes y necesidad de despliegue gratuito con infraestructura replicable (Docker / Render + Vercel/Netlify).

### 2.3 Alcance y Limitaciones
- **Alcance:**
  - Refactorización completa del backend MVC aplicando Principios SOLID (SRP, OCP, DIP) y Patrones de Diseño (Repository + Unit of Work, State, Strategy, Factory).
  - Implementación de API REST JSON versionada (`/api/v1/*`) documentada con Swagger/OpenAPI y protegida con JWT.
  - Desarrollo de Portal Ciudadano SPA en React + Vite que consume la API (cartelera con cascada geográfica, detalle con predicción Core 3, check-in interactivo, recomendaciones Core 1 y visualización gráfica SVG del grafo social Core 2).
  - Batería de pruebas automatizadas (unitarias y funcionales de integración) y artefactos listos para despliegue en producción.
- **Limitaciones:**
  - No incluye pasarela de pagos ni venta real de boletos electrónicos (el campo `Precio` es informativo).
  - La gestión de creación/solicitud de amistades y squads utiliza datos semilla iniciales para la demostración; el recálculo de pesos se dispara con cada Check-In real.
  - El algoritmo MD5 se mantiene por retrocompatibilidad con los requisitos de la Etapa 1, encapsulado como estrategia intercambiable junto a SHA-256 para facilitar la migración futura a Argon2/BCrypt sin modificar los consumidores.

---

## Fase 3: Desarrollo de Posibles Soluciones

Se formularon **tres alternativas viables** alineadas a la problemática y a las restricciones del proyecto:

### Alternativa A: Monolito MVC Ampliado con Vistas Razor para Ciudadanos + API Mínima
- **Descripción:** Mantener toda la interfaz ciudadana dentro de vistas Razor en el mismo proyecto MVC, agregando un único controlador API de solo lectura para una SPA demostrativa mínima.
- **Ventajas:** Menor esfuerzo inicial en frontend; un solo despliegue principal.
- **Desventajas:** Duplica vistas entre MVC y SPA; mezcla flujos de administración y ciudadanía bajo cookies; dificulta la escalabilidad independiente del frontend y debilita el desacoplamiento exigido.

### Alternativa B: Arquitectura Híbrida Desacoplada — Panel Admin MVC + API REST JSON + Portal Ciudadano SPA (React) *(Seleccionada)*
- **Descripción:** Refactorizar el núcleo de negocio con SOLID y patrones (Repository/UoW, State, Strategy, Factory) para que sirva simultáneamente al **Panel Administrativo MVC** (autenticado con Cookies + Roles) y a una **API REST JSON** (autenticada con JWT + Swagger). Construir una **SPA en React + Vite** dedicada exclusivamente a los ciudadanos que consuma la API.
- **Ventajas:** Reutilización del 100% de la lógica de negocio y la base de datos sin duplicación; separación limpia de roles y públicos; experiencia ciudadana rápida e interactiva (SVG del grafo, filtros en cascada, check-in reactivo); despliegue sencillo (1 contenedor Docker en Render + SPA estática en Vercel/Netlify).
- **Desventajas:** Requiere configurar dos esquemas de autenticación (Cookies + JWT) y políticas CORS.

### Alternativa C: Arquitectura de Microservicios Independientes (Eventos, Social, Recomendación) + API Gateway + SPA
- **Descripción:** Dividir cada Core en un microservicio independiente con su propia base de datos, comunicados mediante colas de mensajería y un API Gateway.
- **Ventajas:** Escalabilidad independiente extrema por dominio; tolerancia a fallos aislada.
- **Desventajas:** Complejidad operativa desproporcionada para un equipo de 2 personas; latencia distribuida y necesidad de consistencia eventual para el grafo social; alto costo y dificultad de despliegue en capas gratuitas.

---

## Fase 4: Selección de la Mejor Solución

Para justificar objetivamente la selección se aplicó el método de **Matriz de Decisión Ponderada** evaluando 6 criterios de ingeniería en escala de `1` (deficiente) a `5` (óptimo):

| Criterio de Evaluación | Peso | Alt. A: Monolito MVC | Alt. B: Admin MVC + API + React SPA | Alt. C: Microservicios |
| :--- | :---: | :---: | :---: | :---: |
| **1. Cumplimiento SOLID, Patrones y Desacoplamiento** | 25% | 3 (0.75) | **5 (1.25)** | 5 (1.25) |
| **2. Reutilización del Código MVC Existente** | 20% | 5 (1.00) | **5 (1.00)** | 2 (0.40) |
| **3. Experiencia Ciudadana y Consumo Real de API JSON** | 20% | 2 (0.40) | **5 (1.00)** | 5 (1.00) |
| **4. Seguridad y Separación de Roles (Admin vs. Usuario)** | 15% | 3 (0.45) | **5 (0.75)** | 4 (0.60) |
| **5. Viabilidad de Despliegue y Costo (Equipo de 2)** | 10% | 4 (0.40) | **4 (0.40)** | 1 (0.10) |
| **6. Mantenibilidad y Facilidad de Pruebas** | 10% | 3 (0.30) | **5 (0.50)** | 2 (0.20) |
| **Puntaje Total Ponderado (Máx. 5.00)** | **100%** | **3.30** | **4.90** | **3.55** |

### Justificación Técnica
La **Alternativa B** obtiene el puntaje más alto (**4.90 / 5.00**):
1. Aprovecha el panel administrativo MVC ya construido en las etapas previas sin desechar trabajo ni duplicar lógica, ya que tanto MVC como API invocan los mismos servicios de aplicación y repositorios.
2. Separa claramente a los usuarios administrativos (`Admin`/`GestorCultural` con Cookies) de los ciudadanos (`Usuario` en la SPA React con JWT), reduciendo superficie de ataque.
3. Evita la sobreingeniería de los microservicios (Alternativa C), permitiendo pruebas de integración deterministas (`WebApplicationFactory`) y despliegue gratuito reproducible mediante Docker + Vercel.

---

## Fase 5: Desarrollo de la Solución

### 5.1 Diagrama de Clases del Dominio

```mermaid
classDiagram
    class Provincia {
        +int Id
        +string Nombre
        +string Codigo
    }
    class Canton {
        +int Id
        +string Nombre
        +int ProvinciaId
    }
    class Parroquia {
        +int Id
        +string Nombre
        +int CantonId
    }
    class CategoriaPrincipal {
        +int Id
        +string Nombre
        +string Icono
    }
    class Subcategoria {
        +int Id
        +string Nombre
        +int CategoriaPrincipalId
    }
    class Organizador {
        +int Id
        +string Nombre
        +string Ruc
        +string Email
        +bool EsVerificado
    }
    class EventoCultural {
        +int Id
        +string Titulo
        +string Descripcion
        +int Aforo
        +DateTime FechaInicio
        +DateTime FechaFin
        +decimal Precio
        +string Vibra
        +EstadoEvento Estado
    }
    class User {
        +int Id
        +string Username
        +string Email
        +string PasswordHash
        +string NombreCompleto
        +string Rol
    }
    class Amistad {
        +int Id
        +int UsuarioSolicitanteId
        +int UsuarioReceptorId
        +string Estado
        +double PesoAfinidad
        +DateTime UltimaInteraccion
    }
    class Squad {
        +int Id
        +string Nombre
        +string Descripcion
        +int CreadorId
    }
    class SquadMiembro {
        +int Id
        +int SquadId
        +int UserId
        +string RolEnSquad
    }
    class CheckIn {
        +int Id
        +int UserId
        +int EventoId
        +int SquadId
        +DateTime FechaHoraCheckIn
        +int CalificacionVibe
        +string Comentario
    }

    Provincia "1" --> "*" Canton : contiene
    Canton "1" --> "*" Parroquia : contiene
    Parroquia "1" --> "*" EventoCultural : ubica
    CategoriaPrincipal "1" --> "*" Subcategoria : agrupa
    Subcategoria "1" --> "*" EventoCultural : clasifica
    Organizador "1" --> "*" EventoCultural : organiza
    User "1" --> "*" Amistad : solicita
    User "1" --> "*" Amistad : recibe
    User "1" --> "*" Squad : crea
    Squad "1" --> "*" SquadMiembro : integra
    User "1" --> "*" SquadMiembro : pertenece
    User "1" --> "*" CheckIn : registra
    EventoCultural "1" --> "*" CheckIn : recibe
    Squad "0..1" --> "*" CheckIn : acompana
```

### 5.2 Diagrama de Estados — Core 4: Máquina de Estados Finitos (FSM)

```mermaid
stateDiagram-v2
    [*] --> Borrador : Crear evento
    Borrador --> PendienteRevision : Enviar a revision
    Borrador --> Cancelado : Cancelar borrador
    PendienteRevision --> Publicado : Aprobar evento
    PendienteRevision --> Borrador : Devolver con observaciones
    PendienteRevision --> Cancelado : Rechazar y cancelar
    Publicado --> Concluido : Finalizar evento
    Publicado --> Cancelado : Cancelar por fuerza mayor
    Cancelado --> Borrador : Reabrir como borrador
    Concluido --> [*] : Estado terminal
```

### 5.3 Diagrama de Actividades — Flujo de Check-In y Recálculo del Grafo Social (Cores 1 y 2)

```mermaid
flowchart TD
    A["Ciudadano autenticado con JWT solicita POST /api/v1/checkins"] --> B{"Evento existe y esta Publicado o Concluido?"}
    B -- "No" --> E1["Retornar HTTP 400 ValidationProblemDetails"]
    B -- "Si" --> C{"Ya existe CheckIn del usuario en ese evento?"}
    C -- "Si" --> E2["Retornar HTTP 400 Check-in duplicado"]
    C -- "No" --> D{"SquadId enviado pertenece al usuario?"}
    D -- "No" --> E3["Retornar HTTP 400 Squad invalido"]
    D -- "Si" --> F["Consultar asistentes previos en el mismo evento"]
    F --> G["Guardar nuevo CheckIn en BD via UnitOfWork"]
    G --> H{"Hay coincidencias con amigos o miembros del mismo Squad?"}
    H -- "Si" --> I["SocialGraphService.RecalcularPesoAfinidadAsync (+2.5, max 100)"]
    I --> J["Retornar HTTP 200 CheckInResultDto con lista de coincidencias"]
    H -- "No" --> K["Retornar HTTP 200 CheckInResultDto sin coincidencias"]
    J --> L["Core 1 usa los nuevos pesos en GET /api/v1/me/recomendaciones"]
```

---

### 5.4 Diagnóstico de Problemas en la Implementación Inicial y Mejoras con SOLID y Patrones de Diseño

Al auditar el código previo a la refactorización se identificaron **7 problemas concretos**:

1. **Violación de SRP (Clase Dios):** `EventoService` superaba las 380 líneas mezclando consultas, comandos de escritura, validaciones de negocio, mapeos manuales a ViewModels, creación de organizadores y llenado de `SelectList`.
2. **Violación de DIP (Acoplamiento a EF Core):** `EventosController` y `HomeController` inyectaban directamente `ApplicationDbContext`, acoplando la capa web a consultas SQL/EF Core e impidiendo pruebas unitarias aisladas.
3. **Duplicación de lógica (DRY / SRP):** Las validaciones de `Aforo > 0` y fechas estaban repetidas en `EventosController` y `EventoService`; el mapeo de `EventoCultural` a `EventoItemDto` estaba duplicado en `HomeController` y `EventoService`.
4. **Violación de OCP en la Máquina de Estados (Core 4):** `EventoStateMachineService` usaba un `Dictionary` estático codificado en duro; agregar un nuevo estado obligaba a modificar la clase.
5. **Violación de OCP y fallo oculto en Recomendaciones (Core 1):** `RecommendationService` tenía pesos fijos en una expresión LINQ con error de precedencia (`cond ? 10 : 0 + ...`) oculto por un `catch` silencioso.
6. **Vulnerabilidad y rigidez en Seguridad:** `SecurityService.VerifyPassword` incluía un *fallback* que aceptaba contraseñas en texto plano (`string.Equals(rawPassword, storedHash)`).
7. **Cores 1 y 2 desconectados + ausencia de control por roles:** No existía flujo para registrar `CheckIns` ni invocar `SocialGraphService`; además cualquier usuario ciudadano podía acceder a `/Eventos/Create` y `/Eventos/Delete`.

#### Principios SOLID Aplicados (3 principios)

| Principio | Implementación en el Código Refactorizado |
| :--- | :--- |
| **S — Single Responsibility Principle (SRP)** | Se dividió `EventoService` en 6 colaboradores especializados: `EventoValidator` (reglas de aforo y fechas), `EventoMapper` (conversión entidad/DTO/ViewModel), `EventoFormFactory` (armado de formularios con cascadas), `EventoQueryService` (lectura MVC + API), `EventoCommandService` (escritura y FSM) y `CatalogoService`. |
| **O — Open/Closed Principle (OCP)** | El comportamiento del recomendador (Core 1), la predicción de demanda (Core 3), la máquina de estados (Core 4) y el hashing de contraseñas se extienden registrando nuevas clases en el contenedor DI sin modificar las clases coordinadoras. |
| **D — Dependency Inversion Principle (DIP)** | Los controladores y servicios dependen exclusivamente de abstracciones (`IUnitOfWork`, `IEventoRepository`, `ICatalogoRepository`, `ISocialRepository`, `IEventoQueryService`, `IEventoCommandService`) y nunca de `ApplicationDbContext`. |

#### Patrones de Diseño Aplicados (4 patrones)

| Patrón | Tipo | Clases Implementadas y Beneficio |
| :--- | :--- | :--- |
| **1. Repository + Unit of Work** | Arquitectónico / Datos | `IEventoRepository`, `ICatalogoRepository`, `ISocialRepository`, `IUserRepository`, `IEstadisticasRepository` y `IUnitOfWork` (`Repositories/`). Desacopla EF Core, centraliza las consultas complejas y garantiza atomicidad al guardar. |
| **2. State** | Comportamiento | `IEstadoEvento` y sus estados concretos `EstadoBorrador`, `EstadoPendienteRevision`, `EstadoPublicado`, `EstadoConcluido`, `EstadoCancelado` (`Services/States/EstadosEvento.cs`). Cada estado encapsula sus propias transiciones legales. |
| **3. Strategy** | Comportamiento | Aplicado en tres ejes: (a) **Core 1** `IRecommendationStrategy` (`AfinidadSocialStrategy`, `PreferenciaCategoriaStrategy`, `PopularidadStrategy`); (b) **Core 3** `IFactorDemanda` (`FactorDiaSemana`, `FactorHorario`); (c) **Seguridad** `IPasswordHashStrategy` (`Md5PasswordHashStrategy`, `Sha256PasswordHashStrategy`), eliminando el fallback inseguro. |
| **4. Factory** | Creacional | `IEventoFormFactory` / `EventoFormFactory`. Construye `EventoCreateViewModel` y `EventoEditViewModel` poblando automáticamente las listas en cascada (`Provincia -> Cantón -> Parroquia` y `Categoría -> Subcategoría`), conservando la selección tras errores de validación. |

#### Diagrama Comparativo: Implementación Inicial vs. Arquitectura Refactorizada (SOLID + Patrones)

```mermaid
flowchart LR
    subgraph ANTES["Implementacion Inicial (Acoplada)"]
        C0["EventosController + HomeController"] --> DB0["ApplicationDbContext (EF Core)"]
        C0 --> GOD["EventoService (Clase Dios: CRUD + Validacion + Mapeo + Listas)"]
        GOD --> DB0
        C0 -. "Validaciones duplicadas" .-> C0
    end

    subgraph DESPUES["Arquitectura Refactorizada (SOLID + Patrones)"]
        direction TB
        MVC["Panel Admin MVC (Cookies + Roles)"]
        API["API REST /api/v1 (JWT + Swagger)"]
        SPA["Portal Ciudadano React SPA"] --> API

        MVC --> QS["EventoQueryService (SRP)"]
        MVC --> CS["EventoCommandService (SRP)"]
        MVC --> FF["EventoFormFactory (Factory)"]
        API --> QS
        API --> CHK["CheckInService"]
        API --> REC["RecommendationService"]
        API --> SG["SocialGraphService"]

        CS --> VAL["EventoValidator (SRP)"]
        CS --> FSM["EventoStateMachineService (State)"]
        QS --> PRED["PredictionService (Strategy)"]
        REC --> RSTRAT["IRecommendationStrategy (Strategy)"]
        CHK --> SG

        QS --> UOW["IUnitOfWork + Repositories (DIP / Repository)"]
        CS --> UOW
        FF --> UOW
        CHK --> UOW
        REC --> UOW
        SG --> UOW
        PRED --> UOW
        UOW --> DB1["ApplicationDbContext (SQLite / PostgreSQL)"]
    end
```

---

## Fase 6: Pruebas y Evaluación de la Solución

Se construyó el proyecto de pruebas automatizadas **`QuitoVibesMvc.Tests`** con **xUnit** y **`WebApplicationFactory<Program>`**, ejecutando pruebas contra la aplicación real con una base de datos SQLite temporal aislada por ejecución.

### 6.1 Resumen de Ejecución (`dotnet test QuitoVibes.sln`)
- **Total de pruebas ejecutadas:** **28**
- **Aprobadas:** **28 (100%)**
- **Fallidas:** **0**
- **Tiempo total:** ~2.5 segundos
  - 25 pruebas unitarias (`DomainUnitTests.cs`): algoritmo SRI de RUC (8 casos), transiciones legales e ilegales de FSM State (13 casos), `EventoValidator` (2 casos), `SecurityService` Strategy sin texto plano (1 caso), `FactorDiaSemana` y `FactorHorario` Strategy (1 caso).
  - 3 pruebas funcionales de extremo a extremo (`FunctionalApiAndMvcTests.cs`).

### 6.2 Detalle de las Pruebas Funcionales Realizadas

#### Prueba Funcional 1 (`PF-01`): Cartelera Pública API, Ocultamiento de Borradores, Predicción Core 3 y Catálogos
- **Objetivo:** Verificar que la API pública exponga únicamente eventos `Publicado` con el objeto de predicción probabilística y catálogos en formato JSON.
- **Precondiciones:** Base de datos inicializada con eventos en estados `Publicado`, `PendienteRevision` y `Borrador`.
- **Pasos y Entradas:**
  1. `GET /api/v1/eventos`
  2. `GET /api/v1/eventos/4` *(ID correspondiente a un evento en estado `Borrador`)*
  3. `GET /api/v1/eventos/1` *(evento publicado)*
  4. `GET /api/v1/catalogos/provincias`
- **Resultado Esperado:** HTTP 200 con solo eventos publicados; HTTP 404 para el evento en borrador; detalle con objeto `prediccion` poblado (`asistentesEstimados > 0` y `factoresAnalizados`); lista de provincias incluyendo `"Pichincha"`.
- **Resultado Obtenido:** **APROBADA.** Todos los ítems retornaron `"estado": "Publicado"`, el borrador devolvió `HTTP 404 NotFound`, el detalle incluyó `prediccion` con cálculo bayesiano suavizado y factores de día/horario, y el catálogo devolvió las provincias en JSON.

#### Prueba Funcional 2 (`PF-02`): Ciclo Social Completo — JWT, Check-In, Recálculo del Grafo Social (Core 2) y Recomendaciones (Core 1)
- **Objetivo:** Comprobar que los Cores 1 y 2 operan de forma integrada y persistente mediante la API autenticada con JWT.
- **Precondiciones:** `usuario` (Juan) y `amigo` (Carlos) pertenecen al mismo Squad con `PesoAfinidad = 12.5`. Juan ya asistió al evento 2 (*Gala Lírica*); `ana` (amiga de Juan) asistió a *Noche de Museos*.
- **Pasos y Entradas:**
  1. `GET /api/v1/me/grafo` sin cabecera `Authorization`.
  2. `POST /api/v1/auth/login` para `usuario` y `amigo`.
  3. `GET /api/v1/me/grafo` de `usuario` (verificar peso inicial con `amigo` = `12.5`).
  4. `POST /api/v1/checkins` como `amigo` con `{ "eventoId": 2, "squadId": 1, "calificacionVibe": 5 }`.
  5. Repetir `POST /api/v1/checkins` con el mismo `eventoId: 2` (prueba de duplicado).
  6. `GET /api/v1/me/grafo` de `usuario` tras el check-in.
  7. `GET /api/v1/me/recomendaciones` de `usuario`.
- **Resultado Esperado:** Paso 1 retorna `HTTP 401`; Paso 4 retorna `HTTP 200` con coincidencia detectada y `pesoAfinidad = 15.0`; Paso 5 retorna `HTTP 400`; Paso 6 refleja `pesoAfinidad = 15.0`; Paso 7 retorna eventos recomendados con `puntaje > 0` y lista explícita de `motivos`.
- **Resultado Obtenido:** **APROBADA.** `PesoAfinidad` subió de `12.5` a `15.0` en base de datos, el duplicado fue rechazado con `HTTP 400`, y *Noche de Museos* encabezó las recomendaciones de `usuario` explicando la asistencia de `ana`.

#### Prueba Funcional 3 (`PF-03`): Protección de Rutas, Control por Roles y Bloqueo de Transiciones Ilegales FSM en Panel Admin MVC
- **Objetivo:** Verificar que el panel administrativo rechaza usuarios anónimos y ciudadanos, valida reglas de negocio en backend y bloquea saltos ilegales de estado.
- **Pasos y Entradas:**
  1. `GET /Eventos` sin sesión activa.
  2. `POST /Account/Login` con cuenta ciudadana (`usuario` / `quito123`).
  3. `POST /Eventos/Create` autenticado como `gestor` con fecha pasada y subcategoría perteneciente a otra categoría principal.
  4. `POST /Eventos/CambiarEstado` intentando pasar un evento de `PendienteRevision` directamente a `Concluido`.
  5. `GET /swagger/v1/swagger.json`.
- **Resultado Esperado:** Paso 1 redirige (`HTTP 302`) a `/Account/Login`; Paso 2 rechaza acceso al panel administrativo indicando usar el portal ciudadano; Paso 3 devuelve errores de validación manteniendo los selects en cascada; Paso 4 rechaza la transición con mensaje de la FSM; Paso 5 devuelve `HTTP 200`.
- **Resultado Obtenido:** **APROBADA** (verificada tanto en `FunctionalApiAndMvcTests.cs` como en prueba de flujo HTTP completo).

---

## Fase 7: Mejoras y Propuesta de API REST (Objeto JSON + SPA + Despliegue)

### 7.1 Propuesta de Funcionalidad API REST
Se diseñó e implementó la API REST **`/api/v1`** exponiendo directamente los datos de la base relacional del proyecto en formato **JSON (`camelCase`)** con documentación OpenAPI/Swagger en `/swagger` y respuestas de error estandarizadas bajo **RFC 7807 (`ProblemDetails`)**:

| Grupo | Endpoint | Autenticación | Propósito |
| :--- | :--- | :---: | :--- |
| Auth | `POST /api/v1/auth/login` | Pública | Emite token JWT HS256 con claims de usuario y rol. |
| Cartelera | `GET /api/v1/eventos` | Pública | Listado paginado de eventos publicados y vigentes con filtros. |
| Cartelera | `GET /api/v1/eventos/{id}` | Pública | Detalle completo de evento + predicción probabilística (Core 3). |
| Catálogos | `GET /api/v1/catalogos/...` | Pública | Cascadas de `provincias`, `cantones`, `parroquias`, `categorias`, `subcategorias`. |
| Social | `POST /api/v1/checkins` | JWT | Registra check-in y actualiza aristas del grafo social (Core 2). |
| Social | `GET /api/v1/checkins/mios` | JWT | Historial de asistencias del ciudadano. |
| Social | `GET /api/v1/me/recomendaciones` | JWT | Recomendaciones puntuadas con explicación de motivos (Core 1). |
| Social | `GET /api/v1/me/grafo` | JWT | Grafo social ponderado (amigos + `pesoAfinidad`) y squads (Core 2). |

### 7.2 Ejemplo Real del Objeto JSON Expuesto (`GET /api/v1/eventos/1`)

```json
{
  "id": 1,
  "titulo": "Gran Serenata a Quito en la Plaza de San Francisco",
  "descripcionCorta": "Apertura de la semana mayor con la orquesta de instrumentos andinos, mariachis y bandas...",
  "descripcion": "Apertura de la semana mayor con la orquesta de instrumentos andinos, mariachis y bandas de pueblo en la explanada de piedra de San Francisco.",
  "direccion": "Plaza de San Francisco, Cuenca y Sucre",
  "imagenUrl": "https://images.unsplash.com/photo-1514525253161-7a46d19cd819?w=800",
  "fechaInicio": "2026-12-12T19:00:00",
  "fechaFin": "2026-12-12T23:00:00",
  "precio": 0,
  "esGratuito": true,
  "aforo": 3500,
  "totalCheckIns": 2,
  "vibra": "Tradicional",
  "estado": "Publicado",
  "categoriaPrincipal": "Tradiciones y Fiestas de Quito",
  "subcategoria": "Serenata Quiteña y Pregón",
  "provincia": "Pichincha",
  "canton": "Distrito Metropolitano de Quito",
  "parroquia": "Centro Histórico",
  "organizador": "Secretaría de Cultura - Municipio de Quito",
  "organizadorEmail": "cultura@quito.gob.ec",
  "asistentesRecientes": [
    "Juan Pérez (Ciudadano)",
    "Carlos Morales (Amigo Squad)"
  ],
  "prediccion": {
    "porcentajeOcupacionEstimado": 2.4,
    "asistentesEstimados": 84,
    "nivelRiesgo": "Bajo (Capacidad Holgada)",
    "colorRiesgo": "success",
    "vibeMatchScore": 100,
    "factoresAnalizados": [
      "Asistencia esperada por la parroquia: 29 personas (3 evento(s) históricos).",
      "Asistencia esperada por la categoría: 42 personas (1 evento(s) históricos).",
      "Sábado capitalino: incremento del +45% en afluencia.",
      "Horario nocturno (18h00+): alta concentración de público.",
      "Afinidad histórica con la vibra 'Tradicional': 100% de satisfacción esperada."
    ]
  }
}
```

### 7.3 Consumo desde el Aplicativo JavaScript (`quito-vibes-portal` — React 18 + Vite)
El portal ciudadano consume la API REST mediante el cliente centralizado `src/services/api.js` (con inyección automática del token JWT en la cabecera `Authorization: Bearer`) y ofrece:
- **Cartelera interactiva** con filtros combinados y cascada geográfica `Provincia -> Cantón -> Parroquia`.
- **Modal de Detalle** con tarjeta visual del **Core 3** (barra de ocupación, riesgo y factores) y formulario de **Check-In** que notifica en vivo las aristas reforzadas del **Core 2**.
- **Pestaña "Para ti (Core 1)"** con puntaje de recomendación y motivos transparentes.
- **Pestaña "Mi Grafo Social (Core 2)"** con visualización SVG interactiva de nodos y aristas ponderadas, lista de squads con recomendaciones grupales e historial de check-ins.

### 7.4 Arquitectura de Despliegue
- **Backend (Panel Admin MVC + API REST + Swagger):** empaquetado en `Dockerfile` multi-etapa (.NET 9 SDK -> ASP.NET 9 Runtime) y manifiesto `render.yaml` listo para **Render** (puerto dinámico `PORT`, health check en `/health`, CORS configurable por `CORS_ORIGINS` y proveedor de base de datos dual: PostgreSQL vía `DATABASE_URL` o SQLite local).
- **Frontend (Portal Ciudadano React SPA):** listo para **Vercel** (`vercel.json`) o **Netlify** (`netlify.toml`), apuntando al backend desplegado mediante la variable `VITE_API_URL`.
