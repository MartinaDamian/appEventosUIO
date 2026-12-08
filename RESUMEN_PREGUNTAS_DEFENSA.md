# Resumen Técnico para Defensa — Quito Vibes / A la Vuelta

Compilación de las últimas preguntas y respuestas sobre arquitectura, principios SOLID, patrones de diseño, sistema de QR (comparado con eventos masivos como Quitofest / Fiestas de Quito), APIs REST y estructura de carpetas del proyecto.

---

## 1. Arquitectura del Sistema, Principios SOLID y Patrones de Diseño

### ¿Cómo funciona arquitectónicamente el sistema?

El sistema utiliza una **arquitectura en capas desacoplada (N-Capas + API-First híbrida)** en ASP.NET Core 9 + React 18:

```text
[ Navegador Admin / Gestor ]                 [ Navegador Ciudadano (PC o Celular) ]
            │                                                  │
   Cookies (Sesión MVC)                               React 18 + Vite (SPA)
            │                                       Bearer JWT (localStorage)
            ▼                                                  │
┌──────────────────────────────────────────────────────────────▼─────────────────┐
│  CAPA DE PRESENTACIÓN / CONTROLADORES (QuitoVibesMvc/Controllers)              │
│   • MVC Razor: EventosController, HomeController, AccountController            │
│   • API REST JSON (/api/v1/*): EventosApi, AuthApi, CheckInsApi, MeApi         │
├────────────────────────────────────────────────────────────────────────────────┤
│  CAPA DE SERVICIOS / LÓGICA DE NEGOCIO (QuitoVibesMvc/Services)                │
│   • Consultas/Comandos, Validador, Mapper, Factory, FSM (State),               │
│     Recomendaciones, Predicción, Grafo Social, Check-In/QR, Seguridad, JWT     │
├────────────────────────────────────────────────────────────────────────────────┤
│  CAPA DE ACCESO A DATOS (Repositories + Unit of Work + EF Core)                │
│   • IUnitOfWork -> Eventos, Catálogos, Social, Usuarios, Estadísticas          │
│   • ApplicationDbContext -> SQLite (local) / PostgreSQL (nube)                 │
└────────────────────────────────────────────────────────────────────────────────┘
```

- **Dos puertas de entrada sobre el mismo cerebro:** el panel administrativo usa **MVC con vistas Razor y autenticación por Cookies** (roles `Admin` y `GestorCultural`), mientras el portal ciudadano en **React** (totalmente responsive para PC y celular) consume la **API REST `/api/v1/*` con tokens JWT**. Ambos comparten exactamente la misma capa de servicios y la misma base de datos (por eso un QR generado en React se valida al instante en el panel Admin).
- **Controladores delgados:** no contienen consultas SQL ni reglas de negocio; solo reciben la petición HTTP, delegan al servicio correspondiente y devuelven la vista o el JSON.

---

### Los 5 Principios SOLID en el proyecto

| Principio | Qué significa en sencillo | Dónde está aplicado en el código |
| :--- | :--- | :--- |
| **S — Single Responsibility (SRP)** | Cada clase tiene **una sola razón para cambiar**. | En lugar de un controlador gigante, se separó en servicios especializados: `EventoQueryService` (solo lecturas), `EventoCommandService` (escrituras), `EventoValidator` (reglas de fechas y aforo), `EventoMapper` (conversión Entidad ↔ DTO), `RucValidationService` (algoritmo SRI) y `CheckInService` (registro previo + QR). |
| **O — Open/Closed (OCP)** | Abierto para **extender**, cerrado para **modificar** código existente. | Para agregar un nuevo criterio de recomendación, un nuevo factor de demanda (ej. clima) o un nuevo algoritmo de hash (ej. Argon2), solo se crea una nueva clase que implemente `IRecommendationStrategy`, `IFactorDemanda` o `IPasswordHashStrategy` y se registra en `Program.cs`, sin modificar la lógica existente. |
| **L — Liskov Substitution (LSP)** | Cualquier implementación concreta puede reemplazar a su interfaz sin romper el programa. | Todos los estados en `EstadosEvento.cs` implementan `IEstadoEvento`; todas las estrategias en `RecommendationStrategies.cs` implementan `IRecommendationStrategy`; todos los factores en `FactoresDemanda.cs` implementan `IFactorDemanda`. Los servicios los ejecutan polimórficamente sin preguntar de qué clase concreta se trata. |
| **I — Interface Segregation (ISP)** | Mejor varias interfaces pequeñas y específicas que una interfaz gigante. | En `ApplicationServiceContracts.cs` y `Repositories/Contracts.cs`, la lectura (`IEventoQueryService`) y la escritura (`IEventoCommandService`) están separadas: la API pública solo inyecta `IEventoQueryService` y ni siquiera tiene acceso a métodos de creación o eliminación. |
| **D — Dependency Inversion (DIP)** | Las capas altas dependen de **abstracciones (interfaces)**, no de clases concretas ni de EF Core directo. | Controladores y servicios dependen de `IUnitOfWork`, `ICheckInService`, `IPredictionService`, etc., inyectadas por el contenedor DI en `Program.cs`. Esto permite ejecutar pruebas unitarias y funcionales (`DomainUnitTests.cs` y `FunctionalApiAndMvcTests.cs`) cambiando la base de datos o aislando lógica sin tocar código productivo. |

