const BASE = (import.meta.env.VITE_API_URL || 'http://localhost:5000').replace(/\/$/, '');

const TOKEN_KEY = 'qv_token';
const USER_KEY = 'qv_user';

export function getApiBase() {
  return BASE;
}

export function getStoredSession() {
  try {
    const token = localStorage.getItem(TOKEN_KEY);
    const raw = localStorage.getItem(USER_KEY);
    if (!token || !raw) return null;
    return { token, usuario: JSON.parse(raw) };
  } catch {
    return null;
  }
}

export function saveSession(data) {
  localStorage.setItem(TOKEN_KEY, data.token);
  localStorage.setItem(USER_KEY, JSON.stringify(data.usuario));
}

export function clearSession() {
  localStorage.removeItem(TOKEN_KEY);
  localStorage.removeItem(USER_KEY);
}

async function request(path, options = {}) {
  const session = getStoredSession();
  const headers = {
    Accept: 'application/json',
    ...(options.body ? { 'Content-Type': 'application/json' } : {}),
    ...(session?.token ? { Authorization: `Bearer ${session.token}` } : {}),
    ...(options.headers || {})
  };

  const res = await fetch(`${BASE}${path}`, { ...options, headers });

  if (!res.ok) {
    let message = `Error HTTP ${res.status}`;
    try {
      const problem = await res.json();
      if (problem.errors) {
        const lista = Object.values(problem.errors).flat();
        if (lista.length) message = lista.join(' ');
      } else if (problem.title) {
        message = problem.title;
      }
    } catch {
      // respuesta sin cuerpo JSON
    }
    const err = new Error(message);
    err.status = res.status;
    throw err;
  }

  return res.status === 204 ? null : res.json();
}

export const api = {
  // Autenticación JWT
  login: (username, password) =>
    request('/api/v1/auth/login', {
      method: 'POST',
      body: JSON.stringify({ username, password })
    }),

  // Cartelera pública (próximos publicados o archivo de concluidos)
  getEventos: ({ search = '', categoriaId = '', parroquiaId = '', estado = '', pagina = 1, tamano = 12 } = {}) => {
    const params = new URLSearchParams();
    if (search.trim()) params.set('search', search.trim());
    if (categoriaId) params.set('categoriaId', categoriaId);
    if (parroquiaId) params.set('parroquiaId', parroquiaId);
    if (estado) params.set('estado', estado);
    params.set('pagina', String(pagina));
    params.set('tamano', String(tamano));
    return request(`/api/v1/eventos?${params.toString()}`);
  },

  getEventoDetalle: (id) => request(`/api/v1/eventos/${id}`),

  getTopEventos: ({ limite = 10, estado = '' } = {}) => {
    const params = new URLSearchParams();
    params.set('limite', String(limite));
    if (estado) params.set('estado', estado);
    return request(`/api/v1/eventos/top?${params.toString()}`);
  },

  // Catálogos jerárquicos (cascadas)
  getProvincias: () => request('/api/v1/catalogos/provincias'),
  getCantones: (provinciaId) => request(`/api/v1/catalogos/provincias/${provinciaId}/cantones`),
  getParroquias: (cantonId) => request(`/api/v1/catalogos/cantones/${cantonId}/parroquias`),
  getCategorias: () => request('/api/v1/catalogos/categorias'),

  // Endpoints sociales protegidos (JWT)
  crearCheckIn: (payload) =>
    request('/api/v1/checkins', {
      method: 'POST',
      body: JSON.stringify(payload)
    }),

  getMisCheckIns: () => request('/api/v1/checkins/mios'),
  validarQr: (codigoQr) =>
    request('/api/v1/checkins/validar-qr', {
      method: 'POST',
      body: JSON.stringify({ codigoQr })
    }),
  getRecomendaciones: (limite = 6) => request(`/api/v1/me/recomendaciones?limite=${limite}`),
  getGrafo: () => request('/api/v1/me/grafo'),
  getRecomendacionesSquad: (squadId) => request(`/api/v1/me/squads/${squadId}/recomendaciones`)
};
