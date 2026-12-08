import { useCallback, useEffect, useState } from 'react';
import { api, clearSession, getApiBase, getStoredSession, saveSession } from './services/api';
import LoginModal from './components/LoginModal';
import EventDetailModal from './components/EventDetailModal';
import RecommendationsView from './components/RecommendationsView';
import SocialGraphView from './components/SocialGraphView';

export default function App() {
  const [tab, setTab] = useState('explorar');
  const [session, setSession] = useState(() => getStoredSession());
  const [showLogin, setShowLogin] = useState(false);
  const [selectedEventoId, setSelectedEventoId] = useState(null);

  // Cartelera y filtros en cascada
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

  // Datos sociales (Cores 1 y 2)
  const [recomendaciones, setRecomendaciones] = useState([]);
  const [grafo, setGrafo] = useState(null);
  const [misCheckIns, setMisCheckIns] = useState([]);
  const [loadingSocial, setLoadingSocial] = useState(false);

  // Catálogos iniciales
  useEffect(() => {
    Promise.all([api.getCategorias(), api.getProvincias()])
      .then(([cats, provs]) => {
        setCategorias(cats);
        setProvincias(provs);
      })
      .catch(() => {});
  }, []);

  // Cascada: Provincia -> Cantón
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

  // Cascada: Cantón -> Parroquia
  useEffect(() => {
    setParroquiaId('');
    if (!cantonId) {
      setParroquias([]);
      return;
    }
    api.getParroquias(cantonId).then(setParroquias).catch(() => setParroquias([]));
  }, [cantonId]);

  // Cargar eventos públicos
  const cargarEventos = useCallback(async () => {
    setLoadingEventos(true);
    setApiError('');
    try {
      const data = await api.getEventos({ search, categoriaId, parroquiaId, pagina, tamano: 9 });
      setEventosData(data);
    } catch (err) {
      setApiError(`No se pudo conectar con la API (${getApiBase()}): ${err.message}`);
    } finally {
      setLoadingEventos(false);
    }
  }, [search, categoriaId, parroquiaId, pagina]);

  useEffect(() => {
    cargarEventos();
  }, [cargarEventos]);

  // Cargar datos sociales cuando hay sesión JWT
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

  return (
    <>
      <div className="top-stripe" />

      <header className="navbar">
        <div className="navbar-inner">
          <div className="brand" onClick={() => setTab('explorar')}>
            <span>A la Vuelta · Quito Vibes</span>
            <span className="brand-pill">Portal Ciudadano</span>
          </div>

          <nav className="nav-tabs">
            <button type="button" className={`nav-btn ${tab === 'explorar' ? 'active' : ''}`} onClick={() => setTab('explorar')}>
              Cartelera
            </button>
            <button type="button" className={`nav-btn ${tab === 'recomendaciones' ? 'active' : ''}`} onClick={() => abrirTabPrivada('recomendaciones')}>
              Para ti (Core 1)
            </button>
            <button type="button" className={`nav-btn ${tab === 'grafo' ? 'active' : ''}`} onClick={() => abrirTabPrivada('grafo')}>
              Mi Grafo Social (Core 2)
            </button>
          </nav>

          <div className="nav-user">
            {session ? (
              <>
                <span className="user-chip">{session.usuario.nombreCompleto}</span>
                <button type="button" className="btn btn-ghost-light" onClick={handleLogout}>
                  Salir
                </button>
              </>
            ) : (
              <button type="button" className="btn btn-primary" onClick={() => setShowLogin(true)}>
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
                Portal ciudadano desarrollado en React que consume la API REST JSON de ASP.NET Core 9:
                predicción de aforo (Core 3), check-in con tu Squad, recomendaciones colaborativas (Core 1) y
                grafo social ponderado (Core 2).
              </p>
            </section>

            {/* Filtros con cascada geográfica */}
            <section className="filters-card">
              <div className="filters-grid">
                <div className="field">
                  <label>Buscar evento</label>
                  <input
                    className="input"
                    placeholder="Título, organizador o palabra clave..."
                    value={search}
                    onChange={(e) => {
                      setSearch(e.target.value);
                      setPagina(1);
                    }}
                  />
                </div>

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
                  <button type="button" className="btn btn-outline" style={{ width: '100%', justifyContent: 'center' }} onClick={limpiarFiltros}>
                    Limpiar filtros
                  </button>
                </div>
              </div>
            </section>

            {apiError && <div className="alert alert-error">{apiError}</div>}

            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '0.9rem' }}>
              <h2 className="section-title" style={{ margin: 0 }}>
                Eventos publicados ({eventosData.total})
              </h2>
              <span style={{ fontSize: '0.82rem', color: 'var(--slate-suave)' }}>
                API: <code>{getApiBase()}/api/v1/eventos</code>
              </span>
            </div>

            {loadingEventos ? (
              <div className="card">Cargando cartelera cultural...</div>
            ) : eventosData.items.length === 0 ? (
              <div className="empty-state">No hay eventos publicados que coincidan con los filtros seleccionados.</div>
            ) : (
              <>
                <div className="events-grid">
                  {eventosData.items.map((ev) => (
                    <article key={ev.id} className="event-card">
                      <div className="event-thumb">
                        {ev.imagenUrl && <img src={ev.imagenUrl} alt={ev.titulo} />}
                        <div className="event-thumb-badges">
                          <span className="badge badge-blue">{ev.categoriaPrincipal}</span>
                          <span className="badge badge-red">{ev.vibra}</span>
                        </div>
                      </div>

                      <div className="event-body">
                        <h3 className="event-title">{ev.titulo}</h3>
                        <div className="event-meta">
                          <span>{ev.parroquia}, {ev.canton}</span>
                          <span>
                            {new Date(ev.fechaInicio).toLocaleString('es-EC', {
                              day: '2-digit',
                              month: 'short',
                              hour: '2-digit',
                              minute: '2-digit'
                            })}
                          </span>
                          <span>Aforo: {ev.aforo} · Check-ins: {ev.totalCheckIns}</span>
                        </div>
                        <p className="event-desc">{ev.descripcionCorta}</p>

                        <div className="event-footer">
                          <span className={`badge ${ev.esGratuito ? 'badge-green' : 'badge-info'}`}>
                            {ev.esGratuito ? 'Gratuito' : `$${ev.precio.toFixed(2)} USD`}
                          </span>
                          <button type="button" className="btn btn-secondary" onClick={() => setSelectedEventoId(ev.id)}>
                            Ver detalle
                          </button>
                        </div>
                      </div>
                    </article>
                  ))}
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

        {tab === 'recomendaciones' && (
          <RecommendationsView
            recomendaciones={recomendaciones}
            loading={loadingSocial}
            onSelectEvento={setSelectedEventoId}
          />
        )}

        {tab === 'grafo' && (
          <SocialGraphView
            grafo={grafo}
            checkIns={misCheckIns}
            loading={loadingSocial}
            onSelectEvento={setSelectedEventoId}
          />
        )}
      </main>

      <footer className="footer">
        Municipio del Distrito Metropolitano de Quito · Portal Ciudadano Quito Vibes (React + Vite) ·{' '}
        <a href={`${getApiBase()}/swagger`} target="_blank" rel="noreferrer">Documentación API Swagger</a> ·{' '}
        <a href={getApiBase()} target="_blank" rel="noreferrer">Panel Administrativo MVC</a>
      </footer>

      {showLogin && <LoginModal onClose={() => setShowLogin(false)} onSuccess={handleLoginSuccess} />}

      {selectedEventoId && (
        <EventDetailModal
          eventoId={selectedEventoId}
          session={session}
          squads={grafo?.squads || []}
          onClose={() => setSelectedEventoId(null)}
          onRequireLogin={() => setShowLogin(true)}
          onCheckInDone={() => {
            cargarEventos();
            cargarSocial();
          }}
        />
      )}
    </>
  );
}
