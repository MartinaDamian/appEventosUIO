using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using QuitoVibesMvc.Data;
using QuitoVibesMvc.Repositories;
using QuitoVibesMvc.Services;
using QuitoVibesMvc.Services.Interfaces;
using QuitoVibesMvc.Services.States;
using QuitoVibesMvc.Services.Strategies;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

// En plataformas cloud (Render/Railway) el puerto viene en la variable PORT
if (Environment.GetEnvironmentVariable("PORT") is { Length: > 0 } port)
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

// 1. Base de datos: PostgreSQL en producción (DATABASE_URL / PostgreSql) o SQLite en local
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
var pgConn = ResolverConexionPostgres(
    Environment.GetEnvironmentVariable("DATABASE_URL") ?? config.GetConnectionString("PostgreSql"));

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    if (!string.IsNullOrWhiteSpace(pgConn))
        options.UseNpgsql(pgConn);
    else
        options.UseSqlite(config.GetConnectionString("DefaultConnection") ?? "Data Source=quitovibes.db");
});

// 2. Repositorios + Unit of Work (patrón Repository)
builder.Services.AddScoped<IEventoRepository, EventoRepository>();
builder.Services.AddScoped<ICatalogoRepository, CatalogoRepository>();
builder.Services.AddScoped<ISocialRepository, SocialRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IEstadisticasRepository, EstadisticasRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// 3. Patrón State (Core 4)
builder.Services.AddSingleton<IEstadoEvento, EstadoBorrador>();
builder.Services.AddSingleton<IEstadoEvento, EstadoPendienteRevision>();
builder.Services.AddSingleton<IEstadoEvento, EstadoPublicado>();
builder.Services.AddSingleton<IEstadoEvento, EstadoConcluido>();
builder.Services.AddSingleton<IEstadoEvento, EstadoCancelado>();
builder.Services.AddSingleton<IEventoStateMachineService, EventoStateMachineService>();

// 4. Patrón Strategy: hashing, recomendación (Core 1) y factores de demanda (Core 3)
builder.Services.AddSingleton<IPasswordHashStrategy, Md5PasswordHashStrategy>();
builder.Services.AddSingleton<IPasswordHashStrategy, Sha256PasswordHashStrategy>();
builder.Services.AddScoped<IRecommendationStrategy, AfinidadSocialStrategy>();
builder.Services.AddScoped<IRecommendationStrategy, PreferenciaCategoriaStrategy>();
builder.Services.AddScoped<IRecommendationStrategy, PopularidadStrategy>();
builder.Services.AddSingleton<IFactorDemanda, FactorDiaSemana>();
builder.Services.AddSingleton<IFactorDemanda, FactorHorario>();

// 5. Servicios de aplicación
builder.Services.AddSingleton<ISecurityService, SecurityService>();
builder.Services.AddSingleton<IRucValidationService, RucValidationService>();
builder.Services.AddSingleton<IEventoValidator, EventoValidator>();
builder.Services.AddSingleton<IEventoMapper, EventoMapper>();
builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IEventoFormFactory, EventoFormFactory>();
builder.Services.AddScoped<IEventoQueryService, EventoQueryService>();
builder.Services.AddScoped<IEventoCommandService, EventoCommandService>();
builder.Services.AddScoped<ICatalogoService, CatalogoService>();
builder.Services.AddScoped<ISocialGraphService, SocialGraphService>();
builder.Services.AddScoped<IRecommendationService, RecommendationService>();
builder.Services.AddScoped<IPredictionService, PredictionService>();
builder.Services.AddScoped<ICheckInService, CheckInService>();

// 6. Autenticación: cookie para el panel MVC, JWT Bearer para la API
var jwtKey = config["Jwt:Key"] ?? throw new InvalidOperationException("Falta la configuración Jwt:Key.");
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ReturnUrlParameter = "ReturnUrl";
        options.ExpireTimeSpan = TimeSpan.FromHours(4);
        options.SlidingExpiration = true;
    })
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = config["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = config["Jwt:Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

// 7. CORS para la SPA (soporta appsettings y variable de entorno CORS_ORIGINS separada por comas)
var origenes = (config.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>())
    .Concat((Environment.GetEnvironmentVariable("CORS_ORIGINS") ?? "")
        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
    .Select(o => o.TrimEnd('/'))
    .Distinct(StringComparer.OrdinalIgnoreCase)
    .ToArray();

builder.Services.AddCors(o => o.AddPolicy("Spa", p => p
    .WithOrigins(origenes)
    .AllowAnyHeader()
    .AllowAnyMethod()));

// 8. MVC + API (JSON en camelCase y enums como texto)
builder.Services.AddControllersWithViews()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// 9. Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Quito Vibes API",
        Version = "v1",
        Description = "API REST (JSON) de la agenda cultural de Quito: eventos, check-ins, recomendaciones y grafo social."
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Pega el token obtenido en /api/v1/auth/login."
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Datos iniciales
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        DbInitializer.Initialize(
            services.GetRequiredService<ApplicationDbContext>(),
            services.GetRequiredService<ISecurityService>());
    }
    catch (Exception ex)
    {
        services.GetRequiredService<ILogger<Program>>().LogError(ex, "Error al inicializar la base de datos.");
    }
}

// Errores no controlados: JSON para /api, página de error para el MVC
app.UseWhen(ctx => ctx.Request.Path.StartsWithSegments("/api"), api =>
    api.UseExceptionHandler(handler => handler.Run(async ctx =>
    {
        ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await ctx.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = 500,
            Title = "Error interno del servidor."
        });
    })));

if (!app.Environment.IsDevelopment())
{
    app.UseWhen(ctx => !ctx.Request.Path.StartsWithSegments("/api"), mvc =>
    {
        mvc.UseExceptionHandler("/Home/Error");
        mvc.UseHsts();
    });
}

app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Quito Vibes API v1"));

app.UseStaticFiles();
app.UseRouting();
app.UseCors("Spa");
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "ok", utc = DateTime.UtcNow }));

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

static string? ResolverConexionPostgres(string? raw)
{
    if (string.IsNullOrWhiteSpace(raw)) return null;
    if (!raw.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) &&
        !raw.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
        return raw;

    var uri = new Uri(raw);
    var userInfo = uri.UserInfo.Split(':', 2);
    var user = Uri.UnescapeDataString(userInfo[0]);
    var pass = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : "";
    var db = uri.AbsolutePath.TrimStart('/');
    var port = uri.Port > 0 ? uri.Port : 5432;
    return $"Host={uri.Host};Port={port};Database={db};Username={user};Password={pass};SSL Mode=Require;Trust Server Certificate=true";
}

// Necesario para las pruebas de integración (WebApplicationFactory)
public partial class Program { }
