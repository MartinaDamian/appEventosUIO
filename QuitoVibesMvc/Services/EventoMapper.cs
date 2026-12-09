using QuitoVibesMvc.Models;
using QuitoVibesMvc.Models.Api;
using QuitoVibesMvc.Models.Enums;
using QuitoVibesMvc.Models.ViewModels;
using QuitoVibesMvc.Services.Interfaces;

namespace QuitoVibesMvc.Services
{
    public class EventoMapper : IEventoMapper
    {
        private static string Corta(string texto, int max) =>
            texto.Length > max ? texto[..max] + "..." : texto;

        public EventoItemDto ToItem(EventoCultural e) => new()
        {
            Id = e.Id,
            Titulo = e.Titulo,
            DescripcionCorta = Corta(e.Descripcion, 90),
            CategoriaPrincipal = e.Subcategoria?.CategoriaPrincipal?.Nombre ?? "General",
            Subcategoria = e.Subcategoria?.Nombre ?? "General",
            Parroquia = e.Parroquia?.Nombre ?? "Quito",
            Canton = e.Parroquia?.Canton?.Nombre ?? "Quito",
            UbicacionCompleta = $"{e.Parroquia?.Nombre}, {e.Parroquia?.Canton?.Nombre}",
            Direccion = e.Direccion,
            FechaInicio = e.FechaInicio,
            FechaFin = e.FechaFin,
            Precio = e.Precio,
            Aforo = e.Aforo,
            TotalCheckIns = e.CheckIns.Count,
            Estado = e.Estado,
            Organizador = e.Organizador?.Nombre ?? "Municipio de Quito",
            Vibra = e.Vibra,
            ImagenUrl = e.ImagenUrl
        };

        public EventoResumenDto ToResumen(EventoCultural e)
        {
            var dto = new EventoResumenDto();
            LlenarResumen(dto, e);
            return dto;
        }

        public TopEventoDto ToTop(EventoCultural e, int posicion)
        {
            var calificaciones = e.CheckIns
                .Where(c => c.CalificacionVibe.HasValue)
                .Select(c => c.CalificacionVibe!.Value)
                .ToList();

            var dto = new TopEventoDto
            {
                Posicion = posicion,
                PorcentajeOcupacion = e.Aforo > 0 ? Math.Round((double)e.CheckIns.Count / e.Aforo * 100.0, 2) : 0,
                PromedioVibe = calificaciones.Count > 0 ? Math.Round(calificaciones.Average(), 1) : null,
                TotalValidados = e.CheckIns.Count(c => c.EstadoRegistro == "Validado"),
                Asistentes = e.CheckIns
                    .OrderByDescending(c => c.FechaHoraCheckIn)
                    .Select(c => new AsistenteEventoDto
                    {
                        Nombre = c.User?.NombreCompleto ?? "Ciudadano",
                        Squad = c.Squad?.Nombre,
                        EstadoRegistro = c.EstadoRegistro,
                        CalificacionVibe = c.CalificacionVibe,
                        FechaRegistro = c.FechaHoraCheckIn
                    })
                    .ToList()
            };
            LlenarResumen(dto, e);
            return dto;
        }

        private static void LlenarResumen(EventoResumenDto dto, EventoCultural e)
        {
            dto.Id = e.Id;
            dto.Titulo = e.Titulo;
            dto.DescripcionCorta = Corta(e.Descripcion, 120);
            dto.ImagenUrl = e.ImagenUrl;
            dto.FechaInicio = e.FechaInicio;
            dto.FechaFin = e.FechaFin;
            dto.Precio = e.Precio;
            dto.Aforo = e.Aforo;
            dto.TotalCheckIns = e.CheckIns.Count;
            dto.Vibra = e.Vibra;
            dto.Estado = e.Estado.ToString();
            dto.CategoriaPrincipal = e.Subcategoria?.CategoriaPrincipal?.Nombre ?? "General";
            dto.Subcategoria = e.Subcategoria?.Nombre ?? "General";
            dto.Provincia = e.Parroquia?.Canton?.Provincia?.Nombre ?? "";
            dto.Canton = e.Parroquia?.Canton?.Nombre ?? "";
            dto.Parroquia = e.Parroquia?.Nombre ?? "";
            dto.Organizador = e.Organizador?.Nombre ?? "";
        }