---

### Patrones de Diseño implementados

1. **Repository + Unit of Work** (`Repositories/Contracts.cs`, `EventoRepository.cs`, `SocialRepository.cs`, `CatalogoRepository.cs`, `UserAndStatsRepositories.cs`):
   - Abstrae las consultas de Entity Framework Core detrás de repositorios por agregado y centraliza `SaveChangesAsync()` en `IUnitOfWork` para garantizar consistencia transaccional.
2. **State (Máquina de Estados Finitos — FSM)** (`Services/States/EstadosEvento.cs`, `EventoStateMachineService.cs`):
   - Cada estado del evento (`Borrador`, `PendienteRevision`, `Publicado`, `Concluido`, `Cancelado`) es una clase que conoce sus transiciones permitidas y bloquea saltos ilegales (por ejemplo, pasar de `Borrador` directo a `Publicado` o reactivar un evento `Concluido`).
3. **Strategy** (aplicado en 3 módulos reales):
   - **Recomendaciones** (`RecommendationStrategies.cs`): combina estrategias independientes (afinidad de amigos, historial de squads y popularidad).
   - **Predicción de demanda** (`FactoresDemanda.cs`): combina multiplicadores desacoplados (`FactorDiaSemana`, `FactorHorario`).
   - **Seguridad / Hashing** (`SecurityService.cs`): soporta `Md5PasswordHashStrategy` y `Sha256PasswordHashStrategy` sin permitir contraseñas en texto plano.
4. **Factory** (`Services/EventoFormFactory.cs`):
   - Construye y puebla los `ViewModels` de creación y edición con sus listas en cascada (`Provincia → Cantón → Parroquia` y `Categoría → Subcategoría`) sin duplicar código en los controladores.
5. **Dependency Injection (DI)** (`Program.cs`):
   - El contenedor de ASP.NET Core instancia e inyecta automáticamente las dependencias por constructor (`AddScoped` / `AddSingleton`).
6. **DTO + Mapper** (`Models/Api/ApiDtos.cs`, `Services/EventoMapper.cs`):
   - Evita exponer entidades crudas de la base de datos en la API (protege campos sensibles como `PasswordHash` y evita referencias circulares en JSON).

---

## 2. Sistema de Registro Previo + QR vs. Fallos Reales en Eventos Masivos (Quitofest / Fiestas de Quito)

En eventos gratuitos masivos de Fiestas de Quito (como Quitofest o conciertos en la Casa de la Cultura), los sistemas de boletos QR suelen fallar por **cuatro debilidades arquitectónicas** que Quito Vibes resuelve así:

| Problema real en eventos masivos (Quitofest / Casa de la Cultura) | Cómo lo resuelve Quito Vibes |
| :--- | :--- |
| **1. El QR no carga en la fila** porque la plataforma solicita la imagen del QR a un servidor externo o CDN justo cuando miles de personas saturan las antenas celulares del recinto. | En `QrTicketCard.jsx`, el QR se genera **100% localmente en el navegador** mediante la librería `qrcode` (PNG en memoria + respaldo automático en SVG) y permite **descargarlo en PNG** antes de salir al evento. Cero dependencia de APIs externas para dibujar el QR. |
| **2. El escáner no logra leer la pantalla** por reflejos, bajo contraste, pantallas trizadas o QR muy densos con URLs largas. | Codifica un token corto y limpio (`QV-0001-0003-XXXXXXXX`) con **corrección de errores Nivel `H`** (recupera hasta **30%** de daño o reflejo), cuenta con **modo ampliar en pantalla completa** (alto contraste blanco puro) y un **código alfanumérico de respaldo** para validación manual si falla el lector óptico. |
| **3. La validación en puerta falla o permite reingresos duplicados** (capturas de pantalla compartidas entre varias personas o respuestas ambiguas). | `CheckInService.cs` usa un **índice único** en `CodigoQr` (`ApplicationDbContext.cs`), normaliza espacios y mayúsculas, y ejecuta una transición atómica `Confirmado → Validado` registrando fecha/hora exacta. Un segundo escaneo responde **`YaValidado` (Reingreso bloqueado)**; si el evento fue cancelado responde **`Cancelado`**; si el código no existe responde **`Invalido`**. |
| **4. Desconexión entre el portal del público y la puerta**, o permitir registros cuando el evento ya empezó o superó el aforo. | El registro previo verifica en servidor que el evento esté `Publicado`, que aún no haya comenzado (`FechaInicio > DateTime.Now`) y que existan cupos libres (`presentes < Aforo`). Los eventos ya finalizados (como el archivo histórico de Fiestas de Quito en estado `Concluido`) cierran automáticamente el registro. Además, el validador de puerta funciona sobre la misma BD tanto desde la API REST (`/api/v1/checkins/validar-qr`) como desde el Panel Admin MVC (`/Eventos/ValidarQr`). |

