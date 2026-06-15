// Datos de ejemplo en memoria para usar el frontend sin backend (config.USE_MOCK).
// Reproduce las reglas de transición del dominio (ver Models/Pedido.cs) para que
// la demo se comporte como lo hará la API real. No es persistente: se reinicia al recargar.

const productos = [
  { id: 1, nombre: "Hamburguesa clásica", descripcion: "Carne, lechuga, tomate y queso", precio: 850, stock: 20, disponible: true },
  { id: 2, nombre: "Papas fritas", descripcion: "Porción grande", precio: 450, stock: 35, disponible: true },
  { id: 3, nombre: "Pancho completo", descripcion: "Con todos los aderezos", precio: 600, stock: 0, disponible: false },
  { id: 4, nombre: "Gaseosa 500ml", descripcion: "Línea Coca-Cola", precio: 400, stock: 50, disponible: true },
  { id: 5, nombre: "Wrap veggie", descripcion: "Vegetales grillados y hummus", precio: 780, stock: 12, disponible: true },
];

let pedidos = [];
let pedidoSeq = 1;

// Transiciones válidas por estado (espejo de las guard-clauses del dominio).
const transiciones = {
  confirmar: { desde: ["PendienteDePago"], a: "Confirmado" },
  preparar: { desde: ["Confirmado"], a: "EnPreparacion" },
  listo: { desde: ["EnPreparacion"], a: "Listo" },
  entregar: { desde: ["Listo"], a: "Entregado" },
  cancelar: { desde: ["PendienteDePago", "Confirmado", "EnPreparacion"], a: "Cancelado" },
};

const demora = (valor) => new Promise((resolve) => setTimeout(() => resolve(valor), 150));

export function getProductos() {
  return demora(structuredClone(productos));
}

export function getPedidos() {
  return demora(structuredClone(pedidos));
}

export function crearPedido({ nombreCliente, items }) {
  const detalle = items.map((item) => {
    const producto = productos.find((p) => p.id === item.productoId);
    return {
      productoId: producto.id,
      nombreProducto: producto.nombre,
      cantidad: item.cantidad,
      precioUnitario: producto.precio,
      subtotal: producto.precio * item.cantidad,
    };
  });

  const pedido = {
    id: pedidoSeq++,
    numero: `P${String(pedidoSeq).padStart(4, "0")}`,
    nombreCliente,
    estado: "PendienteDePago",
    fechaCreacion: new Date().toISOString(),
    total: detalle.reduce((acc, i) => acc + i.subtotal, 0),
    items: detalle,
    pago: null,
  };

  pedidos.push(pedido);
  return demora(structuredClone(pedido));
}

export function transicionarPedido(id, accion) {
  const pedido = pedidos.find((p) => p.id === id);
  const regla = transiciones[accion];

  if (!regla.desde.includes(pedido.estado)) {
    return Promise.reject(new Error(`No se puede ${accion} un pedido en estado ${pedido.estado}`));
  }

  pedido.estado = regla.a;
  return demora(structuredClone(pedido));
}

export function pagarPedido({ pedidoId, medioPago }) {
  const pedido = pedidos.find((p) => p.id === pedidoId);

  if (pedido.estado !== "PendienteDePago") {
    return Promise.reject(new Error(`El pedido ya no está pendiente de pago (estado: ${pedido.estado})`));
  }

  // El pago aprobado confirma el pedido (responsabilidad del backend en la API real).
  pedido.pago = { medioPago, estado: "Aprobado", monto: pedido.total };
  pedido.estado = "Confirmado";
  return demora(structuredClone(pedido));
}