        public EventoDetalleDto ToDetalleApi(EventoCultural e, PrediccionAforoDto? prediccion)
        {
            var dto = new EventoDetalleDto
            {
                Descripcion = e.Descripcion,
                Direccion = e.Direccion,
                OrganizadorEmail = e.Organizador?.Email,
                AsistentesRecientes = e.CheckIns.Take(5).Select(c => c.User?.NombreCompleto ?? "Usuario").ToList(),
                Prediccion = prediccion
            };
            LlenarResumen(dto, e);
            return dto;
        }

        public EventoDetailsViewModel ToDetails(EventoCultural e, PrediccionAforoDto? prediccion, IEnumerable<EstadoEvento> transiciones) => new()
        {
            Id = e.Id,
            Titulo = e.Titulo,
            Descripcion = e.Descripcion,
            Aforo = e.Aforo,
            FechaInicio = e.FechaInicio,
            FechaFin = e.FechaFin,
            Precio = e.Precio,
            ImagenUrl = e.ImagenUrl,
            Vibra = e.Vibra,
            Direccion = e.Direccion,
            Provincia = e.Parroquia?.Canton?.Provincia?.Nombre ?? "",
            Canton = e.Parroquia?.Canton?.Nombre ?? "",
            Parroquia = e.Parroquia?.Nombre ?? "",
            CategoriaPrincipal = e.Subcategoria?.CategoriaPrincipal?.Nombre ?? "",
            Subcategoria = e.Subcategoria?.Nombre ?? "",
            OrganizadorNombre = e.Organizador?.Nombre ?? "",
            OrganizadorRuc = e.Organizador?.Ruc ?? "",
            OrganizadorEmail = e.Organizador?.Email,
            OrganizadorTelefono = e.Organizador?.Telefono,
            Estado = e.Estado,
            TransicionesPermitidas = transiciones.ToList(),
            TotalCheckIns = e.CheckIns.Count,
            AsistentesRecientes = e.CheckIns.Take(5).Select(c => c.User?.NombreCompleto ?? "Usuario").ToList(),
            Prediccion = prediccion
        };

        public EventoEditViewModel ToEdit(EventoCultural e, IEnumerable<EstadoEvento> transiciones) => new()
        {
            Id = e.Id,
            Titulo = e.Titulo,
            Descripcion = e.Descripcion,
            Aforo = e.Aforo,
            FechaInicio = e.FechaInicio,
            FechaFin = e.FechaFin,
            Precio = e.Precio,
            ImagenUrl = e.ImagenUrl,
            Vibra = e.Vibra,
            Direccion = e.Direccion,
            ProvinciaId = e.Parroquia?.Canton?.ProvinciaId ?? 0,
            CantonId = e.Parroquia?.CantonId ?? 0,
            ParroquiaId = e.ParroquiaId,
            CategoriaPrincipalId = e.Subcategoria?.CategoriaPrincipalId ?? 0,
            SubcategoriaId = e.SubcategoriaId,
            OrganizadorId = e.OrganizadorId,
            Estado = e.Estado,
            TransicionesPermitidas = transiciones.ToList()
        };

        public EventoCultural FromCreate(EventoCreateViewModel m) => new()
        {
            Titulo = m.Titulo.Trim(),
            Descripcion = m.Descripcion.Trim(),
            Aforo = m.Aforo,
            FechaInicio = m.FechaInicio,
            FechaFin = m.FechaFin,
            Precio = m.Precio,
            ImagenUrl = m.ImagenUrl?.Trim(),
            Vibra = m.Vibra,
            Direccion = m.Direccion.Trim(),
            ParroquiaId = m.ParroquiaId,
            SubcategoriaId = m.SubcategoriaId,
            OrganizadorId = m.OrganizadorId,
            Estado = EstadoEvento.Borrador,
            FechaCreacion = DateTime.Now
        };

        public void ApplyEdit(EventoEditViewModel m, EventoCultural e)
        {
            e.Titulo = m.Titulo.Trim();
            e.Descripcion = m.Descripcion.Trim();
            e.Aforo = m.Aforo;
            e.FechaInicio = m.FechaInicio;
            e.FechaFin = m.FechaFin;
            e.Precio = m.Precio;
            e.ImagenUrl = m.ImagenUrl?.Trim();
            e.Vibra = m.Vibra;
            e.Direccion = m.Direccion.Trim();
            e.ParroquiaId = m.ParroquiaId;
            e.SubcategoriaId = m.SubcategoriaId;
            e.OrganizadorId = m.OrganizadorId;
            e.FechaUltimaModificacion = DateTime.Now;
        }
    }
}
