import { useCallback, useEffect, useState } from 'react';
import { api, clearSession, getApiBase, getStoredSession, saveSession } from './services/api';
import LoginModal from './components/LoginModal';
import EventDetailModal from './components/EventDetailModal';
import RecommendationsView from './components/RecommendationsView';
import MyPassesView from './components/MyPassesView';
import SocialGraphView from './components/SocialGraphView';
import TopEventsView from './components/TopEventsView';

function IconTrophy() {
  return (
    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.1" strokeLinecap="round" strokeLinejoin="round">
      <path d="M8 21h8" />
      <path d="M12 17v4" />
      <path d="M7 4h10v5a5 5 0 0 1-10 0V4z" />
      <path d="M7 6H4a2 2 0 0 0 0 4h3" />
      <path d="M17 6h3a2 2 0 0 1 0 4h-3" />
    </svg>
  );
}

function IconCalendar() {
  return (
    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.1" strokeLinecap="round" strokeLinejoin="round">
      <rect x="3" y="4" width="18" height="18" rx="2" />
      <line x1="16" y1="2" x2="16" y2="6" />
      <line x1="8" y1="2" x2="8" y2="6" />
      <line x1="3" y1="10" x2="21" y2="10" />
    </svg>
  );
}

function IconSparkles() {
  return (
    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.1" strokeLinecap="round" strokeLinejoin="round">
      <path d="M12 3l1.9 5.2L19 10l-5.1 1.8L12 17l-1.9-5.2L5 10l5.1-1.8L12 3z" />
    </svg>
  );
}

function IconQr() {
  return (
    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.1" strokeLinecap="round" strokeLinejoin="round">
      <rect x="3" y="3" width="7" height="7" rx="1" />
      <rect x="14" y="3" width="7" height="7" rx="1" />
      <rect x="3" y="14" width="7" height="7" rx="1" />
      <path d="M14 14h3v3h-3zM19 19h2v2h-2zM14 19h3v2h-3zM19 14h2v3h-2z" />
    </svg>
  );
}

function IconUsers() {
  return (
    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.1" strokeLinecap="round" strokeLinejoin="round">
      <path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2" />
      <circle cx="9" cy="7" r="4" />
      <path d="M23 21v-2a4 4 0 0 0-3-3.87" />
      <path d="M16 3.13a4 4 0 0 1 0 7.75" />
    </svg>
  );
}

