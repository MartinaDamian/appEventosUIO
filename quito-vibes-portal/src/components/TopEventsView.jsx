function formatFecha(iso) {
  return new Date(iso).toLocaleString('es-EC', {
    day: '2-digit',
    month: 'short',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  });
}

export default function TopEventsView({
  topEventos,
  loading,
  estadoFiltro,
  onChangeEstado,
  onSelectEvento
}) {
  const totalAsistentes = topEventos.reduce((acc, ev) => acc + (ev.totalCheckIns || 0), 0);
  const totalValidados = topEventos.reduce((acc, ev) => acc + (ev.totalValidados || 0), 0);
  const lider = topEventos[0];

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: '1rem' }}>
      <section className="hero" style={{ marginBottom: 0 }}>
        <span className="hero-tag">Ranking en vivo · Quito Vibes</span>
        <h1>Top Eventos con Asistentes</h1>
        <p>
          Consulta los eventos culturales más concurridos de Quito, su porcentaje de ocupación y los asistentes registrados en cada uno.
        </p>
      </section>

      {/* Filtros de ranking */}
      <div className="segmented-control" role="tablist" aria-label="Filtrar ranking por estado" style={{ maxWidth: 520, marginBottom: 0 }}>
        <button
          type="button"
          role="tab"
          aria-selected={estadoFiltro === ''}
          className={`seg-btn ${estadoFiltro === '' ? 'active' : ''}`}
          onClick={() => onChangeEstado('')}
        >
          Todos
        </button>
        <button
          type="button"
          role="tab"
          aria-selected={estadoFiltro === 'Publicado'}
          className={`seg-btn ${estadoFiltro === 'Publicado' ? 'active' : ''}`}
          onClick={() => onChangeEstado('Publicado')}
        >
          Próximos
        </button>
        <button
          type="button"
          role="tab"
          aria-selected={estadoFiltro === 'Concluido'}
          className={`seg-btn ${estadoFiltro === 'Concluido' ? 'active' : ''}`}
          onClick={() => onChangeEstado('Concluido')}
        >
          Fiestas de Quito
        </button>
      </div>

      {/* Tarjetas resumen */}
      <div className="top-summary-grid">
        <div className="card top-stat-card">
          <span className="top-stat-label">Eventos en ranking</span>
          <strong className="top-stat-value">{topEventos.length}</strong>
        </div>
        <div className="card top-stat-card">
          <span className="top-stat-label">Asistentes registrados</span>
          <strong className="top-stat-value" style={{ color: 'var(--rojo-alcaldia)' }}>{totalAsistentes}</strong>
        </div>
        <div className="card top-stat-card">
          <span className="top-stat-label">Ingresos QR validados</span>
          <strong className="top-stat-value" style={{ color: 'var(--verde)' }}>{totalValidados}</strong>
        </div>
        <div className="card top-stat-card">
          <span className="top-stat-label">Evento #1 líder</span>
          <strong className="top-stat-leader">{lider ? lider.titulo : 'Sin datos'}</strong>
        </div>
      </div>

      {loading ? (
        <div className="card">Cargando ranking de Top Eventos...</div>
      ) : topEventos.length === 0 ? (
        <div className="empty-state">No hay eventos disponibles para este filtro.</div>
      ) : (
        <div className="top-rank-list">
          {topEventos.map((ev) => {
            const esConcluido = ev.estado === 'Concluido';
            const barWidth = Math.min(100, Math.max(ev.totalCheckIns > 0 ? 4 : 0, ev.porcentajeOcupacion));
            const rankClass =
              ev.posicion === 1 ? 'rank-gold' : ev.posicion === 2 ? 'rank-silver' : ev.posicion === 3 ? 'rank-bronze' : '';

            return (
              <article key={ev.id} className="card top-rank-card">
                <div className="top-rank-head">
                  <div className="top-rank-title-group">
                    <span className={`rank-badge ${rankClass}`}>#{ev.posicion}</span>
                    {ev.imagenUrl && (
                      <img src={ev.imagenUrl} alt={ev.titulo} className="top-rank-thumb" loading="lazy" />
                    )}
                    <div>
                      <div style={{ display: 'flex', flexWrap: 'wrap', gap: '0.35rem', marginBottom: '0.25rem' }}>
                        <span className="badge badge-blue">{ev.categoriaPrincipal}</span>
                        <span className={`badge ${esConcluido ? 'badge-slate' : 'badge-green'}`}>{ev.estado}</span>
                        {ev.promedioVibe != null && (
                          <span className="badge badge-warning">★ {ev.promedioVibe}</span>
                        )}
                      </div>
                      <h3 className="top-rank-title">{ev.titulo}</h3>
                      <div className="top-rank-meta">
                        <span>{ev.parroquia}, {ev.canton}</span>
                        <span>· {formatFecha(ev.fechaInicio)}</span>
                      </div>
                    </div>
                  </div>

                  <button
                    type="button"
                    className={`btn btn-sm ${esConcluido ? 'btn-outline' : 'btn-primary'}`}
                    onClick={() => onSelectEvento(ev.id)}
                  >
                    {esConcluido ? 'Ver resumen' : 'Ver detalle / QR'}
                  </button>
                </div>

                {/* Métricas de asistentes y ocupación */}
                <div className="top-rank-metrics">
                  <div style={{ display: 'flex', justifyContent: 'space-between', fontSize: '0.84rem', flexWrap: 'wrap', gap: '0.4rem' }}>
                    <span>
                      <strong>{ev.totalCheckIns}</strong> {ev.totalCheckIns === 1 ? 'asistente registrado' : 'asistentes registrados'} de <strong>{ev.aforo}</strong> cupos
                    </span>
                    <span style={{ color: 'var(--slate-suave)' }}>
                      Ocupación: <strong>{ev.porcentajeOcupacion}%</strong> · QR validados: <strong>{ev.totalValidados}</strong>
                    </span>
                  </div>
                  <div className="progress-track" style={{ marginTop: '0.35rem', marginBottom: 0 }}>
                    <div className="progress-fill" style={{ width: `${barWidth}%` }} />
                  </div>
                </div>

                {/* Lista de asistentes */}
                <div className="top-attendees-box">
                  <div className="top-attendees-label">
                    Asistentes registrados ({ev.asistentes?.length || 0})
                  </div>
                  {ev.asistentes && ev.asistentes.length > 0 ? (
                    <div className="attendees-chips">
                      {ev.asistentes.map((a, idx) => (
                        <div key={`${ev.id}-${idx}`} className="attendee-chip">
                          <span className="attendee-name">{a.nombre}</span>
                          {a.squad && <span className="badge badge-info">{a.squad}</span>}
                          <span className={`badge ${a.estadoRegistro === 'Validado' ? 'badge-green' : 'badge-warning'}`}>
                            {a.estadoRegistro}
                          </span>
                        </div>
                      ))}
                    </div>
                  ) : (
                    <span style={{ fontSize: '0.82rem', color: 'var(--slate-suave)', fontStyle: 'italic' }}>
                      Aún sin asistentes registrados. ¡Sé el primero en reservar tu pase QR!
                    </span>
                  )}
                </div>
              </article>
            );
          })}
        </div>
      )}
    </div>
  );
}
