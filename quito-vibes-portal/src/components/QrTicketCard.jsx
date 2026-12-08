import { useEffect, useState } from 'react';
import QRCode from 'qrcode';
import { api } from '../services/api';

function formatFecha(iso) {
  if (!iso) return '';
  return new Date(iso).toLocaleString('es-EC', {
    weekday: 'short',
    day: '2-digit',
    month: 'short',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  });
}

export default function QrTicketCard({
  codigoQr,
  eventoTitulo,
  fechaInicio,
  lugar,
  asistente,
  squad,
  estadoRegistro = 'Confirmado',
  fechaValidacionQr = null,
  onValidated
}) {
  const [qrDataUrl, setQrDataUrl] = useState('');
  const [qrSvg, setQrSvg] = useState('');
  const [qrError, setQrError] = useState('');
  const [copiado, setCopiado] = useState(false);
  const [modoEscaneo, setModoEscaneo] = useState(false);

  const [estadoActual, setEstadoActual] = useState(estadoRegistro);
  const [fechaValidacionActual, setFechaValidacionActual] = useState(fechaValidacionQr);
  const [validando, setValidando] = useState(false);
  const [validacionResultado, setValidacionResultado] = useState(null);

  useEffect(() => {
    setEstadoActual(estadoRegistro);
    setFechaValidacionActual(fechaValidacionQr);
  }, [estadoRegistro, fechaValidacionQr, codigoQr]);

  // Generación 100% local con corrección de errores nivel H (30% de recuperación)
  useEffect(() => {
    let alive = true;
    setQrError('');

    if (!codigoQr) {
      setQrDataUrl('');
      setQrSvg('');
      return;
    }

    const opts = {
      width: 300,
      margin: 2,
      errorCorrectionLevel: 'H',
      color: { dark: '#002B49', light: '#FFFFFF' }
    };

    QRCode.toDataURL(codigoQr, opts)
      .then((url) => {
        if (alive) setQrDataUrl(url);
      })
      .catch(async () => {
        try {
          const svg = await QRCode.toString(codigoQr, { ...opts, type: 'svg' });
          if (alive) setQrSvg(svg);
        } catch {
          if (alive) setQrError('Usa el código manual de respaldo para ingresar.');
        }
      });

    return () => {
      alive = false;
    };
  }, [codigoQr]);

  async function copiarCodigo() {
    try {
      await navigator.clipboard.writeText(codigoQr);
      setCopiado(true);
      setTimeout(() => setCopiado(false), 2000);
    } catch {
      // fallback silencioso
    }
  }

  function descargarPng() {
    if (!qrDataUrl) return;
    const link = document.createElement('a');
    link.href = qrDataUrl;
    link.download = `pase-qr-${codigoQr}.png`;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
  }

  async function handleValidarEnPuerta() {
    setValidando(true);
    setValidacionResultado(null);
    try {
      const res = await api.validarQr(codigoQr);
      setValidacionResultado(res);
      if (res.valido) {
        setEstadoActual('Validado');
        setFechaValidacionActual(res.fechaValidacion || new Date().toISOString());
        if (onValidated) onValidated(res);
      }
    } catch (err) {
      setValidacionResultado({
        valido: false,
        estado: 'Error',
        mensaje: err.message || 'No se pudo validar el código QR en este momento.'
      });
    } finally {
      setValidando(false);
    }
  }

  const yaValidado = estadoActual === 'Validado';

  return (
    <>
      <div className="qr-ticket">
        <div className="qr-ticket-header">
          <strong style={{ fontSize: '0.88rem' }}>Pase Digital · Quito Vibes</strong>
          <span className={`badge ${yaValidado ? 'badge-green' : 'badge-warning'}`}>
            {yaValidado ? 'Validado en puerta' : 'Confirmado · Listo'}
          </span>
        </div>

        <div className="qr-ticket-body">
          <div className="qr-visual-box" onClick={() => qrDataUrl && setModoEscaneo(true)} style={{ cursor: qrDataUrl ? 'pointer' : 'default' }}>
            {qrDataUrl ? (
              <img src={qrDataUrl} alt={`Código QR ${codigoQr}`} />
            ) : qrSvg ? (
              <div style={{ width: 210, height: 210 }} dangerouslySetInnerHTML={{ __html: qrSvg }} />
            ) : qrError ? (
              <span style={{ fontSize: '0.82rem', color: 'var(--rojo-alcaldia)' }}>{qrError}</span>
            ) : (
              <span style={{ fontSize: '0.82rem', color: 'var(--slate-suave)' }}>Generando QR...</span>
            )}
            <small style={{ fontSize: '0.72rem', color: 'var(--slate-suave)', marginTop: '0.4rem' }}>
              Haz clic para ampliar en pantalla completa
            </small>
          </div>

          <div className="qr-details">
            <h4 style={{ margin: '0 0 0.4rem', color: 'var(--azul-quito)', fontSize: '0.96rem' }}>
              {eventoTitulo}
            </h4>

            <div style={{ fontSize: '0.82rem', color: '#334155', display: 'flex', flexDirection: 'column', gap: '0.22rem' }}>
              {asistente && (
                <div>
                  <strong>Asistente:</strong> {asistente}
                </div>
              )}
              {fechaInicio && (
                <div>
                  <strong>Inicio:</strong> {formatFecha(fechaInicio)}
                </div>
              )}
              {lugar && (
                <div>
                  <strong>Lugar:</strong> {lugar}
                </div>
              )}
              {squad && (
                <div>
                  <strong>Squad:</strong> {squad}
                </div>
              )}
              {yaValidado && fechaValidacionActual && (
                <div style={{ color: 'var(--verde)', fontWeight: 700 }}>
                  Ingreso validado: {formatFecha(fechaValidacionActual)}
                </div>
              )}
            </div>

            <div style={{ marginTop: '0.65rem', display: 'flex', alignItems: 'center', gap: '0.45rem', flexWrap: 'wrap' }}>
              <span className="qr-code-pill">{codigoQr}</span>
              <button type="button" className="btn btn-outline btn-sm" onClick={copiarCodigo}>
                {copiado ? '¡Copiado!' : 'Copiar'}
              </button>
            </div>

            <div className="qr-actions">
              {qrDataUrl && (
                <button type="button" className="btn btn-secondary btn-sm" onClick={() => setModoEscaneo(true)}>
                  Ampliar QR
                </button>
              )}
              {qrDataUrl && (
                <button type="button" className="btn btn-outline btn-sm" onClick={descargarPng}>
                  Descargar PNG
                </button>
              )}
              <button
                type="button"
                className={`btn btn-sm ${yaValidado ? 'btn-outline' : 'btn-primary'}`}
                disabled={validando}
                onClick={handleValidarEnPuerta}
              >
                {validando ? 'Validando...' : yaValidado ? 'Probar reescaneo' : 'Validar en puerta'}
              </button>
            </div>
          </div>
        </div>

        {validacionResultado && (
          <div style={{ padding: '0 0.95rem 0.95rem' }}>
            <div
              className={`alert ${
                validacionResultado.valido
                  ? 'alert-success'
                  : validacionResultado.estado === 'YaValidado'
                  ? 'alert-warning'
                  : 'alert-error'
              }`}
              style={{ marginBottom: 0, fontSize: '0.82rem' }}
            >
              <strong>
                {validacionResultado.valido
                  ? 'Acceso autorizado: '
                  : validacionResultado.estado === 'YaValidado'
                  ? 'Reingreso bloqueado: '
                  : 'Acceso denegado: '}
              </strong>
              {validacionResultado.mensaje}
            </div>
          </div>
        )}
      </div>

      {modoEscaneo && qrDataUrl && (
        <div className="qr-fullscreen-overlay" role="dialog" aria-label="Modo escaneo de QR en puerta">
          <span className={`badge ${yaValidado ? 'badge-green' : 'badge-blue'}`} style={{ marginBottom: '0.6rem' }}>
            {yaValidado ? 'Pase ya validado' : 'Sube el brillo de tu celular para escanear'}
          </span>
          <h3 style={{ margin: '0 0 0.75rem', color: 'var(--azul-quito)', maxWidth: 340, fontSize: '1.05rem' }}>
            {eventoTitulo}
          </h3>
          <img src={qrDataUrl} alt={`QR ampliado ${codigoQr}`} />
          <div className="qr-code-pill" style={{ marginTop: '0.85rem', fontSize: '0.95rem' }}>
            {codigoQr}
          </div>
          {asistente && (
            <div style={{ fontSize: '0.86rem', color: 'var(--slate)', marginTop: '0.45rem' }}>
              <strong>{asistente}</strong>
              {squad ? ` · ${squad}` : ''}
            </div>
          )}
          <button
            type="button"
            className="btn btn-primary"
            style={{ marginTop: '1.25rem', width: 'min(320px, 100%)' }}
            onClick={() => setModoEscaneo(false)}
          >
            Cerrar pantalla de escaneo
          </button>
        </div>
      )}
    </>
  );
}