export default function App() {
  const [tab, setTab] = useState('explorar');
  const [modoCartelera, setModoCartelera] = useState('proximos'); // 'proximos' | 'concluidos'
  const [mobileFiltersOpen, setMobileFiltersOpen] = useState(false);

  const [session, setSession] = useState(() => getStoredSession());
  const [showLogin, setShowLogin] = useState(false);
  const [selectedEventoId, setSelectedEventoId] = useState(null);

  // Cartelera y filtros
  const [eventosData, setEventosData] = useState({ items: [], total: 0, pagina: 1, totalPaginas: 1 });
  const [loadingEventos, setLoadingEventos] = useState(true);
  const [apiError, setApiError] = useState('');

  const [search, setSearch] = useState('');
  const [categoriaId, setCategoriaId] = useState('');
  const [provinciaId, setProvinciaId] = useState('');
  const [cantonId, setCantonId] = useState('');
  const [parroquiaId, setParroquiaId] = useState('');
  const [pagina, setPagina] = useState(1);

  const [categorias, setCategorias] = useState([]);
  const [provincias, setProvincias] = useState([]);
  const [cantones, setCantones] = useState([]);
  const [parroquias, setParroquias] = useState([]);

  // Datos sociales y pases QR
  const [recomendaciones, setRecomendaciones] = useState([]);
  const [grafo, setGrafo] = useState(null);
  const [misCheckIns, setMisCheckIns] = useState([]);
  const [loadingSocial, setLoadingSocial] = useState(false);

  // Top Eventos con asistentes
  const [topEventos, setTopEventos] = useState([]);
  const [estadoTop, setEstadoTop] = useState('');
  const [loadingTop, setLoadingTop] = useState(false);

  useEffect(() => {
    Promise.all([api.getCategorias(), api.getProvincias()])
      .then(([cats, provs]) => {
        setCategorias(cats);
        setProvincias(provs);
      })
      .catch(() => {});
  }, []);

  useEffect(() => {
    setCantonId('');
    setParroquiaId('');
    setParroquias([]);
    if (!provinciaId) {
      setCantones([]);
      return;
    }
    api.getCantones(provinciaId).then(setCantones).catch(() => setCantones([]));
  }, [provinciaId]);

  useEffect(() => {
    setParroquiaId('');
    if (!cantonId) {
      setParroquias([]);
      return;
    }
    api.getParroquias(cantonId).then(setParroquias).catch(() => setParroquias([]));
  }, [cantonId]);

  const cargarEventos = useCallback(async () => {
    setLoadingEventos(true);
    setApiError('');
    try {
      const data = await api.getEventos({
        search,
        categoriaId,
        parroquiaId,
        estado: modoCartelera === 'concluidos' ? 'Concluido' : '',
        pagina,
        tamano: 9
      });
      setEventosData(data);
    } catch (err) {
      setApiError(`No se pudo conectar con la API (${getApiBase()}): ${err.message}`);
    } finally {
      setLoadingEventos(false);
    }
  }, [search, categoriaId, parroquiaId, modoCartelera, pagina]);

  useEffect(() => {
    cargarEventos();
  }, [cargarEventos]);

  const cargarTopEventos = useCallback(async () => {
    setLoadingTop(true);
    try {
      const data = await api.getTopEventos({ limite: 10, estado: estadoTop });
      setTopEventos(data);
    } catch {
      setTopEventos([]);
    } finally {
      setLoadingTop(false);
    }
  }, [estadoTop]);

  useEffect(() => {
    cargarTopEventos();
  }, [cargarTopEventos]);

  const cargarSocial = useCallback(async () => {
    if (!session) {
      setRecomendaciones([]);
      setGrafo(null);
      setMisCheckIns([]);
      return;
    }
    setLoadingSocial(true);
    try {
      const [recs, g, chks] = await Promise.all([
        api.getRecomendaciones(6),
        api.getGrafo(),
        api.getMisCheckIns()
      ]);
      setRecomendaciones(recs);
      setGrafo(g);
      setMisCheckIns(chks);
    } catch (err) {
      if (err.status === 401) {
        clearSession();
        setSession(null);
      }
    } finally {
      setLoadingSocial(false);
    }
  }, [session]);

  useEffect(() => {
    cargarSocial();
  }, [cargarSocial]);

  function handleLoginSuccess(data) {
    saveSession(data);
    setSession({ token: data.token, usuario: data.usuario });
    setShowLogin(false);
  }

  function handleLogout() {
    clearSession();
    setSession(null);
    setTab('explorar');
  }

  function limpiarFiltros() {
    setSearch('');
    setCategoriaId('');
    setProvinciaId('');
    setCantonId('');
    setParroquiaId('');
    setPagina(1);
  }

  function abrirTabPrivada(destino) {
    if (!session) {
      setShowLogin(true);
      return;
    }
    setTab(destino);
  }

  const pasesActivosCount = misCheckIns.filter((c) => c.estadoRegistro !== 'Validado').length;
  const filtrosActivos = [categoriaId, provinciaId, cantonId, parroquiaId].filter(Boolean).length;

  return (
    <>
      <div className="top-stripe" />

      <header className="navbar">
        <div className="navbar-inner">
          <div className="brand" onClick={() => setTab('explorar')}>
            <span>A la Vuelta · Quito Vibes</span>
            <span className="brand-pill">Portal Ciudadano</span>
          </div>

          <nav className="nav-tabs" aria-label="Navegación principal">
            <button type="button" className={`nav-btn ${tab === 'explorar' ? 'active' : ''}`} onClick={() => setTab('explorar')}>
              Cartelera
            </button>
            <button type="button" className={`nav-btn ${tab === 'top' ? 'active' : ''}`} onClick={() => setTab('top')}>
              Top Eventos
            </button>
            <button type="button" className={`nav-btn ${tab === 'recomendaciones' ? 'active' : ''}`} onClick={() => abrirTabPrivada('recomendaciones')}>
              Para ti
            </button>
            <button type="button" className={`nav-btn ${tab === 'pases' ? 'active' : ''}`} onClick={() => abrirTabPrivada('pases')}>
              Mis Pases QR
              {pasesActivosCount > 0 && <span className="nav-pill-count">{pasesActivosCount}</span>}
            </button>
            <button type="button" className={`nav-btn ${tab === 'grafo' ? 'active' : ''}`} onClick={() => abrirTabPrivada('grafo')}>
              Mi Red
            </button>
          </nav>

          <div className="nav-user">
            {session ? (
              <>
                <span className="user-chip">{session.usuario.nombreCompleto}</span>
                <button type="button" className="btn btn-ghost-light btn-sm" onClick={handleLogout}>
                  Salir
                </button>
              </>
            ) : (
              <button type="button" className="btn btn-primary btn-sm" onClick={() => setShowLogin(true)}>
                Iniciar sesión
              </button>
            )}
          </div>
        </div>
      </header>

      <main className="container">
        {tab === 'explorar' && (
          <>
            <section className="hero">
              <span className="hero-tag">Agenda Cultural · Distrito Metropolitano de Quito</span>
              <h1>Descubre qué pasa a la vuelta en Quito</h1>
              <p>
                Explora la agenda cultural de Quito, reserva tu cupo antes de que inicie cada evento para recibir tu pase
                QR verificable, o revive los eventos recientes de las Fiestas de Quito.
              </p>
            </section>

            {/* Switcher Próximos vs Concluidos Fiestas de Quito */}
            <div className="segmented-control" role="tablist" aria-label="Tipo de cartelera">
              <button
                type="button"
                role="tab"
                aria-selected={modoCartelera === 'proximos'}
                className={`seg-btn ${modoCartelera === 'proximos' ? 'active' : ''}`}
                onClick={() => {
                  setModoCartelera('proximos');
                  setPagina(1);
                }}
              >
                Próximos eventos
              </button>
              <button
                type="button"
                role="tab"
                aria-selected={modoCartelera === 'concluidos'}
                className={`seg-btn ${modoCartelera === 'concluidos' ? 'active' : ''}`}
                onClick={() => {
                  setModoCartelera('concluidos');
                  setPagina(1);
                }}
              >
                Fiestas de Quito (Concluidos)
              </button>
            </div>

            {/* Filtros responsivos: barra horizontal en PC, colapsable en celular */}
            <section className="filters-card">
              <div className="field">
                <label>Buscar evento</label>
                <input
                  className="input"
                  type="search"
                  placeholder={
                    modoCartelera === 'concluidos'
                      ? 'Buscar en eventos concluidos de Fiestas de Quito...'
                      : 'Título, organizador o lugar...'
                  }
                  value={search}
                  onChange={(e) => {
                    setSearch(e.target.value);
                    setPagina(1);
                  }}
                />
              </div>

              <button
                type="button"
                className="btn btn-outline mobile-filter-toggle"
                onClick={() => setMobileFiltersOpen((v) => !v)}
              >
                <span>Filtros por categoría y ubicación{filtrosActivos ? ` (${filtrosActivos})` : ''}</span>
                <span>{mobileFiltersOpen ? '▲' : '▼'}</span>
              </button>

              <div className={`filters-grid filters-collapsible ${mobileFiltersOpen ? 'open' : ''}`} style={{ marginTop: '0.75rem' }}>
                <div className="field">
                  <label>Categoría</label>
                  <select
                    className="select"
                    value={categoriaId}
                    onChange={(e) => {
                      setCategoriaId(e.target.value);
                      setPagina(1);
                    }}
                  >
                    <option value="">Todas las categorías</option>
                    {categorias.map((c) => (
                      <option key={c.id} value={c.id}>{c.nombre}</option>
                    ))}
                  </select>
                </div>

                <div className="field">
                  <label>Provincia</label>
                  <select className="select" value={provinciaId} onChange={(e) => setProvinciaId(e.target.value)}>
                    <option value="">Todas</option>
                    {provincias.map((p) => (
                      <option key={p.id} value={p.id}>{p.nombre}</option>
                    ))}
                  </select>
                </div>

                <div className="field">
                  <label>Cantón</label>
                  <select className="select" value={cantonId} onChange={(e) => setCantonId(e.target.value)} disabled={!provinciaId}>
                    <option value="">Todos</option>
                    {cantones.map((c) => (
                      <option key={c.id} value={c.id}>{c.nombre}</option>
                    ))}
                  </select>
                </div>

                <div className="field">
                  <label>Parroquia</label>
                  <select
                    className="select"
                    value={parroquiaId}
                    onChange={(e) => {
                      setParroquiaId(e.target.value);
                      setPagina(1);
                    }}
                    disabled={!cantonId}
                  >
                    <option value="">Todas</option>
                    {parroquias.map((p) => (
                      <option key={p.id} value={p.id}>{p.nombre}</option>
                    ))}
                  </select>
                </div>

                <div>
                  <button type="button" className="btn btn-outline btn-full" onClick={limpiarFiltros}>
                    Limpiar filtros
                  </button>
                </div>
              </div>
            </section>

            {apiError && <div className="alert alert-error">{apiError}</div>}

            {modoCartelera === 'concluidos' && (
              <div className="alert alert-info">
                <strong>Archivo reciente · Fiestas de Quito:</strong> estos eventos ya concluyeron. El registro previo
                está cerrado, pero puedes consultar su detalle y revisar tus pases QR validados.
              </div>
            )}

            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', flexWrap: 'wrap', gap: '0.5rem', marginBottom: '0.9rem' }}>
              <h2 className="section-title" style={{ margin: 0 }}>
                {modoCartelera === 'concluidos'
                  ? `Eventos concluidos · Fiestas de Quito (${eventosData.total})`
                  : `Próximos eventos (${eventosData.total})`}
              </h2>
              <span style={{ fontSize: '0.84rem', color: 'var(--slate-suave)' }}>
                {modoCartelera === 'concluidos'
                  ? 'Memoria cultural reciente de la ciudad'
                  : 'Regístrate antes del inicio para recibir tu pase QR'}
              </span>
            </div>

            {loadingEventos ? (
              <div className="card">Cargando cartelera cultural...</div>
            ) : eventosData.items.length === 0 ? (
              <div className="empty-state">No hay eventos que coincidan con los filtros seleccionados.</div>
            ) : (
              <>
                <div className="events-grid">
                  {eventosData.items.map((ev) => {
                    const miPase = misCheckIns.find((c) => c.eventoId === ev.id);
                    const esConcluido = ev.estado === 'Concluido';
                    return (
                      <article key={ev.id} className={`event-card ${esConcluido ? 'concluido' : ''}`}>
                        <div className="event-thumb">
                          {ev.imagenUrl && <img src={ev.imagenUrl} alt={ev.titulo} loading="lazy" />}
                          <div className="event-thumb-badges">
                            <span className="badge badge-blue">{ev.categoriaPrincipal}</span>
                            {esConcluido ? (
                              <span className="badge badge-slate">Concluido</span>
                            ) : (
                              <span className="badge badge-red">{ev.vibra}</span>
                            )}
                          </div>
                          {miPase && (
                            <div className="event-thumb-bottom">
                              <span className="badge badge-green">
                                {miPase.estadoRegistro === 'Validado' ? 'QR Validado' : 'Pase QR listo'}
                              </span>
                            </div>
                          )}
                        </div>

                        <div className="event-body">
                          <h3 className="event-title">{ev.titulo}</h3>
                          <div className="event-meta">
                            <span>{ev.parroquia}, {ev.canton}</span>
                            <span>
                              {new Date(ev.fechaInicio).toLocaleString('es-EC', {
                                weekday: 'short',
                                day: '2-digit',
                                month: 'short',
                                year: 'numeric',
                                hour: '2-digit',
                                minute: '2-digit'
                              })}
                            </span>
                            <span>
                              Aforo: {ev.aforo} · {esConcluido ? 'Evento finalizado' : `Registrados: ${ev.totalCheckIns}`}
                            </span>
                          </div>
                          <p className="event-desc">{ev.descripcionCorta}</p>

                          <div className="event-footer">
                            <span className={`badge ${ev.esGratuito ? 'badge-green' : 'badge-info'}`}>
                              {ev.esGratuito ? 'Gratuito' : `$${ev.precio.toFixed(2)} USD`}
                            </span>
                            <button
                              type="button"
                              className={`btn ${miPase ? 'btn-secondary' : esConcluido ? 'btn-outline' : 'btn-primary'}`}
                              onClick={() => setSelectedEventoId(ev.id)}
                            >
                              {miPase
                                ? miPase.estadoRegistro === 'Validado'
                                  ? 'Ver QR validado'
                                  : 'Ver mi QR'
                                : esConcluido
                                ? 'Ver resumen'
                                : 'Registrarse'}
                            </button>
                          </div>
                        </div>
                      </article>
                    );
                  })}
                </div>

                {eventosData.totalPaginas > 1 && (
                  <div style={{ display: 'flex', justifyContent: 'center', gap: '0.5rem', marginTop: '1.5rem' }}>
                    <button type="button" className="btn btn-outline" disabled={pagina <= 1} onClick={() => setPagina((p) => p - 1)}>
                      Anterior
                    </button>
                    <span style={{ alignSelf: 'center', fontSize: '0.9rem' }}>
                      Página {pagina} de {eventosData.totalPaginas}
                    </span>
                    <button
                      type="button"
                      className="btn btn-outline"
                      disabled={pagina >= eventosData.totalPaginas}
                      onClick={() => setPagina((p) => p + 1)}
                    >
                      Siguiente
                    </button>
                  </div>
                )}
              </>
            )}
          </>
        )}

        {tab === 'top' && (
          <TopEventsView
            topEventos={topEventos}
            loading={loadingTop}
            estadoFiltro={estadoTop}
            onChangeEstado={setEstadoTop}
            onSelectEvento={setSelectedEventoId}
          />
        )}

        {tab === 'recomendaciones' && (
          <RecommendationsView
            recomendaciones={recomendaciones}
            loading={loadingSocial}
            onSelectEvento={setSelectedEventoId}
          />
        )}

        {tab === 'pases' && (
          <MyPassesView
            checkIns={misCheckIns}
            asistenteNombre={session?.usuario?.nombreCompleto}
            loading={loadingSocial}
            onSelectEvento={setSelectedEventoId}
            onTicketValidated={() => {
              cargarEventos();
              cargarTopEventos();
              cargarSocial();
            }}
          />
        )}

        {tab === 'grafo' && (
          <SocialGraphView
            grafo={grafo}
            loading={loadingSocial}
            onSelectEvento={setSelectedEventoId}
          />
        )}
      </main>

      <footer className="footer">
        Municipio del Distrito Metropolitano de Quito · Portal Ciudadano Quito Vibes ·{' '}
        <a href={`${getApiBase()}/swagger`} target="_blank" rel="noreferrer">Documentación API Swagger</a> ·{' '}
        <a href={getApiBase()} target="_blank" rel="noreferrer">Panel Administrativo MVC</a>
      </footer>

      {/* Navegación inferior visible automáticamente SOLO en pantallas móviles (<= 768px) */}
      <nav className="bottom-nav" aria-label="Navegación móvil">
        <button
          type="button"
          className={`bottom-tab ${tab === 'explorar' ? 'active' : ''}`}
          onClick={() => setTab('explorar')}
        >
          <IconCalendar />
          <span>Cartelera</span>
        </button>

        <button
          type="button"
          className={`bottom-tab ${tab === 'top' ? 'active' : ''}`}
          onClick={() => setTab('top')}
        >
          <IconTrophy />
          <span>Top</span>
        </button>

        <button
          type="button"
          className={`bottom-tab ${tab === 'recomendaciones' ? 'active' : ''}`}
          onClick={() => abrirTabPrivada('recomendaciones')}
        >
          <IconSparkles />
          <span>Para ti</span>
        </button>

        <button
          type="button"
          className={`bottom-tab ${tab === 'pases' ? 'active' : ''}`}
          onClick={() => abrirTabPrivada('pases')}
        >
          <IconQr />
          <span>Mis QR</span>
          {pasesActivosCount > 0 && <span className="tab-count-badge">{pasesActivosCount}</span>}
        </button>

        <button
          type="button"
          className={`bottom-tab ${tab === 'grafo' ? 'active' : ''}`}
          onClick={() => abrirTabPrivada('grafo')}
        >
          <IconUsers />
          <span>Mi Red</span>
        </button>
      </nav>

      {showLogin && <LoginModal onClose={() => setShowLogin(false)} onSuccess={handleLoginSuccess} />}

      {selectedEventoId && (
        <EventDetailModal
          eventoId={selectedEventoId}
          session={session}
          squads={grafo?.squads || []}
          misCheckIns={misCheckIns}
          onClose={() => setSelectedEventoId(null)}
          onRequireLogin={() => setShowLogin(true)}
          onCheckInDone={() => {
            cargarEventos();
            cargarTopEventos();
            cargarSocial();
          }}
        />
      )}
    </>
  );
}
