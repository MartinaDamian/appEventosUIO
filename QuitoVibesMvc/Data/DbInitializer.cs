using QuitoVibesMvc.Models;
using QuitoVibesMvc.Models.Entities;
using QuitoVibesMvc.Models.Enums;
using QuitoVibesMvc.Services;

namespace QuitoVibesMvc.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context, ISecurityService securityService)
        {
            // Garantizar que la base de datos y esquema estén creados
            context.Database.EnsureCreated();

            // 1. SEED USUARIOS
            if (!context.Users.Any())
            {
                var adminUser = new User
                {
                    Username = "admin",
                    Email = "admin@quito.gob.ec",
                    NombreCompleto = "Administrador Municipio de Quito",
                    PasswordHash = securityService.HashPasswordMd5("admin123"),
                    Rol = "Admin",
                    FechaRegistro = DateTime.Now
                };

                var gestorUser = new User
                {
                    Username = "gestor",
                    Email = "cultura@quito.gob.ec",
                    NombreCompleto = "Mariana Enríquez (Gestor Cultural)",
                    PasswordHash = securityService.HashPasswordMd5("quito123"),
                    Rol = "GestorCultural",
                    FechaRegistro = DateTime.Now
                };

                var normalUser = new User
                {
                    Username = "usuario",
                    Email = "ciudadano@quito.gob.ec",
                    NombreCompleto = "Juan Pérez (Ciudadano)",
                    PasswordHash = securityService.HashPasswordMd5("quito123"),
                    Rol = "Usuario",
                    FechaRegistro = DateTime.Now
                };

                var amigoUser = new User
                {
                    Username = "amigo",
                    Email = "amigo@quito.gob.ec",
                    NombreCompleto = "Carlos Morales (Amigo Squad)",
                    PasswordHash = securityService.HashPasswordMd5("quito123"),
                    Rol = "Usuario",
                    FechaRegistro = DateTime.Now
                };

                var anaUser = new User
                {
                    Username = "ana",
                    Email = "ana@quito.gob.ec",
                    NombreCompleto = "Ana Salazar (Ciudadana)",
                    PasswordHash = securityService.HashPasswordMd5("quito123"),
                    Rol = "Usuario",
                    FechaRegistro = DateTime.Now
                };

                context.Users.AddRange(adminUser, gestorUser, normalUser, amigoUser, anaUser);
                context.SaveChanges();
            }

            // 2. SEED UBICACIÓN JERÁRQUICA: PROVINCIAS -> CANTONES -> PARROQUIAS
            if (!context.Provincias.Any())
            {
                var pichincha = new Provincia { Nombre = "Pichincha", Codigo = "17" };
                var guayas = new Provincia { Nombre = "Guayas", Codigo = "09" };
                var azuay = new Provincia { Nombre = "Azuay", Codigo = "01" };

                context.Provincias.AddRange(pichincha, guayas, azuay);
                context.SaveChanges();

                // Cantones de Pichincha
                var quito = new Canton { Nombre = "Distrito Metropolitano de Quito", ProvinciaId = pichincha.Id };
                var rumiñahui = new Canton { Nombre = "Rumiñahui", ProvinciaId = pichincha.Id };
                var mejia = new Canton { Nombre = "Mejía", ProvinciaId = pichincha.Id };
                var guayaquil = new Canton { Nombre = "Guayaquil", ProvinciaId = guayas.Id };
                var cuenca = new Canton { Nombre = "Cuenca", ProvinciaId = azuay.Id };

                context.Cantones.AddRange(quito, rumiñahui, mejia, guayaquil, cuenca);
                context.SaveChanges();

                // Parroquias de Quito
                var parroquias = new List<Parroquia>
                {
                    new Parroquia { Nombre = "Centro Histórico", CantonId = quito.Id },
                    new Parroquia { Nombre = "La Mariscal (Mariscal Sucre)", CantonId = quito.Id },
                    new Parroquia { Nombre = "Iñaquito (La Carolina)", CantonId = quito.Id },
                    new Parroquia { Nombre = "Cumbayá", CantonId = quito.Id },
                    new Parroquia { Nombre = "Tumbaco", CantonId = quito.Id },
                    new Parroquia { Nombre = "Calderón", CantonId = quito.Id },
                    new Parroquia { Nombre = "La Floresta", CantonId = quito.Id },
                    new Parroquia { Nombre = "San Antonio de Pichincha (Mitad del Mundo)", CantonId = quito.Id },
                    new Parroquia { Nombre = "Cotocollao", CantonId = quito.Id },
                    new Parroquia { Nombre = "Chimbacalle", CantonId = quito.Id },
                    new Parroquia { Nombre = "Sangolquí", CantonId = rumiñahui.Id },
                    new Parroquia { Nombre = "Machachi", CantonId = mejia.Id }
                };

                context.Parroquias.AddRange(parroquias);
                context.SaveChanges();
            }

            // 3. SEED CATEGORÍAS JERÁRQUICAS: PRINCIPALES -> SUBCATEGORÍAS
            if (!context.CategoriasPrincipales.Any())
            {
                var escenicas = new CategoriaPrincipal
                {
                    Nombre = "Artes Escénicas",
                    Descripcion = "Teatro, danza, clown y performances en vivo.",
                    Icono = "bi-masks-theater"
                };

                var musica = new CategoriaPrincipal
                {
                    Nombre = "Música y Conciertos",
                    Descripcion = "Conciertos sinfónicos, festivales acústicos, rock y géneros tradicionales.",
                    Icono = "bi-music-note-beamed"
                };

                var tradiciones = new CategoriaPrincipal
                {
                    Nombre = "Tradiciones y Fiestas de Quito",
                    Descripcion = "Pregones, serenatas, chivas, desfiles patrimoniales y festividades de la ciudad.",
                    Icono = "bi-fire"
                };

                var visuales = new CategoriaPrincipal
                {
                    Nombre = "Artes Visuales y Museos",
                    Descripcion = "Exposiciones plásticas, fotografía, escultura y recorridos de galerías.",
                    Icono = "bi-palette"
                };

                var gastronomia = new CategoriaPrincipal
                {
                    Nombre = "Gastronomía y Ferias Populares",
                    Descripcion = "Festivales de sabores tradicionales, colada morada, dulces quiteños y emprendimientos.",
                    Icono = "bi-cup-hot"
                };

                context.CategoriasPrincipales.AddRange(escenicas, musica, tradiciones, visuales, gastronomia);
                context.SaveChanges();

                var subcategorias = new List<Subcategoria>
                {
                    // Artes Escénicas
                    new Subcategoria { Nombre = "Teatro de Sombras y Títeres", Descripcion = "Obras visuales con sombras chinescas y marionetas.", CategoriaPrincipalId = escenicas.Id },
                    new Subcategoria { Nombre = "Stand Up Comedy & Monólogos", Descripcion = "Humor contemporáneo y narrativa unipersonal.", CategoriaPrincipalId = escenicas.Id },
                    new Subcategoria { Nombre = "Danza Contemporánea y Folclor", Descripcion = "Ballet ecuatoriano y coreografías modernas.", CategoriaPrincipalId = escenicas.Id },

                    // Música
                    new Subcategoria { Nombre = "Orquestas Sinfónicas y Ópera", Descripcion = "Repertorios clásicos en teatros emblemáticos.", CategoriaPrincipalId = musica.Id },
                    new Subcategoria { Nombre = "Rock / Indie Quiteño", Descripcion = "Bandas emergentes y festivales al aire libre.", CategoriaPrincipalId = musica.Id },
                    new Subcategoria { Nombre = "Bandas de Pueblo y Pasillos", Descripcion = "Música tradicional de los barrios capitalinos.", CategoriaPrincipalId = musica.Id },

                    // Tradiciones
                    new Subcategoria { Nombre = "Serenata Quiteña y Pregón", Descripcion = "Homenaje musical nocturno a la Carita de Dios.", CategoriaPrincipalId = tradiciones.Id },
                    new Subcategoria { Nombre = "Desfiles de Luces y Carretas", Descripcion = "Pasacalles patrimoniales en el Centro Histórico.", CategoriaPrincipalId = tradiciones.Id },

                    // Visuales
                    new Subcategoria { Nombre = "Pintura y Escultura Ecuatoriana", Descripcion = "Muestras de la Escuela Quiteña y vanguardias.", CategoriaPrincipalId = visuales.Id },
                    new Subcategoria { Nombre = "Fotografía Patrimonial de Quito", Descripcion = "Galerías del paisaje urbano y memoria histórica.", CategoriaPrincipalId = visuales.Id },

                    // Gastronomía
                    new Subcategoria { Nombre = "Rutas de Huecas y Platos Típicos", Descripcion = "Locro de papa, fritada, hornado y empanadas de viento.", CategoriaPrincipalId = gastronomia.Id },
                    new Subcategoria { Nombre = "Festivales de Colada Morada y Café", Descripcion = "Temporadas culinarias de antaño.", CategoriaPrincipalId = gastronomia.Id }
                };

                context.Subcategorias.AddRange(subcategorias);
                context.SaveChanges();
            }

            // 4. SEED ORGANIZADORES CON RUC OFICIAL VÁLIDO
            if (!context.Organizadores.Any())
            {
                var organizadores = new List<Organizador>
                {
                    new Organizador
                    {
                        Nombre = "Secretaría de Cultura - Municipio de Quito",
                        Ruc = "1760003410001", // RUC oficial público validado por algoritmo SRI
                        Email = "cultura@quito.gob.ec",
                        Telefono = "023952300",
                        Direccion = "Calle Mejía Oe2-66 y Guayaquil",
                        EsVerificado = true
                    },
                    new Organizador
                    {
                        Nombre = "Fundación Teatro Nacional Sucre",
                        Ruc = "1790016919001", // RUC jurídico validado
                        Email = "info@teatrosucre.com",
                        Telefono = "022656400",
                        Direccion = "Plaza del Teatro, Manabí N8-131 y Flores",
                        EsVerificado = true
                    },
                    new Organizador
                    {
                        Nombre = "Colectivo Cultural San Marcos",
                        Ruc = "1710034065001", // RUC de persona natural validado
                        Email = "sanmarcos.cultura@gmail.com",
                        Telefono = "0998877665",
                        Direccion = "Barrio San Marcos, Calle Junín",
                        EsVerificado = true
                    }
                };

                context.Organizadores.AddRange(organizadores);
                context.SaveChanges();
            }

            // 5. SEED EVENTOS CULTURALES CON FSM STATE
            if (!context.Eventos.Any())
            {
                var parroquiaCentro = context.Parroquias.First(p => p.Nombre == "Centro Histórico");
                var parroquiaMariscal = context.Parroquias.First(p => p.Nombre == "La Mariscal (Mariscal Sucre)");
                var parroquiaInaquito = context.Parroquias.First(p => p.Nombre.StartsWith("Iñaquito"));
                var parroquiaFloresta = context.Parroquias.First(p => p.Nombre == "La Floresta");
                var parroquiaCumbaya = context.Parroquias.First(p => p.Nombre == "Cumbayá");

                var subcatSerenata = context.Subcategorias.First(s => s.Nombre.Contains("Serenata"));
                var subcatDesfiles = context.Subcategorias.First(s => s.Nombre.Contains("Desfiles"));
                var subcatSinfonica = context.Subcategorias.First(s => s.Nombre.Contains("Sinfónicas"));
                var subcatBandas = context.Subcategorias.First(s => s.Nombre.Contains("Bandas de Pueblo"));
                var subcatTeatro = context.Subcategorias.First(s => s.Nombre.Contains("Teatro de Sombras"));
                var subcatRock = context.Subcategorias.First(s => s.Nombre.Contains("Rock / Indie"));
                var subcatHuecas = context.Subcategorias.First(s => s.Nombre.Contains("Huecas"));

                var orgMunicipio = context.Organizadores.First(o => o.Ruc == "1760003410001");
                var orgTeatro = context.Organizadores.First(o => o.Ruc == "1790016919001");
                var orgSanMarcos = context.Organizadores.First(o => o.Ruc == "1710034065001");

                var eventos = new List<EventoCultural>
                {
                    new EventoCultural
                    {
                        Titulo = "Gran Serenata a Quito en la Plaza de San Francisco",
                        Descripcion = "Apertura de la semana mayor con la orquesta de instrumentos andinos, mariachis y bandas de pueblo en la explanada de piedra de San Francisco.",
                        Aforo = 3500,
                        FechaInicio = DateTime.Now.AddDays(5).Date.AddHours(19),
                        FechaFin = DateTime.Now.AddDays(5).Date.AddHours(23),
                        Precio = 0.00m,
                        ImagenUrl = "https://images.unsplash.com/photo-1514525253161-7a46d19cd819?w=800",
                        Vibra = "Tradicional",
                        Direccion = "Plaza de San Francisco, Cuenca y Sucre",
                        ParroquiaId = parroquiaCentro.Id,
                        SubcategoriaId = subcatSerenata.Id,
                        OrganizadorId = orgMunicipio.Id,
                        Estado = EstadoEvento.Publicado, // FSM Publicado
                        FechaCreacion = DateTime.Now.AddDays(-2)
                    },
                    new EventoCultural
                    {
                        Titulo = "Gala Lírica 'Voces de la Mitad del Mundo' en Teatro Sucre",
                        Descripcion = "Presentación estelar de tenores y sopranos ecuatorianos interpretando arias de ópera y pasillos orquestados de Sixto María Durán.",
                        Aforo = 780,
                        FechaInicio = DateTime.Now.AddDays(8).Date.AddHours(20),
                        FechaFin = DateTime.Now.AddDays(8).Date.AddHours(22).AddMinutes(30),
                        Precio = 15.00m,
                        ImagenUrl = "https://images.unsplash.com/photo-1465847899084-d164df4dedc6?w=800",
                        Vibra = "Bohemio",
                        Direccion = "Teatro Nacional Sucre, Plaza del Teatro",
                        ParroquiaId = parroquiaCentro.Id,
                        SubcategoriaId = subcatSinfonica.Id,
                        OrganizadorId = orgTeatro.Id,
                        Estado = EstadoEvento.Publicado,
                        FechaCreacion = DateTime.Now.AddDays(-3)
                    },
                    new EventoCultural
                    {
                        Titulo = "Festival de Teatro de Sombras 'Leyendas del Panecillo'",
                        Descripcion = "Puesta en escena interactiva con marionetas gigantes y juegos de luces silueteadas sobre la leyenda de la Virgen y la Olla del Panecillo.",
                        Aforo = 120,
                        FechaInicio = DateTime.Now.AddDays(12).Date.AddHours(18),
                        FechaFin = DateTime.Now.AddDays(12).Date.AddHours(20),
                        Precio = 5.00m,
                        ImagenUrl = "https://images.unsplash.com/photo-1507676184212-d03ab07a01bf?w=800",
                        Vibra = "Familiar",
                        Direccion = "Casa Cultural San Marcos, Calle Junín Oe1-45",
                        ParroquiaId = parroquiaCentro.Id,
                        SubcategoriaId = subcatTeatro.Id,
                        OrganizadorId = orgSanMarcos.Id,
                        Estado = EstadoEvento.PendienteRevision, // FSM PendienteRevision
                        FechaCreacion = DateTime.Now.AddHours(-12)
                    },
                    new EventoCultural
                    {
                        Titulo = "Encuentro Indie La Floresta - Acordes Bajo el Techo",
                        Descripcion = "Propuesta independiente de bandas de indie pop en galerías comunitarias y patios de cine Ocho y Medio.",
                        Aforo = 200,
                        FechaInicio = DateTime.Now.AddDays(15).Date.AddHours(17),
                        FechaFin = DateTime.Now.AddDays(15).Date.AddHours(21),
                        Precio = 8.00m,
                        ImagenUrl = "https://images.unsplash.com/photo-1470225620780-dba8ba36b745?w=800",
                        Vibra = "Juvenil",
                        Direccion = "Calle Valladolid y Pontevedra, La Floresta",
                        ParroquiaId = parroquiaFloresta.Id,
                        SubcategoriaId = subcatRock.Id,
                        OrganizadorId = orgSanMarcos.Id,
                        Estado = EstadoEvento.Borrador, // FSM Borrador
                        FechaCreacion = DateTime.Now.AddHours(-4)
                    },
                    new EventoCultural
                    {
                        Titulo = "Noche de Museos: Escuela Quiteña bajo las Estrellas",
                        Descripcion = "Recorrido nocturno gratuito por salas de arte colonial y contemporáneo con mediación cultural y música en vivo.",
                        Aforo = 400,
                        FechaInicio = DateTime.Now.AddDays(9).Date.AddHours(19),
                        FechaFin = DateTime.Now.AddDays(9).Date.AddHours(22),
                        Precio = 0.00m,
                        ImagenUrl = "https://images.unsplash.com/photo-1565008447742-97f6f38c985c?w=800",
                        Vibra = "Bohemio",
                        Direccion = "García Moreno y Sucre, Centro Histórico",
                        ParroquiaId = parroquiaCentro.Id,
                        SubcategoriaId = context.Subcategorias.First(s => s.Nombre.Contains("Pintura")).Id,
                        OrganizadorId = orgMunicipio.Id,
                        Estado = EstadoEvento.Publicado,
                        FechaCreacion = DateTime.Now.AddDays(-4)
                    },
                    new EventoCultural
                    {
                        Titulo = "Ruta de Huecas Quiteñas: Sabores de La Floresta",
                        Descripcion = "Feria gastronómica con locro de papa, empanadas de viento y colada morada de la mano de emprendedores del barrio.",
                        Aforo = 300,
                        FechaInicio = DateTime.Now.AddDays(11).Date.AddHours(12),
                        FechaFin = DateTime.Now.AddDays(11).Date.AddHours(18),
                        Precio = 3.00m,
                        ImagenUrl = "https://images.unsplash.com/photo-1555396273-367ea4eb4db5?w=800",
                        Vibra = "Familiar",
                        Direccion = "Calle Galavis y Av. Coruña, La Floresta",
                        ParroquiaId = parroquiaFloresta.Id,
                        SubcategoriaId = subcatHuecas.Id,
                        OrganizadorId = orgSanMarcos.Id,
                        Estado = EstadoEvento.Publicado,
                        FechaCreacion = DateTime.Now.AddDays(-1)
                    },
                    // Eventos concluidos recientes — Fiestas de Quito
                    new EventoCultural
                    {
                        Titulo = "Desfile de la Confraternidad Quiteña Norte — Fiestas de Quito",
                        Descripcion = "Celebración oficial por la Fundación de Quito con comparsas barriales, carros alegóricos, bandas de pueblo y danzas patrimoniales en la Av. de los Shyris.",
                        Aforo = 8000,
                        FechaInicio = DateTime.Now.AddDays(-2).Date.AddHours(10),
                        FechaFin = DateTime.Now.AddDays(-2).Date.AddHours(15),
                        Precio = 0.00m,
                        ImagenUrl = "https://images.unsplash.com/photo-1533174072545-7a4b6ad7a6c3?w=800",
                        Vibra = "Tradicional",
                        Direccion = "Av. de los Shyris y Naciones Unidas, Tribuna Norte",
                        ParroquiaId = parroquiaInaquito.Id,
                        SubcategoriaId = subcatDesfiles.Id,
                        OrganizadorId = orgMunicipio.Id,
                        Estado = EstadoEvento.Concluido,
                        FechaCreacion = DateTime.Now.AddDays(-15)
                    },
                    new EventoCultural
                    {
                        Titulo = "Noche de Plazas y Concierto de Fiestas de Quito — Casa de la Cultura",
                        Descripcion = "Velada musical en la Casa de la Cultura Ecuatoriana con tríos, pasillos, bandas de pueblo y artistas invitados en homenaje a las Fiestas de Quito.",
                        Aforo = 4500,
                        FechaInicio = DateTime.Now.AddDays(-3).Date.AddHours(18),
                        FechaFin = DateTime.Now.AddDays(-3).Date.AddHours(23),
                        Precio = 0.00m,
                        ImagenUrl = "https://images.unsplash.com/photo-1501281668745-f7f57925c3b4?w=800",
                        Vibra = "Tradicional",
                        Direccion = "Av. 6 de Diciembre y Patria, Ágora Casa de la Cultura",
                        ParroquiaId = parroquiaMariscal.Id,
                        SubcategoriaId = subcatBandas.Id,
                        OrganizadorId = orgMunicipio.Id,
                        Estado = EstadoEvento.Concluido,
                        FechaCreacion = DateTime.Now.AddDays(-18)
                    },
                    new EventoCultural
                    {
                        Titulo = "Quitofest — Edición Especial Fiestas de Quito",
                        Descripcion = "Festival internacional de música independiente que reunió a bandas ecuatorianas y latinoamericanas durante las festividades capitalinas.",
                        Aforo = 6000,
                        FechaInicio = DateTime.Now.AddDays(-4).Date.AddHours(14),
                        FechaFin = DateTime.Now.AddDays(-4).Date.AddHours(22),
                        Precio = 0.00m,
                        ImagenUrl = "https://images.unsplash.com/photo-1459749411175-04bf5292ceea?w=800",
                        Vibra = "Juvenil",
                        Direccion = "Parque Bicentenario, Explanada Principal",
                        ParroquiaId = parroquiaInaquito.Id,
                        SubcategoriaId = subcatRock.Id,
                        OrganizadorId = orgMunicipio.Id,
                        Estado = EstadoEvento.Concluido,
                        FechaCreacion = DateTime.Now.AddDays(-20)
                    },
                    new EventoCultural
                    {
                        Titulo = "Campeonato de Cuarenta y Canelazos en La Ronda — Cierre Fiestas de Quito",
                        Descripcion = "Cierre tradicional de las Fiestas de Quito con torneo barrial de 40, canelazos, empanadas de viento y serenata con guitarras en la histórica calle La Ronda.",
                        Aforo = 350,
                        FechaInicio = DateTime.Now.AddDays(-1).Date.AddHours(17),
                        FechaFin = DateTime.Now.AddDays(-1).Date.AddHours(22),
                        Precio = 0.00m,
                        ImagenUrl = "https://images.unsplash.com/photo-1519671482749-fd09be7ccebf?w=800",
                        Vibra = "Bohemio",
                        Direccion = "Calle Juan de Dios Morales — La Ronda",
                        ParroquiaId = parroquiaCentro.Id,
                        SubcategoriaId = subcatHuecas.Id,
                        OrganizadorId = orgSanMarcos.Id,
                        Estado = EstadoEvento.Concluido,
                        FechaCreacion = DateTime.Now.AddDays(-12)
                    }
                };

                context.Eventos.AddRange(eventos);
                context.SaveChanges();
            }

            // 6. SEED SOCIAL GRAPH: SQUADS, AMISTADES & CHECK-INS (Core 1 & Core 2)
            if (!context.Squads.Any())
            {
                var usuario1 = context.Users.First(u => u.Username == "usuario");
                var amigo = context.Users.First(u => u.Username == "amigo");
                var ana = context.Users.First(u => u.Username == "ana");

                // Amistad con peso de afinidad inicial
                var amistad = new Amistad
                {
                    UsuarioSolicitanteId = usuario1.Id,
                    UsuarioReceptorId = amigo.Id,
                    Estado = "Aceptada",
                    PesoAfinidad = 12.5,
                    FechaCreacion = DateTime.Now.AddMonths(-2),
                    UltimaInteraccion = DateTime.Now.AddDays(-1)
                };
                context.Amistades.AddRange(amistad, new Amistad
                {
                    UsuarioSolicitanteId = usuario1.Id,
                    UsuarioReceptorId = ana.Id,
                    Estado = "Aceptada",
                    PesoAfinidad = 4.0,
                    FechaCreacion = DateTime.Now.AddMonths(-1),
                    UltimaInteraccion = DateTime.Now.AddDays(-6)
                });
                context.SaveChanges();

                // Squad
                var squad = new Squad
                {
                    Nombre = "Los Quiteñitos de la Cultura",
                    Descripcion = "Grupo de amigos apasionados por la agenda nocturna y patrimonial de Quito.",
                    CreadorId = usuario1.Id,
                    FechaCreacion = DateTime.Now.AddMonths(-1)
                };
                context.Squads.Add(squad);
                context.SaveChanges();

                var miembro1 = new SquadMiembro { SquadId = squad.Id, UserId = usuario1.Id, RolEnSquad = "Lider" };
                var miembro2 = new SquadMiembro { SquadId = squad.Id, UserId = amigo.Id, RolEnSquad = "Miembro" };
                context.SquadMiembros.AddRange(miembro1, miembro2);
                context.SaveChanges();

                // Check-Ins iniciales (Junction table Core 1)
                var eventoPublicado = context.Eventos.First(e => e.Estado == EstadoEvento.Publicado);

                var checkIn1 = new CheckIn
                {
                    UserId = usuario1.Id,
                    EventoId = eventoPublicado.Id,
                    SquadId = squad.Id,
                    FechaHoraCheckIn = DateTime.Now.AddDays(-1),
                    CalificacionVibe = 5,
                    Comentario = "Vamos con todo el squad a la Plaza de San Francisco.",
                    CodigoQr = $"QV-{eventoPublicado.Id:D4}-{usuario1.Id:D4}-SEREN001",
                    EstadoRegistro = "Confirmado"
                };

                var checkIn2 = new CheckIn
                {
                    UserId = amigo.Id,
                    EventoId = eventoPublicado.Id,
                    SquadId = squad.Id,
                    FechaHoraCheckIn = DateTime.Now.AddDays(-1),
                    CalificacionVibe = 5,
                    Comentario = "Confirmada mi asistencia con el grupo.",
                    CodigoQr = $"QV-{eventoPublicado.Id:D4}-{amigo.Id:D4}-SEREN002",
                    EstadoRegistro = "Confirmado"
                };

                context.CheckIns.AddRange(checkIn1, checkIn2);

                // Escenario de demostración de los Cores 1 y 2:
                //  - 'usuario' ya está registrado en la Gala con su squad (para que 'amigo' coincida al registrarse).
                //  - 'ana' (amiga de 'usuario') está registrada en la Noche de Museos, que se le recomienda a 'usuario'.
                var gala = context.Eventos.First(e => e.Titulo.StartsWith("Gala"));
                var museos = context.Eventos.First(e => e.Titulo.StartsWith("Noche de Museos"));
                context.CheckIns.AddRange(
                    new CheckIn
                    {
                        UserId = usuario1.Id,
                        EventoId = gala.Id,
                        SquadId = squad.Id,
                        FechaHoraCheckIn = DateTime.Now.AddDays(-2),
                        CalificacionVibe = 4,
                        CodigoQr = $"QV-{gala.Id:D4}-{usuario1.Id:D4}-GALA0001",
                        EstadoRegistro = "Confirmado"
                    },
                    new CheckIn
                    {
                        UserId = ana.Id,
                        EventoId = museos.Id,
                        FechaHoraCheckIn = DateTime.Now.AddDays(-1),
                        CalificacionVibe = 5,
                        Comentario = "Imperdible.",
                        CodigoQr = $"QV-{museos.Id:D4}-{ana.Id:D4}-MUSE0001",
                        EstadoRegistro = "Confirmado"
                    },
                    // Pase QR histórico ya validado en puerta durante las Fiestas de Quito (Casa de la Cultura)
                    new CheckIn
                    {
                        UserId = usuario1.Id,
                        EventoId = context.Eventos.First(e => e.Titulo.Contains("Casa de la Cultura")).Id,
                        FechaHoraCheckIn = DateTime.Now.AddDays(-5),
                        CalificacionVibe = 5,
                        Comentario = "Ingreso rápido con el pase QR en la Casa de la Cultura.",
                        CodigoQr = $"QV-{context.Eventos.First(e => e.Titulo.Contains("Casa de la Cultura")).Id:D4}-{usuario1.Id:D4}-FDQ2026A",
                        EstadoRegistro = "Validado",
                        FechaValidacionQr = DateTime.Now.AddDays(-3).Date.AddHours(18).AddMinutes(14)
                    });
                context.SaveChanges();
            }
        }
    }
}
