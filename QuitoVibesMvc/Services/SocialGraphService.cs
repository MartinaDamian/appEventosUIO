using QuitoVibesMvc.Models.Api;
using QuitoVibesMvc.Models.Entities;
using QuitoVibesMvc.Repositories;
using QuitoVibesMvc.Services.Interfaces;

namespace QuitoVibesMvc.Services
{
    /// <summary>
    /// Core 2: grafo social. Cada Amistad es una arista cuyo PesoAfinidad crece cuando
    /// ambos usuarios asisten juntos a un evento (ver CheckInService).
    /// </summary>
    public class SocialGraphService : ISocialGraphService
    {
        private const double PesoMaximo = 100.0;
        private readonly IUnitOfWork _uow;
        private readonly ILogger<SocialGraphService> _logger;

        public SocialGraphService(IUnitOfWork uow, ILogger<SocialGraphService> logger)
        {
            _uow = uow;
            _logger = logger;
        }

        public async Task<double> RecalcularPesoAfinidadAsync(int usuarioId1, int usuarioId2, double incrementoPorEvento = 2.5)
        {
            var amistad = await _uow.Social.ObtenerAmistadAsync(usuarioId1, usuarioId2);

            if (amistad == null)
            {
                amistad = new Amistad
                {
                    UsuarioSolicitanteId = usuarioId1,
                    UsuarioReceptorId = usuarioId2,
                    Estado = "Aceptada",
                    PesoAfinidad = Math.Min(PesoMaximo, 1.0 + incrementoPorEvento),
                    FechaCreacion = DateTime.Now,
                    UltimaInteraccion = DateTime.Now
                };
                await _uow.Social.AddAmistadAsync(amistad);
            }
            else
            {
                amistad.PesoAfinidad = Math.Min(PesoMaximo, amistad.PesoAfinidad + incrementoPorEvento);
                amistad.UltimaInteraccion = DateTime.Now;
            }

            await _uow.SaveChangesAsync();
            _logger.LogInformation("Grafo social: afinidad {U1}-{U2} = {Peso}", usuarioId1, usuarioId2, amistad.PesoAfinidad);
            return amistad.PesoAfinidad;
        }

        public async Task<GrafoSocialDto> ObtenerGrafoAsync(int usuarioId)
        {
            var usuario = await _uow.Users.ObtenerPorIdAsync(usuarioId);
            var amistades = await _uow.Social.AmistadesDeUsuarioAsync(usuarioId);
            var squads = await _uow.Social.SquadsDeUsuarioAsync(usuarioId);

            return new GrafoSocialDto
            {
                UsuarioId = usuarioId,
                Nombre = usuario?.NombreCompleto ?? "",
                Amigos = amistades
                    .Select(a =>
                    {
                        var amigo = a.UsuarioSolicitanteId == usuarioId ? a.UsuarioReceptor : a.UsuarioSolicitante;
                        return new AmigoAfinidadDto
                        {
                            UsuarioId = amigo.Id,
                            Nombre = amigo.NombreCompleto,
                            PesoAfinidad = Math.Round(a.PesoAfinidad, 1),
                            Nivel = a.PesoAfinidad >= 10 ? "Fuerte" : a.PesoAfinidad >= 5 ? "Media" : "Nueva",
                            UltimaInteraccion = a.UltimaInteraccion
                        };
                    })
                    .OrderByDescending(x => x.PesoAfinidad)
                    .ToList(),
                Squads = squads.Select(s => new SquadDto
                {
                    Id = s.Id,
                    Nombre = s.Nombre,
                    Descripcion = s.Descripcion,
                    Miembros = s.Miembros.Select(m => m.User.NombreCompleto).ToList()
                }).ToList()
            };
        }
    }
}
