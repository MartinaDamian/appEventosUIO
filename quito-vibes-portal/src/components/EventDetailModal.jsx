import { useEffect, useState } from 'react';
import { api } from '../services/api';

function formatFecha(iso) {
  return new Date(iso).toLocaleString('es-EC', {
    weekday: 'short',
    day: '2-digit',
    month: 'short',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  });
}

function badgeClaseRiesgo(color) {
  if (color === 'danger') return 'badge-danger';
  if (color === 'warning') return 'badge-warning';
  if (color === 'info') return 'badge-info';
  return 'badge-green';
}

export default function EventDetailModal({ eventoId, session, squads, onClose, onRequireLogin, onCheckInDone }) {
  const [detalle, setDetalle] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  // Formulario de check-in
  const [squadId, setSquadId] = useState('');
  const [calificacion, setCalificacion] = useState(5);
  const [comentario, setComentario] = useState('');
  const [enviando, setEnviando] = useState(false);
  const [checkInError, setCheckInError] = useState('');
  const [checkInOk, setCheckInOk] = useState(null);

  useEffect(() => {
    let alive = true;
    setLoading(true);
    setError('');
    setCheckInError('');
    setCheckInOk(null);

    api
      .getEventoDetalle(eventoId)
      .then((data) => {
        if (alive) setDetalle(data);
      })
      .catch((err) => {
        if (alive) setError(err.message);
      })
      .finally(() => {
        if (alive) setLoading(false);
      });

    return () => {
      alive = false;
    };
  }, [eventoId]);

  async function handleCheckIn(e) {
    e.preventDefault();
    setCheckInError('');
    setEnviando(true);
    try {
      const res = await api.crearCheckIn({
        eventoId,
        squadId: squadId ? Number(squadId) : null,
        calificacionVibe: calificacion,
        comentario: comentario.trim() || null
      });
      setCheckInOk(res);
      // Refrescar detalle para actualizar contador y predicción
      const actualizado = await api.getEventoDetalle(eventoId);
      setDetalle(actualizado);
      onCheckInDone();
    } catch (err) {
      setCheckInError(err.message);
    } finally {
      setEnviando(false);
    }
  }

  return (
    <div className="modal-backdrop" onClick={onClose}>
      <div className="modal-box" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h2>{detalle ? detalle.titulo : 'Detalle del evento cultural'}</h2>
          <button type="button" className="modal-close" onClick={onClose} aria-label="Cerrar">×</button>
        </div>

        <div className="modal-body">
          {loading && <p>Cargando información del evento y predicción probabilística...</p>}
          {error && <div className="alert alert-error">{error}</div>}

          {detalle && (
            <>
              {detalle.imagenUrl && (
                <img
                  src={detalle.imagenUrl}
                  alt={detalle.titulo}
                  style={{ width: '100%', height: 220, objectFit: 'cover', borderRadius: 12, marginBottom: '1rem' }}
                />
              )}

              <div style={{ display: 'flex', flexWrap: 'wrap', gap: '0.45rem', marginBottom: '0.85rem' }}>
                <span className="badge badge-blue">{detalle.categoriaPrincipal}</span>
                <span className="badge badge-red">{detalle.subcategoria}</span>
                <span className="badge badge-slate">Vibra: {detalle.vibra}</span>
                <span className={`badge ${detalle.esGratuito ? 'badge-green' : 'badge-info'}`}>
                  {detalle.esGratuito ? 'Entrada gratuita' : `$${detalle.precio.toFixed(2)} USD`}
                </span>
              </div>

              <p style={{ marginTop: 0, color: '#334155' }}>{detalle.descripcion}</p>

              <div className="two-col" style={{ marginBottom: '1.15rem' }}>
                <div className="card" style={{ padding: '0.9rem' }}>
                  <div style={{ fontSize: '0.78rem', fontWeight: 700, color: 'var(--slate-suave)', textTransform: 'uppercase' }}>
                    Ubicación jerárquica
                  </div>
                  <div style={{ fontWeight: 700, color: 'var(--azul-quito)', marginTop: '0.25rem' }}>
                    {detalle.provincia} › {detalle.canton} › {detalle.parroquia}
                  </div>
                  <div style={{ fontSize: '0.86rem', color: '#475569', marginTop: '0.25rem' }}>
                    {detalle.direccion}
                  </div>
                  <div style={{ fontSize: '0.83rem', color: 'var(--slate-suave)', marginTop: '0.45rem' }}>
                    Organiza: <strong>{detalle.organizador}</strong>
                  </div>
                </div>

                <div className="card" style={{ padding: '0.9rem' }}>
                  <div style={{ fontSize: '0.78rem', fontWeight: 700, color: 'var(--slate-suave)', textTransform: 'uppercase' }}>
                    Horario y aforo
                  </div>
                  <div style={{ fontSize: '0.88rem', marginTop: '0.25rem' }}>
                    <strong>Inicio:</strong> {formatFecha(detalle.fechaInicio)}
                  </div>
                  <div style={{ fontSize: '0.88rem' }}>
                    <strong>Fin:</strong> {formatFecha(detalle.fechaFin)}
                  </div>
                  <div style={{ fontSize: '0.88rem', marginTop: '0.35rem' }}>
                    <strong>Aforo máximo:</strong> {detalle.aforo} personas ·{' '}
                    <strong>Check-ins:</strong> {detalle.totalCheckIns}
                  </div>
                </div>
              </div>

              {/* CORE 3: PREDICCIÓN PROBABILÍSTICA */}
              {detalle.prediccion && (
                <div className="card" style={{ marginBottom: '1.15rem', borderColor: '#CBD5E1', background: '#F8FAFC' }}>
                  <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', flexWrap: 'wrap', gap: '0.5rem' }}>
                    <strong style={{ color: 'var(--azul-quito)' }}>
                      Core 3 · Predicción probabilística de aforo y vibra
                    </strong>
                    <span className={`badge ${badgeClaseRiesgo(detalle.prediccion.colorRiesgo)}`}>
                      {detalle.prediccion.nivelRiesgo}
                    </span>
                  </div>

                  <div style={{ display: 'flex', justifyContent: 'space-between', fontSize: '0.88rem', marginTop: '0.6rem' }}>
                    <span>
                      Ocupación esperada: <strong>{detalle.prediccion.porcentajeOcupacionEstimado}%</strong> (~
                      {detalle.prediccion.asistentesEstimados} asistentes)
                    </span>
                    <span>
                      Compatibilidad vibe: <strong>{detalle.prediccion.vibeMatchScore}%</strong>
                    </span>
                  </div>

                  <div className="progress-track">
                    <div
                      className="progress-fill"
                      style={{ width: `${Math.min(100, detalle.prediccion.porcentajeOcupacionEstimado)}%` }}
                    />
                  </div>

                  <ul className="motivos-list">
                    {detalle.prediccion.factoresAnalizados.map((f, idx) => (
                      <li key={idx}>{f}</li>
                    ))}
                  </ul>
                </div>
              )}

              {/* CORES 1 Y 2: CHECK-IN CON SQUAD */}
              <div className="card" style={{ borderColor: 'var(--azul-quito)' }}>
                <strong style={{ color: 'var(--azul-quito)', display: 'block', marginBottom: '0.5rem' }}>
                  Cores 1 y 2 · Registrar Check-In cultural
                </strong>

                {!session ? (
                  <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', gap: '1rem', flexWrap: 'wrap' }}>
                    <span style={{ fontSize: '0.88rem', color: 'var(--slate)' }}>
                      Inicia sesión para hacer check-in con tu Squad y actualizar tus afinidades en el grafo social.
                    </span>
                    <button type="button" className="btn btn-primary" onClick={onRequireLogin}>
                      Iniciar sesión
                    </button>
                  </div>
                ) : checkInOk ? (
                  <div className="alert alert-success" style={{ marginBottom: 0 }}>
                    <strong>¡Check-in registrado!</strong> Tu asistencia quedó guardada en <code>CheckIns</code>.
                    {checkInOk.coincidencias?.length > 0 ? (
                      <div style={{ marginTop: '0.5rem' }}>
                        <strong>Core 2 · Grafo social actualizado:</strong>
                        <ul className="motivos-list">
                          {checkInOk.coincidencias.map((c) => (
                            <li key={c.usuarioId}>
                              Coincidiste con <strong>{c.nombre}</strong> — su <code>PesoAfinidad</code> subió a{' '}
                              <strong>{c.pesoAfinidad}</strong>.
                            </li>
                          ))}
                        </ul>
                      </div>
                    ) : (
                      <div style={{ marginTop: '0.35rem', fontSize: '0.84rem' }}>
                        Cuando un amigo o miembro de tu squad haga check-in aquí, su afinidad en el grafo aumentará automáticamente.
                      </div>
                    )}
                  </div>
                ) : (
                  <form onSubmit={handleCheckIn}>
                    {checkInError && <div className="alert alert-error">{checkInError}</div>}

                    <div className="two-col" style={{ marginBottom: '0.75rem' }}>
                      <div className="field">
                        <label>Squad (opcional)</label>
                        <select className="select" value={squadId} onChange={(e) => setSquadId(e.target.value)}>
                          <option value="">Asistí por mi cuenta</option>
                          {squads.map((s) => (
                            <option key={s.id} value={s.id}>
                              {s.nombre} ({s.miembros.length} miembros)
                            </option>
                          ))}
                        </select>
                      </div>

                      <div className="field">
                        <label>Calificación de vibra (1 a 5)</label>
                        <div className="stars">
                          {[1, 2, 3, 4, 5].map((n) => (
                            <button
                              key={n}
                              type="button"
                              className={`star-btn ${calificacion >= n ? 'active' : ''}`}
                              onClick={() => setCalificacion(n)}
                            >
                              ★ {n}
                            </button>
                          ))}
                        </div>
                      </div>
                    </div>

                    <div className="field" style={{ marginBottom: '0.85rem' }}>
                      <label>Comentario (opcional)</label>
                      <textarea
                        className="textarea"
                        rows={2}
                        maxLength={300}
                        placeholder="¿Qué tal estuvo el ambiente?"
                        value={comentario}
                        onChange={(e) => setComentario(e.target.value)}
                      />
                    </div>

                    <button type="submit" className="btn btn-primary" disabled={enviando}>
                      {enviando ? 'Guardando check-in...' : 'Confirmar Check-In'}
                    </button>
                  </form>
                )}
              </div>
            </>
          )}
        </div>
      </div>
    </div>
  );
}
