using QuitoVibesMvc.Models.Enums;
using QuitoVibesMvc.Services;
using QuitoVibesMvc.Services.States;
using QuitoVibesMvc.Services.Strategies;

namespace QuitoVibesMvc.Tests
{
    public class DomainUnitTests
    {
        // ---------- Validación de RUC Ecuatoriano (SRI) ----------

        [Theory]
        [InlineData("1760003410001", true)]   // Entidad Pública (Municipio de Quito)
        [InlineData("1790016919001", true)]   // Sociedad Privada
        [InlineData("1710034065001", true)]   // Persona Natural
        [InlineData("1700000000001", false)]  // Dígito verificador inválido
        [InlineData("176000341001", false)]   // Longitud incorrecta (12)
        [InlineData("9960003410001", false)]  // Provincia inválida (99)
        [InlineData("1710034065002", false)]  // Sufijo distinto de 001
        [InlineData("", false)]               // Vacío
        public void RucValidation_ValidaSegunAlgoritmoSri(string ruc, bool esperado)
        {
            var service = new RucValidationService();
            var valido = service.ValidarRuc(ruc, out var error);

            Assert.Equal(esperado, valido);
            if (!esperado) Assert.False(string.IsNullOrWhiteSpace(error));
        }

        // ---------- Patrón State (Core 4: Máquina de Estados Finitos) ----------

        private static EventoStateMachineService CrearFsm() => new(new IEstadoEvento[]
        {
            new EstadoBorrador(),
            new EstadoPendienteRevision(),
            new EstadoPublicado(),
            new EstadoConcluido(),
            new EstadoCancelado()
        });

        [Theory]
        [InlineData(EstadoEvento.Borrador, EstadoEvento.PendienteRevision, true)]
        [InlineData(EstadoEvento.Borrador, EstadoEvento.Cancelado, true)]
        [InlineData(EstadoEvento.PendienteRevision, EstadoEvento.Publicado, true)]
        [InlineData(EstadoEvento.PendienteRevision, EstadoEvento.Borrador, true)]
        [InlineData(EstadoEvento.Publicado, EstadoEvento.Concluido, true)]
        [InlineData(EstadoEvento.Publicado, EstadoEvento.Cancelado, true)]
        [InlineData(EstadoEvento.Cancelado, EstadoEvento.Borrador, true)]
        // Transiciones ilegales bloqueadas
        [InlineData(EstadoEvento.Borrador, EstadoEvento.Publicado, false)]
        [InlineData(EstadoEvento.Borrador, EstadoEvento.Concluido, false)]
        [InlineData(EstadoEvento.PendienteRevision, EstadoEvento.Concluido, false)]
        [InlineData(EstadoEvento.Publicado, EstadoEvento.Borrador, false)]
        [InlineData(EstadoEvento.Concluido, EstadoEvento.Publicado, false)]
        [InlineData(EstadoEvento.Concluido, EstadoEvento.Cancelado, false)]
        public void Fsm_RegulaTransicionesPermitidasYBloqueaIlegales(EstadoEvento origen, EstadoEvento destino, bool permitido)
        {
            var fsm = CrearFsm();
            var actual = origen;

            var ok = fsm.TryTransition(ref actual, destino, out var error);

            Assert.Equal(permitido, ok);
            Assert.Equal(permitido ? destino : origen, actual);
            if (!permitido) Assert.Contains("Transición denegada", error);
        }

        // ---------- SRP: Validador de Evento ----------

        [Fact]
        public void EventoValidator_RechazaAforoCeroFechaPasadaYRangoInvertido()
        {
            var validator = new EventoValidator();
            var pasado = DateTime.Now.AddDays(-2);
            var antesDelPasado = pasado.AddHours(-3);

            var errores = validator.ValidarCreacion(0, pasado, antesDelPasado);

            Assert.Contains(errores, e => e.Campo == "Aforo");
            Assert.Contains(errores, e => e.Campo == "FechaInicio");
            Assert.Contains(errores, e => e.Campo == "FechaFin");
        }

        [Fact]
        public void EventoValidator_AceptaDatosValidos()
        {
            var validator = new EventoValidator();
            var inicio = DateTime.Now.AddDays(3);
            var fin = inicio.AddHours(2);

            var errores = validator.ValidarCreacion(200, inicio, fin);

            Assert.Empty(errores);
        }

        // ---------- Patrón Strategy: Seguridad / Hashing ----------

        [Fact]
        public void SecurityService_VerificaMd5YSha256YRechazaTextoPlano()
        {
            var security = new SecurityService(new IPasswordHashStrategy[]
            {
                new Md5PasswordHashStrategy(),
                new Sha256PasswordHashStrategy()
            });

            var md5 = security.HashPasswordMd5("quito123");
            var sha = security.HashPasswordSha256("quito123");

            Assert.True(security.VerifyPassword("quito123", md5));
            Assert.True(security.VerifyPassword("quito123", sha));
            // El fallback inseguro de texto plano fue eliminado
            Assert.False(security.VerifyPassword("quito123", "quito123"));
            Assert.False(security.VerifyPassword("otra", md5));
        }

        // ---------- Patrón Strategy: Factores de Demanda (Core 3) ----------

        [Fact]
        public void FactoresDemanda_AumentanEnFinDeSemanaYHorarioNocturno()
        {
            IFactorDemanda dia = new FactorDiaSemana();
            IFactorDemanda hora = new FactorHorario();

            // Sábado 20:00 vs Miércoles 10:00
            var sabadoNoche = new DateTime(2026, 12, 12, 20, 0, 0);
            var miercolesManana = new DateTime(2026, 12, 9, 10, 0, 0);

            var multSabado = dia.Evaluar(sabadoNoche).Multiplicador * hora.Evaluar(sabadoNoche).Multiplicador;
            var multMiercoles = dia.Evaluar(miercolesManana).Multiplicador * hora.Evaluar(miercolesManana).Multiplicador;

            Assert.True(multSabado > multMiercoles);
            Assert.Equal(1.45, dia.Evaluar(sabadoNoche).Multiplicador);
            Assert.Equal(1.25, hora.Evaluar(sabadoNoche).Multiplicador);
        }
    }
}