---

## 3. ¿Para qué sirven las APIs? y Estructura de Carpetas del Proyecto

### ¿Para qué sirven las APIs?

Una **API REST** (*Application Programming Interface*) es el puente estandarizado que permite a cualquier cliente (la web en React, una futura app nativa Android/iOS, un escáner QR en puerta o Swagger) comunicarse con el backend y la base de datos enviando y recibiendo **JSON** por HTTP (`GET`, `POST`, etc.), **sin acceder directamente a la base de datos ni duplicar lógica de negocio**.

**Ventajas clave en el proyecto:**
- **Desacoplamiento:** ASP.NET Core 9 centraliza seguridad, validaciones, base de datos, QR, predicción y grafo social; React solo consume JSON y renderiza la interfaz (responsive en PC y celular).
- **Reutilización:** cualquier aplicación futura (app móvil, tótems municipales, escáneres dedicados) puede consumir exactamente los mismos endpoints `/api/v1/*`.
- **Seguridad controlada:** con **JWT Bearer** y **DTOs**, nunca se exponen contraseñas, borradores internos ni se permite saltar reglas de aforo o validación de QR.
- **Documentación interactiva:** Swagger (`/swagger`) expone y permite probar cada endpoint en vivo.

#### Endpoints principales de la API REST (`Controllers/Api/ApiControllers.cs`)

| Grupo | Endpoint | Función | Seguridad |
| :--- | :--- | :--- | :--- |
| **Autenticación** | `POST /api/v1/auth/login` | Valida credenciales y entrega el **token JWT** y los datos del usuario. | Público |
| **Cartelera** | `GET /api/v1/eventos` | Lista eventos `Publicado` vigentes (o `?estado=Concluido` para Fiestas de Quito) con búsqueda, filtros y paginación. | Público |
| **Detalle** | `GET /api/v1/eventos/{id}` | Devuelve el detalle de un evento + la **predicción de aforo y vibra**. | Público |
| **Catálogos** | `GET /api/v1/catalogos/...` | Provee las listas en cascada (`provincias`, `cantones`, `parroquias`, `categorias`, `subcategorias`). | Público |
| **Registro y QR** | `POST /api/v1/checkins` | Registra al ciudadano antes del inicio, valida aforo, emite el código **`QV-...`** y actualiza afinidades sociales. | JWT |
| **Mis Pases** | `GET /api/v1/checkins/mios` | Devuelve todos los registros y pases QR del ciudadano (activos y validados). | JWT |
| **Puerta QR** | `POST /api/v1/checkins/validar-qr` | Valida un pase QR en puerta (`Validado`), bloquea duplicados (`YaValidado`) y rechaza códigos inválidos o cancelados. | JWT |
| **Social / Personal** | `GET /api/v1/me`, `/recomendaciones`, `/grafo`, `/squads/{id}/recomendaciones` | Perfil ciudadano, recomendaciones con puntaje y motivos, red de afinidades y squads. | JWT |

*(Además, `EventosController.cs` expone endpoints JSON internos para el panel Admin MVC: `GetCantones`, `GetParroquias`, `GetSubcategorias`, `ValidarRuc`, `PredecirAforo` y `ValidarQr` para operar sin recargar la página).*

---

### Estructura del proyecto: función de cada carpeta

#### A. `QuitoVibesMvc/` — Backend ASP.NET Core 9 (Panel Admin MVC + API REST)
- **`Controllers/`**: reciben las peticiones HTTP y delegan al servicio correspondiente.
  - `HomeController.cs`, `EventosController.cs`, `AccountController.cs`: controladores MVC del panel administrativo (autenticación por Cookies y roles `Admin` / `GestorCultural`).
  - **`Controllers/Api/`** (`ApiControllers.cs`): controladores REST `/api/v1/*` consumidos por React y Swagger.
