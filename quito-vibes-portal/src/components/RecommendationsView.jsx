export default function RecommendationsView({ recomendaciones, loading, onSelectEvento }) {
  if (loading) {
    return <div className="card">Calculando recomendaciones con filtrado colaborativo...</div>;
  }

  return (
    <div>
      <h2 className="section-title">Core 1 · Recomendado para ti y tu Squad</h2>
      <p style={{ color: 'var(--slate-suave)', marginTop: '-0.5rem', marginBottom: '1.25rem' }}>
        Calculado en el backend con el patrón <strong>Strategy</strong> combinando afinidad con amigos (Core 2),
        subcategorías frecuentadas por tus squads y popularidad de check-ins.
      </p>

      {recomendaciones.length === 0 ? (
        <div className="empty-state">
          Aún no hay nuevos eventos pendientes por recomendarte. Explora la cartelera y haz check-in para entrenar tu perfil.
        </div>
      ) : (
        <div className="events-grid">
          {recomendaciones.map(({ evento, puntaje, motivos }) => (
            <article key={evento.id} className="event-card">
              <div className="event-thumb">
                {evento.imagenUrl && <img src={evento.imagenUrl} alt={evento.titulo} />}
                <div className="event-thumb-badges">
                  <span className="badge badge-red">Puntaje: {puntaje}</span>
                  <span className="badge badge-blue">{evento.subcategoria}</span>
                </div>
              </div>

              <div className="event-body">
                <h3 className="event-title">{evento.titulo}</h3>
                <div className="event-meta">
                  <span>{evento.parroquia}, {evento.canton}</span>
                  <span>{new Date(evento.fechaInicio).toLocaleDateString('es-EC', { day: '2-digit', month: 'short', hour: '2-digit', minute: '2-digit' })}</span>
                </div>

                {motivos.length > 0 ? (
                  <ul className="motivos-list">
                    {motivos.map((m, i) => (
                      <li key={i}>{m}</li>
                    ))}
                  </ul>
                ) : (
                  <p className="event-desc">Evento vigente en la cartelera oficial de Quito.</p>
                )}

                <div className="event-footer">
                  <span className={`badge ${evento.esGratuito ? 'badge-green' : 'badge-info'}`}>
                    {evento.esGratuito ? 'Gratuito' : `$${evento.precio.toFixed(2)}`}
                  </span>
                  <button type="button" className="btn btn-secondary" onClick={() => onSelectEvento(evento.id)}>
                    Ver detalle y check-in
                  </button>
                </div>
              </div>
            </article>
          ))}
        </div>
      )}
    </div>
  );
}
