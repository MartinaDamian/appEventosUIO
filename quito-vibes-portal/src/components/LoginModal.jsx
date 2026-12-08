import { useState } from 'react';
import { api } from '../services/api';

const CUENTAS_DEMO = [
  { user: 'usuario', pass: 'quito123', label: 'Juan (Squad)' },
  { user: 'amigo', pass: 'quito123', label: 'Carlos (Amigo)' },
  { user: 'ana', pass: 'quito123', label: 'Ana (Museos)' }
];

export default function LoginModal({ onClose, onSuccess }) {
  const [username, setUsername] = useState('usuario');
  const [password, setPassword] = useState('quito123');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  async function handleSubmit(e) {
    e.preventDefault();
    setError('');
    setLoading(true);
    try {
      const data = await api.login(username, password);
      onSuccess(data);
    } catch (err) {
      setError(err.message || 'No se pudo iniciar sesión.');
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="modal-backdrop" onClick={onClose}>
      <div className="modal-box small" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <div className="sheet-handle" />
          <div className="modal-header-row">
            <h2>Iniciar sesión</h2>
            <button type="button" className="modal-close" onClick={onClose} aria-label="Cerrar">×</button>
          </div>
        </div>

        <div className="modal-body">
          {error && <div className="alert alert-error">{error}</div>}

          <form onSubmit={handleSubmit}>
            <div className="field" style={{ marginBottom: '0.85rem' }}>
              <label>Usuario o correo</label>
              <input
                className="input"
                value={username}
                onChange={(e) => setUsername(e.target.value)}
                required
                autoFocus
              />
            </div>

            <div className="field" style={{ marginBottom: '1rem' }}>
              <label>Contraseña</label>
              <input
                type="password"
                className="input"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                required
              />
            </div>

            <button className="btn btn-primary" style={{ width: '100%', justifyContent: 'center' }} disabled={loading}>
              {loading ? 'Validando credenciales...' : 'Ingresar al Portal Ciudadano'}
            </button>
          </form>

          <div style={{ marginTop: '1.15rem', borderTop: '1px solid var(--borde)', paddingTop: '0.85rem' }}>
            <div style={{ fontSize: '0.8rem', fontWeight: 700, color: 'var(--slate)' }}>
              Cuentas ciudadanas de prueba (clic para rellenar):
            </div>
            <div className="demo-grid">
              {CUENTAS_DEMO.map((c) => (
                <button
                  key={c.user}
                  type="button"
                  className="demo-chip"
                  onClick={() => {
                    setUsername(c.user);
                    setPassword(c.pass);
                  }}
                >
                  <strong>{c.user}</strong>
                  <div style={{ color: 'var(--slate-suave)', fontSize: '0.72rem' }}>{c.label}</div>
                </button>
              ))}
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
