# 🏛️ Quito Vibes / A la Vuelta — Plataforma Cultural (ASP.NET Core 9 MVC + API REST + React SPA)

[![.NET Version](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![React](https://img.shields.io/badge/React-18_%2B_Vite-61DAFB?style=for-the-badge&logo=react)](https://react.dev/)
[![Architecture](https://img.shields.io/badge/SOLID_%2B_Patterns-Repository%20%7C%20State%20%7C%20Strategy%20%7C%20Factory-blue?style=for-the-badge)]()
[![Tests](https://img.shields.io/badge/xUnit-28_Passed-brightgreen?style=for-the-badge)]()

Plataforma web integral para la agenda cultural y red social del **Distrito Metropolitano de Quito**, evolucionada bajo el proceso de diseño de ingeniería **UDLA-ABET** con arquitectura desacoplada en dos aplicaciones que comparten el mismo dominio y base de datos:

1. **Panel Administrativo MVC (`QuitoVibesMvc/`)**: aplicación ASP.NET Core 9 MVC protegida por cookies y roles (`Admin`, `GestorCultural`) para el registro y trazabilidad de eventos culturales, con cascadas AJAX, validación matemática de RUC (SRI) y máquina de estados finitos (FSM).
2. **API REST JSON (`QuitoVibesMvc/Controllers/Api/`)**: expone bajo `/api/v1/*` la cartelera pública, catálogos jerárquicos, autenticación JWT, check-ins sociales, recomendaciones colaborativas y grafo social, con documentación interactiva en `/swagger`.
3. **Portal Ciudadano SPA (`quito-vibes-portal/`)**: aplicación web en **React 18 + Vite** orientada exclusivamente a ciudadanos que consume la API REST JSON.

---

## 🧩 Principios SOLID y Patrones de Diseño Aplicados

| Principio / Patrón | Problema original detectado | Solución aplicada |
| :--- | :--- | :--- |
| **SRP (Single Responsibility)** | `EventoService` concentraba consultas, comandos, validaciones, mapeo, listas desplegables y validación de RUC; las reglas de negocio estaban duplicadas en el controlador. | Separación en `EventoQueryService`, `EventoCommandService`, `EventoValidator`, `EventoMapper`, `EventoFormFactory` y `CatalogoService`. |
| **OCP (Open/Closed)** | La FSM usaba un diccionario rígido, el recomendador tenía puntajes quemados y la predicción usaba condicionales fijos. | Extensible por registro de nuevas clases de estado (`IEstadoEvento`), estrategias de recomendación (`IRecommendationStrategy`), factores de demanda (`IFactorDemanda`) y estrategias de hash (`IPasswordHashStrategy`). |
| **DIP (Dependency Inversion)** | `EventosController` y `HomeController` inyectaban `ApplicationDbContext` directamente. | Abstracción mediante `IUnitOfWork` y repositorios (`IEventoRepository`, `ICatalogoRepository`, `ISocialRepository`, `IUserRepository`, `IEstadisticasRepository`). |
| **Patrón Repository + Unit of Work** | Consultas EF Core dispersas en controladores y servicios. | Encapsulado en `Repositories/` con transacciones coordinadas en `UnitOfWork`. |
| **Patrón State (Core 4)** | Transiciones de estado manejadas en diccionario estático. | Clases `EstadoBorrador`, `EstadoPendienteRevision`, `EstadoPublicado`, `EstadoConcluido`, `EstadoCancelado` en `Services/States/`. |
| **Patrón Strategy (Cores 1 y 3 + Seguridad)** | Lógica monolítica en recomendación, predicción y hashing (que además contenía un fallback inseguro en texto plano). | `AfinidadSocialStrategy`, `PreferenciaCategoriaStrategy`, `PopularidadStrategy`; `FactorDiaSemana`, `FactorHorario`; `Md5PasswordHashStrategy`, `Sha256PasswordHashStrategy` (sin texto plano). |
| **Patrón Factory** | Duplicación al construir formularios y pérdida de listas en cascada al fallar validaciones. | `EventoFormFactory` arma y repuebla las listas jerárquicas (`Provincia → Cantón → Parroquia`, `Categoría → Subcategoría`). |

---

## 🧠 Los 4 Cores Funcionales

- **Core 1 — Collaborative Filtering Engine (`RecommendationService`):** recomienda eventos vigentes no visitados combinando afinidad social con amigos, preferencias de subcategoría del usuario y sus `Squads`, y popularidad.
- **Core 2 — Social Graph Analysis (`SocialGraphService` + `CheckInService`):** cada amistad (`Amistad`) es una arista ponderada (`PesoAfinidad`). Al hacer check-in en un evento (`POST /api/v1/checkins`), el sistema detecta coincidencias con amigos o miembros del mismo squad y recalcula dinámicamente `PesoAfinidad`.
- **Core 3 — Probabilistic Modeling (`PredictionService`):** consultas LINQ agregadas suavizadas con prior bayesiano + estrategias de día/horario para estimar ocupación esperada, nivel de riesgo de sobreaforo y compatibilidad de vibra.
- **Core 4 — Finite State Machine (`EventoStateMachineService`):** ciclo `Borrador → PendienteRevision → Publicado → Concluido` (con `Cancelado`), bloqueando saltos ilegales en el backend.

---

## 🌐 Endpoints de la API REST (`/api/v1`)

Documentación interactiva disponible en `/swagger`.

| Método | Ruta | Auth | Descripción |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/v1/auth/login` | Pública | Autenticación de usuario y emisión de token JWT Bearer. |
| `GET` | `/api/v1/eventos` | Pública | Cartelera paginada de eventos publicados y vigentes (filtros: `search`, `categoriaId`, `parroquiaId`). |
| `GET` | `/api/v1/eventos/{id}` | Pública | Detalle de evento publicado incluyendo predicción probabilística (Core 3). |
| `GET` | `/api/v1/catalogos/provincias` | Pública | Lista de provincias. |
| `GET` | `/api/v1/catalogos/provincias/{id}/cantones` | Pública | Cantones por provincia. |
| `GET` | `/api/v1/catalogos/cantones/{id}/parroquias` | Pública | Parroquias por cantón. |
| `GET` | `/api/v1/catalogos/categorias` | Pública | Categorías culturales principales. |
| `GET` | `/api/v1/catalogos/categorias/{id}/subcategorias` | Pública | Subcategorías por categoría principal. |
| `POST` | `/api/v1/checkins` | JWT | Registra check-in y refuerza `PesoAfinidad` con coincidencias (Cores 1 y 2). |
| `GET` | `/api/v1/checkins/mios` | JWT | Historial de check-ins del ciudadano. |
| `GET` | `/api/v1/me` | JWT | Perfil del usuario autenticado. |
| `GET` | `/api/v1/me/recomendaciones` | JWT | Recomendaciones puntuadas con motivos (Core 1). |
| `GET` | `/api/v1/me/grafo` | JWT | Grafo social ponderado (amigos + `PesoAfinidad`) y squads (Core 2). |
| `GET` | `/api/v1/me/squads/{id}/recomendaciones` | JWT | Recomendaciones grupales para un squad. |

---

## 🔑 Credenciales de Prueba

| Rol | Usuario | Contraseña | Acceso |
| :--- | :--- | :--- | :--- |
| **Admin** | `admin` | `admin123` | Panel Administrativo MVC + API |
| **Gestor Cultural** | `gestor` | `quito123` | Panel Administrativo MVC + API |
| **Ciudadano (Squad)** | `usuario` | `quito123` | Portal Ciudadano React (JWT) — bloqueado en Panel Admin |
| **Amigo Squad** | `amigo` | `quito123` | Portal Ciudadano React (JWT) — ideal para probar Check-In en *Gala Lírica* y ver subir la afinidad con `usuario` de `12.5` a `15.0` |
| **Ciudadana** | `ana` | `quito123` | Portal Ciudadano React (JWT) |

---

## 🚀 Ejecución Local

### 1. Backend (Panel Admin MVC + API REST + Swagger)
```bash
cd QuitoVibesMvc
dotnet run
```
- Panel Admin MVC: `http://localhost:5000`
- Swagger OpenAPI: `http://localhost:5000/swagger`

### 2. Frontend (Portal Ciudadano React + Vite)
```bash
cd quito-vibes-portal
npm install
npm run dev
```
- Portal Ciudadano: `http://localhost:5173`

### 3. Pruebas Automatizadas (xUnit)
```bash
dotnet test QuitoVibes.sln
```
Ejecuta **28 pruebas** (25 unitarias + 3 funcionales de extremo a extremo contra la aplicación completa).

---

## ☁️ Guía de Despliegue (Gratis)

### Paso 1: Subir el repositorio a GitHub
Sube toda la carpeta raíz (incluye `Dockerfile`, `render.yaml`, `QuitoVibesMvc/` y `quito-vibes-portal/`).

### Paso 2: Desplegar Backend (MVC + API) en **Render**
1. En [Render](https://render.com), crea un **New Web Service** conectando tu repositorio (o usa **New Blueprint** para detectar `render.yaml` automáticamente).
2. Runtime: **Docker** (usa el `Dockerfile` raíz). Health Check Path: `/health`.
3. Variables de entorno recomendadas:
   - `ASPNETCORE_ENVIRONMENT=Production`
   - `Jwt__Key=<cadena secreta aleatoria de al menos 32 caracteres>`
   - `Jwt__Issuer=QuitoVibes`
   - `Jwt__Audience=QuitoVibesPortal`
   - `CORS_ORIGINS=https://tu-portal.vercel.app` *(se actualiza en el paso 3)*
   - `PortalCiudadano__Url=https://tu-portal.vercel.app`
   - *(Opcional para persistencia permanente)* `DATABASE_URL=<connection string postgresql://... de Neon, Supabase o Render Postgres>`. Si no se define, usa SQLite con siembra automática al iniciar.

### Paso 3: Desplegar Frontend (React SPA) en **Vercel** o **Netlify**
1. Importa el mismo repositorio en [Vercel](https://vercel.com) (o [Netlify](https://netlify.com)).
2. Configura **Root Directory** = `quito-vibes-portal`.
3. Build command: `npm run build` | Output directory: `dist`.
4. Variable de entorno:
   - `VITE_API_URL=https://tu-backend.onrender.com` *(sin barra final)*.
5. Copia la URL asignada (ej. `https://quito-vibes-portal.vercel.app`) y pégala en `CORS_ORIGINS` y `PortalCiudadano__Url` en Render.

---

## 📄 Documentación de Ingeniería (UDLA-ABET)

El informe completo siguiendo el proceso de diseño de ingeniería de 7 etapas (diagnóstico, alternativas con matriz ponderada, diagramas UML, SOLID/patrones, pruebas y especificación de API JSON) está disponible en [`DOCUMENTO_INGENIERIA_UDLA_ABET.md`](./DOCUMENTO_INGENIERIA_UDLA_ABET.md).
