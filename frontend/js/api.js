// Configuración central del frontend.
// - BASE_URL: URL del backend. Es la que expone el perfil http de la API (ver Properties/launchSettings.json).
// - USE_MOCK: si es true, el front funciona sin backend usando datos de ejemplo en memoria
//   (ver mock.js). Poner en true para demostrar la UI sola; en false consume la API real.
export const config = {
  BASE_URL: "http://localhost:5083/api",
  USE_MOCK: false,
};

// Contrato de endpoints que el frontend espera del backend.
// Documentado en README.md. Si el backend usa otras rutas, se ajustan acá.
export const endpoints = {
  productos: () => `${config.BASE_URL}/productos`,
  pedidos: () => `${config.BASE_URL}/pedidos`,
  transicionPedido: (id, accion) => `${config.BASE_URL}/pedidos/${id}/${accion}`,
  pagos: () => `${config.BASE_URL}/pagos`,
};

async function request(url, options = {}) {
  const res = await fetch(url, {
    headers: { "Content-Type": "application/json" },
    ...options,
  });

  if (!res.ok) {
    // La API devuelve los errores como { "error": "mensaje" }.
    let detalle = await res.text();
    try {
      detalle = JSON.parse(detalle).error ?? detalle;
    } catch {
      // no era JSON, se usa el texto tal cual
    }
    throw new Error(detalle || `Error ${res.status} al llamar a la API`);
  }

  return res.status === 204 ? null : res.json();
}

// La API pública es la misma con o sin mock: los componentes no saben cuál se usa.
import * as mock from "./mock.js";

export function getProductos() {
  if (config.USE_MOCK) return mock.getProductos();
  return request(endpoints.productos());
}

export function getPedidos() {
  if (config.USE_MOCK) return mock.getPedidos();
  return request(endpoints.pedidos());
}

// pedido = { nombreCliente, items: [{ productoId, cantidad }] }
export function crearPedido(pedido) {
  if (config.USE_MOCK) return mock.crearPedido(pedido);
  return request(endpoints.pedidos(), {
    method: "POST",
    body: JSON.stringify(pedido),
  });
}

// accion: "confirmar" | "preparar" | "listo" | "entregar" | "cancelar"
export function transicionarPedido(id, accion) {
  if (config.USE_MOCK) return mock.transicionarPedido(id, accion);
  return request(endpoints.transicionPedido(id, accion), { method: "POST" });
}

// pago = { pedidoId, medioPago }
export function pagarPedido(pago) {
  if (config.USE_MOCK) return mock.pagarPedido(pago);
  return request(endpoints.pagos(), {
    method: "POST",
    body: JSON.stringify(pago),
  });
}
