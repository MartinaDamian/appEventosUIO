import { useEffect, useState } from 'react';
import { api } from '../services/api';
import QrTicketCard from './QrTicketCard';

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

export default function EventDetailModal({
  eventoId,
  session,
  squads,
  misCheckIns = [],
  onClose,
  onRequireLogin,
  onCheckInDone
}) {
  const [detalle, setDetalle] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  // Formulario de registro previo al evento
  const [squadId, setSquadId] = useState('');
  const [comentario, setComentario] = useState('');
  const [enviando, setEnviando] = useState(false);
  const [registroError, setRegistroError] = useState('');
  const [registroOk, setRegistroOk] = useState(null);

  useEffect(() => {
    let alive = true;
    setLoading(true);
    setError('');
    setRegistroError('');
    setRegistroOk(null);
    setSquadId('');
    setComentario('');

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

  const registroExistente = session ? misCheckIns.find((c) => c.eventoId === eventoId) : null;
  const cuposDisponibles = detalle ? Math.max(0, detalle.aforo - detalle.totalCheckIns) : 0;
  const eventoConcluido = detalle?.estado === 'Concluido';
  const eventoYaInicio = detalle ? new Date(detalle.fechaInicio) <= new Date() : false;

  async function handleRegistroPrevio(e) {
    e.preventDefault();
    setRegistroError('');
    setEnviando(true);
    try {
      const res = await api.crearCheckIn({
        eventoId,
        squadId: squadId ? Number(squadId) : null,
        calificacionVibe: null,
        comentario: comentario.trim() || null
      });
      setRegistroOk(res);
      const actualizado = await api.getEventoDetalle(eventoId);
      setDetalle(actualizado);
      onCheckInDone();
    } catch (err) {
      setRegistroError(err.message);
    } finally {
      setEnviando(false);
    }
  }

  return (
    <div className="modal-backdrop" onClick={onClose}>
      <div className="modal-box" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <div className="sheet-handle" />
          <div className="modal-header-row">
            <h2>{detalle ? detalle.titulo : 'Detalle del evento cultural'}</h2>
            <button type="button" className="modal-close" onClick={onClose} aria-label="Cerrar">×</button>
          </div>
        </div>

        <div className="modal-body">
          {loading && <p>Cargando información del evento...</p>}
          {error && <div className="alert alert-error">{error}</div>}

          {detalle && (
            <>
              {detalle.imagenUrl && (
                <img
                  src={detalle.imagenUrl}
                  alt={detalle.titulo}
                  style={{ width: '100%', height: 185, objectFit: 'cover', borderRadius: 14, marginBottom: '0.85rem' }}
                />
              )}

              <div style={{ display: 'flex', flexWrap: 'wrap', gap: '0.4rem', marginBottom: '0.75rem' }}>
                {eventoConcluido && <span className="badge badge-slate">Evento concluido</span>}
                <span className="badge badge-blue">{detalle.categoriaPrincipal}</span>
                <span className="badge badge-red">{detalle.subcategoria}</span>
                <span className="badge badge-slate">Vibra: {detalle.vibra}</span>
                <span className={`badge ${detalle.esGratuito ? 'badge-green' : 'badge-info'}`}>
                  {detalle.esGratuito ? 'Gratuito' : `$${detalle.precio.toFixed(2)} USD`}
                </span>
              </div>

              <p style={{ marginTop: 0, fontSize: '0.88rem', color: '#334155' }}>{detalle.descripcion}</p>

              <div className="two-col" style={{ marginBottom: '0.9rem' }}>
                <div className="card" style={{ padding: '0.8rem' }}>
                  <div style={{ fontSize: '0.72rem', fontWeight: 700, color: 'var(--slate-suave)', textTransform: 'uppercase' }}>
                    Ubicación
                  </div>
                  <div style={{ fontWeight: 700, fontSize: '0.88rem', color: 'var(--azul-quito)', marginTop: '0.2rem' }}>
                    {detalle.parroquia} · {detalle.canton}
                  </div>
                  <div style={{ fontSize: '0.82rem', color: '#475569', marginTop: '0.2rem' }}>
                    {detalle.direccion}
                  </div>
                  <div style={{ fontSize: '0.78rem', color: 'var(--slate-suave)', marginTop: '0.35rem' }}>
                    Organiza: <strong>{detalle.organizador}</strong>
                  </div>
                </div>

                <div className="card" style={{ padding: '0.8rem' }}>
                  <div style={{ fontSize: '0.72rem', fontWeight: 700, color: 'var(--slate-suave)', textTransform: 'uppercase' }}>
                    Horario y cupos
                  </div>
                  <div style={{ fontSize: '0.82rem', marginTop: '0.2rem' }}>
                    <strong>Inicio:</strong> {formatFecha(detalle.fechaInicio)}
                  </div>
                  <div style={{ fontSize: '0.82rem' }}>
                    <strong>Fin:</strong> {formatFecha(detalle.fechaFin)}
                  </div>
                  <div style={{ fontSize: '0.82rem', marginTop: '0.3rem' }}>
                    <strong>Aforo:</strong> {detalle.aforo} · <strong>Registrados:</strong> {detalle.totalCheckIns}
                    {!eventoConcluido && (
                      <>
                        {' · '}
                        <strong style={{ color: cuposDisponibles > 0 ? 'var(--verde)' : 'var(--rojo-alcaldia)' }}>
                          Libres: {cuposDisponibles}
                        </strong>
                      </>
                    )}
                  </div>
                </div>
              </div>

              {/* Predicción de aforo y vibra */}
              {detalle.prediccion && !eventoConcluido && (
                <div className="card" style={{ marginBottom: '0.95rem', borderColor: '#CBD5E1', background: '#F8FAFC' }}>
                  <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', flexWrap: 'wrap', gap: '0.4rem' }}>
                    <strong style={{ color: 'var(--azul-quito)', fontSize: '0.88rem' }}>
                      Predicción de aforo y vibra
                    </strong>
                    <span className={`badge ${badgeClaseRiesgo(detalle.prediccion.colorRiesgo)}`}>
                      {detalle.prediccion.nivelRiesgo}
                    </span>
                  </div>

                  <div style={{ display: 'flex', justifyContent: 'space-between', fontSize: '0.8rem', marginTop: '0.5rem', flexWrap: 'wrap', gap: '0.35rem' }}>
                    <span>
                      Ocupación: <strong>{detalle.prediccion.porcentajeOcupacionEstimado}%</strong> (~
                      {detalle.prediccion.asistentesEstimados})
                    </span>
                    <span>
                      Vibe match: <strong>{detalle.prediccion.vibeMatchScore}%</strong>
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

              {/* Registro previo al evento + Pase QR */}
              <div className="card" style={{ borderColor: eventoConcluido ? '#CBD5E1' : 'var(--azul-quito)' }}>
                <strong style={{ color: 'var(--azul-quito)', display: 'block', marginBottom: '0.55rem', fontSize: '0.94rem' }}>
                  {eventoConcluido ? 'Estado del evento y pase QR' : 'Registro previo y pase QR de ingreso'}
                </strong>

                {registroOk ? (
                  <div style={{ display: 'flex', flexDirection: 'column', gap: '0.8rem' }}>
                    <div className="alert alert-success" style={{ marginBottom: 0 }}>
                      <strong>¡Registro confirmado!</strong> Tu cupo quedó reservado. Guarda este QR en tu celular
                      para escanearlo en la puerta del evento.
                      {registroOk.coincidencias?.length > 0 && (
                        <div style={{ marginTop: '0.45rem' }}>
                          <strong>¡Coincides con tus amigos!</strong>
                          <ul className="motivos-list">
                            {registroOk.coincidencias.map((c) => (
                              <li key={c.usuarioId}>
                                <strong>{c.nombre}</strong> también irá — afinidad actualizada a{' '}
                                <strong>{c.pesoAfinidad}</strong>.
                              </li>
                            ))}
                          </ul>
                        </div>
                      )}
                    </div>

                    <QrTicketCard
                      codigoQr={registroOk.codigoQr}
                      eventoTitulo={registroOk.eventoTitulo}
                      fechaInicio={registroOk.fechaInicio}
                      lugar={registroOk.lugar}
                      asistente={registroOk.asistente}
                      squad={registroOk.squad}
                      estadoRegistro={registroOk.estadoRegistro}
                      onValidated={onCheckInDone}
                    />
                  </div>
                ) : registroExistente ? (
                  <div style={{ display: 'flex', flexDirection: 'column', gap: '0.7rem' }}>
                    <div className="alert alert-info" style={{ marginBottom: 0 }}>
                      {eventoConcluido
                        ? 'Asististe a este evento de Fiestas de Quito. Aquí tienes el comprobante de tu pase QR.'
                        : 'Ya tienes tu cupo reservado. Presenta este QR al llegar a la entrada.'}
                    </div>
                    <QrTicketCard
                      codigoQr={registroExistente.codigoQr}
                      eventoTitulo={detalle.titulo}
                      fechaInicio={detalle.fechaInicio}
                      lugar={`${detalle.direccion} · ${detalle.parroquia}`}
                      asistente={session.usuario.nombreCompleto}
                      squad={registroExistente.squad}
                      estadoRegistro={registroExistente.estadoRegistro}
                      fechaValidacionQr={registroExistente.fechaValidacionQr}
                      onValidated={onCheckInDone}
                    />
                  </div>
                ) : eventoConcluido ? (
                  <div className="alert alert-warning" style={{ marginBottom: 0 }}>
                    <strong>Evento concluido · Fiestas de Quito.</strong> Este evento ya finalizó, por lo que el registro
                    previo y la emisión de nuevos pases QR se encuentran cerrados.
                  </div>
                ) : !session ? (
                  <div style={{ display: 'flex', flexDirection: 'column', gap: '0.65rem' }}>
                    <span style={{ fontSize: '0.84rem', color: 'var(--slate)' }}>
                      Inicia sesión para reservar tu cupo antes de que comience el evento y llevar tu pase QR en el celular.
                    </span>
                    <button type="button" className="btn btn-primary btn-full" onClick={onRequireLogin}>
                      Iniciar sesión para registrarme
                    </button>
                  </div>
                ) : eventoYaInicio ? (
                  <div className="alert alert-warning" style={{ marginBottom: 0 }}>
                    El registro previo cerró porque este evento ya comenzó.
                  </div>
                ) : cuposDisponibles <= 0 ? (
                  <div className="alert alert-error" style={{ marginBottom: 0 }}>
                    Aforo completo: ya no quedan cupos disponibles para este evento.
                  </div>
                ) : (
                  <form onSubmit={handleRegistroPrevio}>
                    <div className="alert alert-info" style={{ fontSize: '0.82rem', marginBottom: '0.75rem' }}>
                      Regístrate antes del inicio para asegurar tu ingreso ({cuposDisponibles} cupos libres) y obtener tu QR al instante.
                    </div>

                    {registroError && <div className="alert alert-error">{registroError}</div>}

                    <div className="field" style={{ marginBottom: '0.7rem' }}>
                      <label>¿Vas con tu Squad? (opcional)</label>
                      <select className="select" value={squadId} onChange={(e) => setSquadId(e.target.value)}>
                        <option value="">Asistiré por mi cuenta</option>
                        {squads.map((s) => (
                          <option key={s.id} value={s.id}>
                            {s.nombre} ({s.miembros.length} miembros)
                          </option>
                        ))}
                      </select>
                    </div>

                    <div className="field" style={{ marginBottom: '0.85rem' }}>
                      <label>Nota para tu registro (opcional)</label>
                      <textarea
                        className="textarea"
                        rows={2}
                        maxLength={300}
                        placeholder="Ej. Llegaré 15 minutos antes con mi grupo"
                        value={comentario}
                        onChange={(e) => setComentario(e.target.value)}
                      />
                    </div>

                    <button type="submit" className="btn btn-primary btn-full" disabled={enviando}>
                      {enviando ? 'Confirmando y generando QR...' : 'Confirmar registro y generar pase QR'}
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
