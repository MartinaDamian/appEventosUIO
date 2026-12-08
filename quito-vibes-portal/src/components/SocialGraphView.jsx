import { useState } from 'react';
import { api } from '../services/api';

function SocialGraphSvg({ grafo }) {
  const amigos = grafo?.amigos || [];
  const cx = 260;
  const cy = 120;
  const r = 88;

  return (
    <svg viewBox="0 0 520 240" className="svg-graph" role="img" aria-label="Grafo social ponderado">
      {amigos.map((a, idx) => {
        const angle = ((idx / Math.max(amigos.length, 1)) * Math.PI * 2) - Math.PI / 2;
        const x = cx + Math.cos(angle) * (r + 50);
        const y = cy + Math.sin(angle) * (r - 12);
        const strokeWidth = Math.min(7, Math.max(1.5, a.pesoAfinidad / 3));
        const mx = (cx + x) / 2;
        const my = (cy + y) / 2;
        return (
          <g key={a.usuarioId}>
            <line x1={cx} y1={cy} x2={x} y2={y} stroke="#D3122A" strokeWidth={strokeWidth} strokeOpacity="0.65" />
            <rect x={mx - 22} y={my - 11} width="44" height="20" rx="10" fill="#FFFFFF" stroke="#D3122A" strokeWidth="1" />
            <text x={mx} y={my + 3} textAnchor="middle" fontSize="10.5" fontWeight="700" fill="#002B49">
              {a.pesoAfinidad}
            </text>
            <circle cx={x} cy={y} r="22" fill="#334155" />
            <text x={x} y={y + 4} textAnchor="middle" fontSize="10" fontWeight="700" fill="#FFFFFF">
              {a.nombre.split(' ')[0]}
            </text>
          </g>
        );
      })}

      {/* Nodo central del usuario */}
      <circle cx={cx} cy={cy} r="28" fill="#002B49" stroke="#D3122A" strokeWidth="3" />
      <text x={cx} y={cy + 4} textAnchor="middle" fontSize="11" fontWeight="800" fill="#FFFFFF">
        {(grafo?.nombre || 'Tú').split(' ')[0]}
      </text>
    </svg>
  );
}

