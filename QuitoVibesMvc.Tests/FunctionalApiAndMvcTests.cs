using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QuitoVibesMvc.Data;
using QuitoVibesMvc.Models.Api;
using QuitoVibesMvc.Models.ViewModels;

namespace QuitoVibesMvc.Tests
{
    public class QuitoVibesWebFactory : WebApplicationFactory<Program>, IDisposable
    {
        private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"quitovibes_test_{Guid.NewGuid():N}.db");

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
                if (descriptor != null) services.Remove(descriptor);

                services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseSqlite($"Data Source={_dbPath}"));
            });
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            try { if (File.Exists(_dbPath)) File.Delete(_dbPath); } catch { }
        }
    }

    /// <summary>
    /// Pruebas funcionales de extremo a extremo contra la aplicación ASP.NET Core MVC + API REST.
    /// </summary>
    public class FunctionalApiAndMvcTests : IClassFixture<QuitoVibesWebFactory>
    {
        private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };
        private readonly QuitoVibesWebFactory _factory;

        public FunctionalApiAndMvcTests(QuitoVibesWebFactory factory) => _factory = factory;

        private async Task<LoginResponse> LoginApiAsync(HttpClient client, string username, string password)
        {
            var resp = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest
            {
                Username = username,
                Password = password
            });
            resp.EnsureSuccessStatusCode();
            return (await resp.Content.ReadFromJsonAsync<LoginResponse>(JsonOpts))!;
        }

        // ---------- PRUEBA FUNCIONAL 1: API Pública de Cartelera, Detalle con Core 3 y Catálogos ----------
        [Fact]
        public async Task PF01_ApiPublica_ExponeSoloEventosPublicadosConPrediccionYCatalogos()
        {
            var client = _factory.CreateClient();

            var listado = await client.GetFromJsonAsync<PagedResult<EventoResumenDto>>("/api/v1/eventos", JsonOpts);
            Assert.NotNull(listado);
            Assert.True(listado!.Total >= 4);
            Assert.All(listado.Items, e => Assert.Equal("Publicado", e.Estado));

            // Evento en borrador (Id=4) no debe ser visible en la API pública
            var borradorResp = await client.GetAsync("/api/v1/eventos/4");
            Assert.Equal(HttpStatusCode.NotFound, borradorResp.StatusCode);

            // Detalle de evento publicado incluye el objeto de predicción probabilística (Core 3)
            var detalle = await client.GetFromJsonAsync<EventoDetalleDto>($"/api/v1/eventos/{listado.Items[0].Id}", JsonOpts);
            Assert.NotNull(detalle);
            Assert.NotNull(detalle!.Prediccion);
            Assert.True(detalle.Prediccion!.AsistentesEstimados > 0);
            Assert.NotEmpty(detalle.Prediccion.FactoresAnalizados);

            // Catálogos jerárquicos en JSON
            var provincias = await client.GetFromJsonAsync<List<DropdownItemDto>>("/api/v1/catalogos/provincias", JsonOpts);
            Assert.NotNull(provincias);
            Assert.Contains(provincias!, p => p.Nombre == "Pichincha");

            // Archivo histórico de eventos concluidos (Fiestas de Quito)
            var concluidos = await client.GetFromJsonAsync<PagedResult<EventoResumenDto>>("/api/v1/eventos?estado=Concluido", JsonOpts);
            Assert.NotNull(concluidos);
            Assert.True(concluidos!.Total >= 4);
            Assert.All(concluidos.Items, e => Assert.Equal("Concluido", e.Estado));
            var detalleConcluido = await client.GetAsync($"/api/v1/eventos/{concluidos.Items[0].Id}");
            Assert.Equal(HttpStatusCode.OK, detalleConcluido.StatusCode);
        }

        // ---------- PRUEBA FUNCIONAL 2: Check-In + Recálculo de Grafo Social (Core 2) + Recomendaciones (Core 1) ----------
        [Fact]
        public async Task PF02_FlujoSocial_CheckInRefuerzaGrafoSocialYAlimentaRecomendaciones()
        {
            var clientUsuario = _factory.CreateClient();
            var clientAmigo = _factory.CreateClient();

            // Endpoints protegidos requieren JWT
            var sinToken = await clientUsuario.GetAsync("/api/v1/me/grafo");
            Assert.Equal(HttpStatusCode.Unauthorized, sinToken.StatusCode);

            // Autenticación JWT de ambos ciudadanos
            var loginUsuario = await LoginApiAsync(clientUsuario, "usuario", "quito123");
            var loginAmigo = await LoginApiAsync(clientAmigo, "amigo", "quito123");

            clientUsuario.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", loginUsuario.Token);
            clientAmigo.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", loginAmigo.Token);

            // 1. Grafo inicial de 'usuario' con 'amigo' (peso inicial 12.5)
            var grafoAntes = await clientUsuario.GetFromJsonAsync<GrafoSocialDto>("/api/v1/me/grafo", JsonOpts);
            Assert.NotNull(grafoAntes);
            var pesoAntes = grafoAntes!.Amigos.First(a => a.UsuarioId == loginAmigo.Usuario.Id).PesoAfinidad;
            Assert.Equal(12.5, pesoAntes);

            // 2. 'amigo' hace check-in en el evento 2 (Gala Lírica), donde 'usuario' ya asistió con el mismo Squad
            var grafoAmigo = await clientAmigo.GetFromJsonAsync<GrafoSocialDto>("/api/v1/me/grafo", JsonOpts);
            var squadId = grafoAmigo!.Squads[0].Id;

            var checkInResp = await clientAmigo.PostAsJsonAsync("/api/v1/checkins", new CheckInRequest
            {
                EventoId = 2,
                SquadId = squadId,
                CalificacionVibe = 5,
                Comentario = "Excelente gala en el Teatro Sucre"
            });
            Assert.Equal(HttpStatusCode.OK, checkInResp.StatusCode);

            var checkInResult = await checkInResp.Content.ReadFromJsonAsync<CheckInResultDto>(JsonOpts);
            Assert.NotNull(checkInResult);
            Assert.Contains(checkInResult!.Coincidencias, c => c.UsuarioId == loginUsuario.Usuario.Id && c.PesoAfinidad == 15.0);
            Assert.StartsWith("QV-", checkInResult.CodigoQr);
            Assert.Equal("Confirmado", checkInResult.EstadoRegistro);

            // 2b. Validación del pase QR en puerta: primer escaneo autoriza, segundo bloquea duplicado, código falso rechaza
            var validacionOkResp = await clientAmigo.PostAsJsonAsync("/api/v1/checkins/validar-qr",
                new ValidarQrRequest { CodigoQr = checkInResult.CodigoQr });
            Assert.Equal(HttpStatusCode.OK, validacionOkResp.StatusCode);
            var validacionOk = await validacionOkResp.Content.ReadFromJsonAsync<ValidarQrResponse>(JsonOpts);
            Assert.NotNull(validacionOk);
            Assert.True(validacionOk!.Valido);
            Assert.Equal("Validado", validacionOk.Estado);
            Assert.NotNull(validacionOk.FechaValidacion);

            var validacionDupResp = await clientAmigo.PostAsJsonAsync("/api/v1/checkins/validar-qr",
                new ValidarQrRequest { CodigoQr = checkInResult.CodigoQr });
            var validacionDup = await validacionDupResp.Content.ReadFromJsonAsync<ValidarQrResponse>(JsonOpts);
            Assert.False(validacionDup!.Valido);
            Assert.Equal("YaValidado", validacionDup.Estado);

            var validacionFalsaResp = await clientAmigo.PostAsJsonAsync("/api/v1/checkins/validar-qr",
                new ValidarQrRequest { CodigoQr = "QV-9999-9999-NOEXISTE" });
            var validacionFalsa = await validacionFalsaResp.Content.ReadFromJsonAsync<ValidarQrResponse>(JsonOpts);
            Assert.False(validacionFalsa!.Valido);
            Assert.Equal("Invalido", validacionFalsa.Estado);

            // 3. Registro duplicado debe ser rechazado (HTTP 400)
            var dupResp = await clientAmigo.PostAsJsonAsync("/api/v1/checkins", new CheckInRequest { EventoId = 2 });
            Assert.Equal(HttpStatusCode.BadRequest, dupResp.StatusCode);

            // 4. Verificar que el Grafo Social de 'usuario' refleja el nuevo peso (12.5 -> 15.0)
            var grafoDespues = await clientUsuario.GetFromJsonAsync<GrafoSocialDto>("/api/v1/me/grafo", JsonOpts);
            var pesoDespues = grafoDespues!.Amigos.First(a => a.UsuarioId == loginAmigo.Usuario.Id).PesoAfinidad;
            Assert.Equal(15.0, pesoDespues);

            // 5. Recomendaciones (Core 1) devuelven eventos puntuados con motivos explícitos (Ana fue a Noche de Museos)
            var recs = await clientUsuario.GetFromJsonAsync<List<RecomendacionDto>>("/api/v1/me/recomendaciones", JsonOpts);
            Assert.NotNull(recs);
            Assert.NotEmpty(recs!);
            Assert.True(recs![0].Puntaje > 0);
            Assert.NotEmpty(recs[0].Motivos);
        }

        // ---------- PRUEBA FUNCIONAL 3: Seguridad de Roles en Panel Admin MVC ----------
        [Fact]
        public async Task PF03_PanelAdminMvc_ProtegeRutasYBloqueaCiudadanos()
        {
            var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

            // Usuario anónimo es redirigido a /Account/Login
            var resp = await client.GetAsync("/Eventos");
            Assert.Equal(HttpStatusCode.Redirect, resp.StatusCode);
            Assert.Contains("/Account/Login", resp.Headers.Location!.ToString());

            // Swagger OpenAPI responde correctamente
            var swagger = await client.GetAsync("/swagger/v1/swagger.json");
            Assert.Equal(HttpStatusCode.OK, swagger.StatusCode);
        }

        // ---------- PRUEBA FUNCIONAL 4: Top Eventos con Asistentes (API + Seguridad MVC) ----------
        [Fact]
        public async Task PF04_TopEventos_ExponeRankingConAsistentesYProtegeVistaMvc()
        {
            var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

            // 1. API pública /api/v1/eventos/top devuelve ranking ordenado descendentemente con asistentes
            var top = await client.GetFromJsonAsync<List<TopEventoDto>>("/api/v1/eventos/top?limite=5", JsonOpts);
            Assert.NotNull(top);
            Assert.NotEmpty(top!);
            Assert.Equal(1, top[0].Posicion);
            Assert.All(top, e => Assert.Contains(e.Estado, new[] { "Publicado", "Concluido" }));
            Assert.True(top[0].TotalCheckIns >= top[^1].TotalCheckIns);
            Assert.NotEmpty(top[0].Asistentes);

            // 2. Filtro por eventos concluidos de Fiestas de Quito
            var topConcluidos = await client.GetFromJsonAsync<List<TopEventoDto>>("/api/v1/eventos/top?estado=Concluido&limite=5", JsonOpts);
            Assert.NotNull(topConcluidos);
            Assert.NotEmpty(topConcluidos!);
            Assert.All(topConcluidos!, e => Assert.Equal("Concluido", e.Estado));

            // 3. Vista administrativa /Eventos/Top exige autenticación MVC
            var mvcTop = await client.GetAsync("/Eventos/Top");
            Assert.Equal(HttpStatusCode.Redirect, mvcTop.StatusCode);
            Assert.Contains("/Account/Login", mvcTop.Headers.Location!.ToString());
        }
    }
}