- **`Models/`**: modelos de datos separados por propósito.
  - **`Models/Entities/`**: entidades que mapean a tablas de la BD (`EventoCultural`, `CheckIn`, `User`, `Organizador`, `Provincia`, `Canton`, `Parroquia`, `CategoriaPrincipal`, `Subcategoria`, `Amistad`, `Squad`, `SquadMiembro`).
  - **`Models/Enums/`**: enumeraciones del dominio (`EstadoEvento`).
  - **`Models/ViewModels/`**: modelos de vista para formularios, tablas y detalles del panel Admin Razor.
  - **`Models/Api/`** (`ApiDtos.cs`): DTOs de entrada/salida JSON de la API REST.
  - **`Models/Common/`**: clases auxiliares como `OperationResult<T>` para devolver éxitos y errores controlados.
- **`Data/`**: configuración de Entity Framework Core.
  - `ApplicationDbContext.cs`: tablas, relaciones, llaves foráneas e índices únicos (incluyendo `CodigoQr`).
  - `DbInitializer.cs`: sembrado inicial de usuarios, ubicación jerárquica, categorías, organizadores, eventos vigentes, eventos concluidos de Fiestas de Quito, squads y pases QR.
- **`Repositories/`**: capa de acceso a datos (Patrón Repository + Unit of Work): `Contracts.cs`, `EventoRepository.cs`, `SocialRepository.cs`, `CatalogoRepository.cs` y `UserAndStatsRepositories.cs`.
- **`Services/`**: núcleo de lógica de negocio (`EventoQueryService`, `EventoCommandService`, `EventoValidator`, `EventoMapper`, `EventoFormFactory`, `CheckInService`, `RecommendationService`, `PredictionService`, `SocialGraphService`, `RucValidationService`, `SecurityService`, `JwtTokenService`, `CatalogoService`).
  - **`Services/Interfaces/`**: contratos/interfaces para ISP y DIP.
  - **`Services/States/`** (`EstadosEvento.cs`): clases concretas del Patrón State (FSM).
  - **`Services/Strategies/`** (`RecommendationStrategies.cs`, `FactoresDemanda.cs`): algoritmos intercambiables del Patrón Strategy.
- **`Views/`**: vistas Razor HTML del panel administrativo (`Home/`, `Eventos/`, `Account/`, `Shared/`).
- **`wwwroot/`**: archivos estáticos públicos del panel MVC (CSS `site.css`, Bootstrap, JavaScript).
- **`Properties/`**: `launchSettings.json` (puertos locales y perfiles de ejecución).
- **`Program.cs`**: punto de entrada que configura BD (SQLite/PostgreSQL), inyección de dependencias, Cookies + JWT, CORS, Swagger y el pipeline HTTP.

#### B. `quito-vibes-portal/` — Frontend Ciudadano (React 18 + Vite)
- **`public/`**: archivos estáticos públicos (`manifest.webmanifest` e `icon.svg`).
- **`src/`**: código fuente de la SPA responsive (PC y celular):
  - `App.jsx` y `main.jsx`: componente raíz, navegación adaptativa, sesión y cartelera de eventos próximos y concluidos.
  - `styles.css`: estilos institucionales y adaptación responsive para PC y celulares.
  - **`src/services/`** (`api.js`): cliente HTTP (`fetch`) que inyecta automáticamente el token `Bearer JWT` y consume `/api/v1/*`.
  - **`src/components/`**: componentes reutilizables (`EventDetailModal.jsx`, `QrTicketCard.jsx`, `MyPassesView.jsx`, `RecommendationsView.jsx`, `SocialGraphView.jsx`, `LoginModal.jsx`).

#### C. `QuitoVibesMvc.Tests/` — Pruebas Automatizadas (xUnit)
- **`DomainUnitTests.cs`**: 25 pruebas unitarias aisladas (RUC SRI, máquina de estados FSM, validaciones de evento, hashing de contraseñas y factores de demanda).
- **`FunctionalApiAndMvcTests.cs`**: 3 pruebas funcionales de extremo a extremo con `WebApplicationFactory` (API pública, eventos concluidos de Fiestas de Quito, registro previo, generación/validación de QR y bloqueo de duplicados, grafo social, recomendaciones y seguridad MVC).

*(Carpetas generadas automáticamente que no se programan manualmente ni se suben a Git: `bin/`, `obj/`, `.vs/`, `node_modules/`, `dist/`).*