export default function SocialGraphView({ grafo, checkIns, loading, onSelectEvento }) {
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
    return <div className="card">Cargando grafo social y squads...</div>;
  }

  return (
    <div>
      <h2 className="section-title">Core 2 · Mi Grafo Social y Squads</h2>
      <p style={{ color: 'var(--slate-suave)', marginTop: '-0.5rem', marginBottom: '1.25rem' }}>
        Cada amistad es una arista ponderada (<code>PesoAfinidad</code>) que aumenta cada vez que coincides con un amigo
        en el mismo evento cultural.
      </p>

      <div className="two-col" style={{ marginBottom: '1.25rem' }}>
        {/* Grafo SVG + lista de amigos */}
        <div className="card">
          <h3 style={{ marginTop: 0, color: 'var(--azul-quito)' }}>Red de afinidades ({grafo.amigos.length})</h3>
          <SocialGraphSvg grafo={grafo} />

          <div style={{ marginTop: '1rem', display: 'flex', flexDirection: 'column', gap: '0.8rem' }}>
            {grafo.amigos.length === 0 ? (
              <span style={{ color: 'var(--slate-suave)', fontSize: '0.88rem' }}>
                Aún no tienes aristas registradas en tu grafo social.
              </span>
            ) : (
              grafo.amigos.map((a) => (
                <div key={a.usuarioId} style={{ borderBottom: '1px solid var(--borde)', paddingBottom: '0.65rem' }}>
                  <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                    <strong>{a.nombre}</strong>
                    <span className={`badge ${a.nivel === 'Fuerte' ? 'badge-red' : a.nivel === 'Media' ? 'badge-info' : 'badge-slate'}`}>
                      {a.nivel} · Peso {a.pesoAfinidad}
                    </span>
                  </div>
                  <div className="progress-track">
                    <div className="progress-fill" style={{ width: `${Math.min(100, a.pesoAfinidad * 4)}%` }} />
                  </div>
                  {a.ultimaInteraccion && (
                    <div style={{ fontSize: '0.77rem', color: 'var(--slate-suave)' }}>
                      Última coincidencia: {new Date(a.ultimaInteraccion).toLocaleString('es-EC')}
                    </div>
                  )}
                </div>
              ))
            )}
          </div>
        </div>

        {/* Squads */}
        <div className="card">
          <h3 style={{ marginTop: 0, color: 'var(--azul-quito)' }}>Mis Squads ({grafo.squads.length})</h3>
          {grafo.squads.length === 0 ? (
            <p style={{ color: 'var(--slate-suave)', fontSize: '0.88rem' }}>No perteneces a ningún squad todavía.</p>
          ) : (
            grafo.squads.map((s) => (
              <div key={s.id} style={{ border: '1px solid var(--borde)', borderRadius: 10, padding: '0.85rem', marginBottom: '0.85rem' }}>
                <strong style={{ color: 'var(--azul-quito)' }}>{s.nombre}</strong>
                {s.descripcion && <p style={{ fontSize: '0.84rem', color: '#475569', margin: '0.25rem 0 0.5rem' }}>{s.descripcion}</p>}
                <div style={{ display: 'flex', flexWrap: 'wrap', gap: '0.35rem', marginBottom: '0.65rem' }}>
                  {s.miembros.map((m, idx) => (
                    <span key={idx} className="badge badge-info">{m}</span>
                  ))}
                </div>
                <button type="button" className="btn btn-outline" onClick={() => cargarSquadRecs(s.id)}>
                  Ver eventos sugeridos para este squad
                </button>

                {squadRecs[s.id] && (
                  <div style={{ marginTop: '0.6rem', fontSize: '0.85rem' }}>
                    {squadRecs[s.id].length === 0 ? (
                      <span style={{ color: 'var(--slate-suave)' }}>Sin sugerencias adicionales por ahora.</span>
                    ) : (
                      <ul className="motivos-list">
                        {squadRecs[s.id].map((r) => (
                          <li key={r.evento.id}>
                            <button
                              type="button"
                              style={{ background: 'none', border: 'none', color: 'var(--rojo-alcaldia)', fontWeight: 700, cursor: 'pointer', padding: 0 }}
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

      {/* Historial de Check-Ins */}
      <div className="card">
        <h3 style={{ marginTop: 0, color: 'var(--azul-quito)' }}>Mis Check-Ins culturales ({checkIns.length})</h3>
        {checkIns.length === 0 ? (
          <p style={{ color: 'var(--slate-suave)', fontSize: '0.88rem', marginBottom: 0 }}>
            Todavía no has hecho check-in en ningún evento.
          </p>
        ) : (
          <div style={{ display: 'flex', flexDirection: 'column', gap: '0.6rem' }}>
            {checkIns.map((c) => (
              <div
                key={c.id}
                style={{
                  display: 'flex',
                  justifyContent: 'space-between',
                  alignItems: 'center',
                  flexWrap: 'wrap',
                  gap: '0.5rem',
                  borderBottom: '1px solid var(--borde)',
                  paddingBottom: '0.55rem'
                }}
              >
                <div>
                  <strong style={{ color: 'var(--azul-quito)' }}>{c.eventoTitulo}</strong>
                  <div style={{ fontSize: '0.8rem', color: 'var(--slate-suave)' }}>
                    {new Date(c.fecha).toLocaleString('es-EC')}
                    {c.squad ? ` · Squad: ${c.squad}` : ''}
                    {c.comentario ? ` · "${c.comentario}"` : ''}
                  </div>
                </div>
                <div style={{ display: 'flex', alignItems: 'center', gap: '0.45rem' }}>
                  {c.calificacionVibe && <span className="badge badge-warning">★ {c.calificacionVibe}/5</span>}
                  <button type="button" className="btn btn-outline" onClick={() => onSelectEvento(c.eventoId)}>
                    Ver evento
                  </button>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}
