import { useState } from 'react';
import { api } from '../services/api';
import QrTicketCard from './QrTicketCard';

export default function MyPassesView({
  checkIns,
  asistenteNombre,
  loading,
  onSelectEvento,
  onTicketValidated
}) {
  const [qrAbiertoId, setQrAbiertoId] = useState(null);
  const [codigoManual, setCodigoManual] = useState('');
  const [validandoManual, setValidandoManual] = useState(false);
  const [resultadoManual, setResultadoManual] = useState(null);

  async function handleValidarCodigoManual(e) {
    e.preventDefault();
    const codigo = codigoManual.trim();
    if (!codigo) return;
    setValidandoManual(true);
    setResultadoManual(null);
    try {
      const res = await api.validarQr(codigo);
      setResultadoManual(res);
      if (res.valido && onTicketValidated) onTicketValidated();
    } catch (err) {
      setResultadoManual({
        valido: false,
        estado: 'Error',
        mensaje: err.message || 'No se pudo validar el código QR.'
      });
    } finally {
      setValidandoManual(false);
    }
  }

  if (loading) {
    return <div className="card">Cargando tus pases QR...</div>;
  }

  const vigentes = checkIns.filter((c) => c.estadoRegistro !== 'Validado');
  const validados = checkIns.filter((c) => c.estadoRegistro === 'Validado');

  function renderLista(lista, tituloVacio) {
    if (lista.length === 0) {
      return <p style={{ color: 'var(--slate-suave)', fontSize: '0.84rem', margin: 0 }}>{tituloVacio}</p>;
    }
    return (
      <div style={{ display: 'flex', flexDirection: 'column', gap: '0.75rem' }}>
        {lista.map((c) => {
          const abierto = qrAbiertoId === c.id;
          const yaValidado = c.estadoRegistro === 'Validado';
          return (
            <div
              key={c.id}
              style={{
                border: '1px solid var(--borde)',
                borderRadius: 14,
                padding: '0.8rem',
                background: '#FFFFFF'
              }}
            >
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', gap: '0.45rem' }}>
                <strong style={{ color: 'var(--azul-quito)', fontSize: '0.92rem' }}>{c.eventoTitulo}</strong>
                <span className={`badge ${yaValidado ? 'badge-green' : 'badge-warning'}`} style={{ flexShrink: 0 }}>
                  {yaValidado ? 'Validado' : 'Listo'}
                </span>
              </div>

              <div style={{ fontSize: '0.78rem', color: 'var(--slate-suave)', marginTop: '0.28rem' }}>
                {new Date(c.fechaInicioEvento || c.fecha).toLocaleString('es-EC', {
                  day: '2-digit',
                  month: 'short',
                  year: 'numeric',
                  hour: '2-digit',
                  minute: '2-digit'
                })}
                {c.lugarEvento ? ` · ${c.lugarEvento}` : ''}
              </div>

              <div style={{ fontSize: '0.76rem', color: '#475569', marginTop: '0.2rem' }}>
                Código: <code>{c.codigoQr}</code>
              </div>

              <div style={{ display: 'grid', gridTemplateColumns: '1fr auto', gap: '0.45rem', marginTop: '0.65rem' }}>
                <button
                  type="button"
                  className={`btn btn-sm ${abierto ? 'btn-secondary' : 'btn-primary'}`}
                  onClick={() => setQrAbiertoId(abierto ? null : c.id)}
                >
                  {abierto ? 'Ocultar pase QR' : 'Abrir pase QR'}
                </button>
                <button type="button" className="btn btn-outline btn-sm" onClick={() => onSelectEvento(c.eventoId)}>
                  Detalle
                </button>
              </div>

              {abierto && (
                <div style={{ marginTop: '0.8rem' }}>
                  <QrTicketCard
                    codigoQr={c.codigoQr}
                    eventoTitulo={c.eventoTitulo}
                    fechaInicio={c.fechaInicioEvento}
                    lugar={c.lugarEvento}
                    asistente={asistenteNombre}
                    squad={c.squad}
                    estadoRegistro={c.estadoRegistro}
                    fechaValidacionQr={c.fechaValidacionQr}
                    onValidated={onTicketValidated}
                  />
                </div>
              )}
            </div>
          );
        })}
      </div>
    );
  }

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: '1rem' }}>
      <div className="card" style={{ borderColor: 'var(--azul-quito)' }}>
        <h2 className="section-title" style={{ marginBottom: '0.25rem' }}>
          Pases activos para ingresar ({vigentes.length})
        </h2>
        <p style={{ color: 'var(--slate-suave)', margin: '0 0 0.8rem', fontSize: '0.82rem' }}>
          Tus QR se generan localmente en tu celular para que carguen siempre al instante, incluso con señal saturada.
        </p>
        {renderLista(vigentes, 'No tienes pases pendientes. Reserva un próximo evento en la cartelera.')}
      </div>

      <div className="card">
        <h3 style={{ margin: '0 0 0.65rem', fontSize: '0.98rem', color: 'var(--azul-quito)' }}>
          Historial validado · Fiestas de Quito ({validados.length})
        </h3>
        {renderLista(validados, 'Aquí aparecerán los pases que ya fueron validados en puerta.')}
      </div>

      <div className="card" style={{ background: '#F8FAFC' }}>
        <h3 style={{ margin: '0 0 0.3rem', fontSize: '0.96rem', color: 'var(--azul-quito)' }}>
          Verificador de QR en puerta
        </h3>
        <p style={{ color: 'var(--slate-suave)', fontSize: '0.8rem', margin: '0 0 0.7rem' }}>
          Prueba cualquier código <code>QV-...</code> para confirmar el acceso o comprobar el bloqueo de reingreso duplicado.
        </p>

        <form onSubmit={handleValidarCodigoManual} style={{ display: 'flex', flexWrap: 'wrap', gap: '0.6rem' }}>
          <input
            className="input"
            style={{ flex: '1 1 260px', fontFamily: 'ui-monospace, monospace' }}
            placeholder="QV-0001-0003-XXXXXXXX"
            value={codigoManual}
            onChange={(e) => setCodigoManual(e.target.value)}
          />
          <button type="submit" className="btn btn-primary" disabled={validandoManual}>
            {validandoManual ? 'Validando...' : 'Validar pase QR'}
          </button>
        </form>

        {resultadoManual && (
          <div
            className={`alert ${
              resultadoManual.valido
                ? 'alert-success'
                : resultadoManual.estado === 'YaValidado'
                ? 'alert-warning'
                : 'alert-error'
            }`}
            style={{ marginTop: '0.75rem', marginBottom: 0, fontSize: '0.82rem' }}
          >
            <strong>{resultadoManual.mensaje}</strong>
            {(resultadoManual.asistente || resultadoManual.eventoTitulo) && (
              <div style={{ marginTop: '0.25rem' }}>
                {resultadoManual.asistente && <>Asistente: <strong>{resultadoManual.asistente}</strong></>}
                {resultadoManual.eventoTitulo && <> · {resultadoManual.eventoTitulo}</>}
              </div>
            )}
          </div>
        )}
      </div>
    </div>
  );
}
