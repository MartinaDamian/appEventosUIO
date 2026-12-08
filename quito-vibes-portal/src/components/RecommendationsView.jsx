export default function RecommendationsView({ recomendaciones, loading, onSelectEvento }) {
  if (loading) {
    return <div className="card">Calculando recomendaciones personalizadas...</div>;
  }

  return (
    <div>
      <h2 className="section-title" style={{ marginBottom: '0.25rem' }}>Recomendado para ti</h2>
      <p style={{ color: 'var(--slate-suave)', margin: '0 0 0.9rem', fontSize: '0.82rem' }}>
        Sugerencias personalizadas según los eventos en los que se registran tus amigos, los gustos de tus squads y el interés en la cartelera.
      </p>

      {recomendaciones.length === 0 ? (
        <div className="empty-state">
          Aún no hay nuevos eventos pendientes por recomendarte. Explora la cartelera y regístrate antes de que comiencen.
        </div>
      ) : (
        <div className="events-grid">
          {recomendaciones.map(({ evento, puntaje, motivos }) => (
            <article key={evento.id} className="event-card">
              <div className="event-thumb">
                {evento.imagenUrl && <img src={evento.imagenUrl} alt={evento.titulo} />}
                <div className="event-thumb-badges">
                  <span className="badge badge-red">Afinidad: {puntaje}</span>
                  <span className="badge badge-blue">{evento.subcategoria}</span>
                </div>
              </div>

              <div className="event-body">
                <h3 className="event-title">{evento.titulo}</h3>
                <div className="event-meta">
                  <span>{evento.parroquia}, {evento.canton}</span>
                  <span>
                    {new Date(evento.fechaInicio).toLocaleString('es-EC', {
                      day: '2-digit',
                      month: 'short',
                      hour: '2-digit',
                      minute: '2-digit'
                    })}
                  </span>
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
                  <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                    <span className={`badge ${evento.esGratuito ? 'badge-green' : 'badge-info'}`}>
                      {evento.esGratuito ? 'Gratuito' : `$${evento.precio.toFixed(2)} USD`}
                    </span>
                    <span style={{ fontSize: '0.76rem', color: 'var(--slate-suave)' }}>
                      Cupos: {Math.max(0, evento.aforo - evento.totalCheckIns)}
                    </span>
                  </div>
                  <button type="button" className="btn btn-primary btn-full" onClick={() => onSelectEvento(evento.id)}>
                    Ver detalle y reservar QR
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
