import { useState } from 'react';
import { api } from '../services/api';

function SocialGraphSvg({ grafo }) {
  const amigos = grafo?.amigos || [];
  const cx = 200;
  const cy = 105;
  const r = 74;

  return (
    <svg viewBox="0 0 400 210" className="svg-graph" role="img" aria-label="Grafo social ponderado">
      {amigos.map((a, idx) => {
        const angle = ((idx / Math.max(amigos.length, 1)) * Math.PI * 2) - Math.PI / 2;
        const x = cx + Math.cos(angle) * (r + 34);
        const y = cy + Math.sin(angle) * (r - 10);
        const strokeWidth = Math.min(7, Math.max(1.5, a.pesoAfinidad / 3));
        const mx = (cx + x) / 2;
        const my = (cy + y) / 2;
        return (
          <g key={a.usuarioId}>
            <line x1={cx} y1={cy} x2={x} y2={y} stroke="#D3122A" strokeWidth={strokeWidth} strokeOpacity="0.65" />
            <rect x={mx - 20} y={my - 10} width="40" height="19" rx="9" fill="#FFFFFF" stroke="#D3122A" strokeWidth="1" />
            <text x={mx} y={my + 3} textAnchor="middle" fontSize="10" fontWeight="700" fill="#002B49">
              {a.pesoAfinidad}
            </text>
            <circle cx={x} cy={y} r="21" fill="#334155" />
            <text x={x} y={y + 4} textAnchor="middle" fontSize="9.5" fontWeight="700" fill="#FFFFFF">
              {a.nombre.split(' ')[0]}
            </text>
          </g>
        );
      })}

      <circle cx={cx} cy={cy} r="26" fill="#002B49" stroke="#D3122A" strokeWidth="3" />
      <text x={cx} y={cy + 4} textAnchor="middle" fontSize="10.5" fontWeight="800" fill="#FFFFFF">
        {(grafo?.nombre || 'Tú').split(' ')[0]}
      </text>
    </svg>
  );
}

export default function SocialGraphView({ grafo, loading, onSelectEvento }) {
  const [squadRecs, setSquadRecs] = useState({});

  async function cargarSquadRecs(squadId) {
    try {
      const data = await api.getRecomendacionesSquad(squadId);
      setSquadRecs((prev) => ({ ...prev, [squadId]: data }));
    } catch {
      setSquadRecs((prev) => ({ ...prev, [squadId]: [] }));
    }
  }

  if (loading || !grafo) {
    return <div className="card">Cargando red de amigos y squads...</div>;
  }

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: '1rem' }}>
      <div>
        <h2 className="section-title" style={{ marginBottom: '0.25rem' }}>Mi Red Cultural y Squads</h2>
        <p style={{ color: 'var(--slate-suave)', margin: 0, fontSize: '0.82rem' }}>
          Tu afinidad crece automáticamente cuando te registras junto a tus amigos en los mismos eventos.
        </p>
      </div>

      <div className="two-col">
        <div className="card">
        <h3 style={{ margin: '0 0 0.65rem', fontSize: '0.96rem', color: 'var(--azul-quito)' }}>
          Red de afinidades ({grafo.amigos.length})
        </h3>
        <SocialGraphSvg grafo={grafo} />

        <div style={{ marginTop: '0.85rem', display: 'flex', flexDirection: 'column', gap: '0.75rem' }}>
          {grafo.amigos.length === 0 ? (
            <span style={{ color: 'var(--slate-suave)', fontSize: '0.84rem' }}>
              Aún no tienes amigos registrados en tu red.
            </span>
          ) : (
            grafo.amigos.map((a) => (
              <div key={a.usuarioId} style={{ borderBottom: '1px solid var(--borde)', paddingBottom: '0.6rem' }}>
                <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: '0.4rem' }}>
                  <strong style={{ fontSize: '0.88rem' }}>{a.nombre}</strong>
                  <span className={`badge ${a.nivel === 'Fuerte' ? 'badge-red' : a.nivel === 'Media' ? 'badge-info' : 'badge-slate'}`}>
                    {a.nivel} · {a.pesoAfinidad}
                  </span>
                </div>
                <div className="progress-track">
                  <div className="progress-fill" style={{ width: `${Math.min(100, a.pesoAfinidad * 4)}%` }} />
                </div>
                {a.ultimaInteraccion && (
                  <div style={{ fontSize: '0.74rem', color: 'var(--slate-suave)' }}>
                    Última coincidencia: {new Date(a.ultimaInteraccion).toLocaleDateString('es-EC')}
                  </div>
                )}
              </div>
            ))
          )}
        </div>
      </div>

      <div className="card">
        <h3 style={{ margin: '0 0 0.65rem', fontSize: '0.96rem', color: 'var(--azul-quito)' }}>
          Mis Squads ({grafo.squads.length})
        </h3>
        {grafo.squads.length === 0 ? (
          <p style={{ color: 'var(--slate-suave)', fontSize: '0.84rem', margin: 0 }}>
            No perteneces a ningún squad todavía.
          </p>
        ) : (
          grafo.squads.map((s) => (
            <div key={s.id} style={{ border: '1px solid var(--borde)', borderRadius: 12, padding: '0.8rem', marginBottom: '0.7rem' }}>
              <strong style={{ color: 'var(--azul-quito)', fontSize: '0.92rem' }}>{s.nombre}</strong>
              {s.descripcion && <p style={{ fontSize: '0.8rem', color: '#475569', margin: '0.25rem 0 0.5rem' }}>{s.descripcion}</p>}
              <div style={{ display: 'flex', flexWrap: 'wrap', gap: '0.35rem', marginBottom: '0.65rem' }}>
                {s.miembros.map((m, idx) => (
                  <span key={idx} className="badge badge-info">{m}</span>
                ))}
              </div>
              <button type="button" className="btn btn-outline btn-full btn-sm" onClick={() => cargarSquadRecs(s.id)}>
                Ver eventos sugeridos para el squad
              </button>

              {squadRecs[s.id] && (
                <div style={{ marginTop: '0.6rem', fontSize: '0.82rem' }}>
                  {squadRecs[s.id].length === 0 ? (
                    <span style={{ color: 'var(--slate-suave)' }}>Sin sugerencias adicionales por ahora.</span>
                  ) : (
                    <ul className="motivos-list">
                      {squadRecs[s.id].map((r) => (
                        <li key={r.evento.id}>
                          <button
                            type="button"
                            style={{ background: 'none', border: 'none', color: 'var(--rojo-alcaldia)', fontWeight: 700, cursor: 'pointer', padding: 0, textAlign: 'left' }}
                            onClick={() => onSelectEvento(r.evento.id)}
                          >
                            {r.evento.titulo}
                          </button>{' '}
                          — {r.motivos[0]}
                        </li>
                      ))}
                    </ul>
                  )}
                </div>
              )}
            </div>
          ))
        )}
      </div>
      </div>
    </div>
  );
}
