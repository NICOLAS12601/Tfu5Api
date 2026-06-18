// Helpers de presentación reutilizables por los componentes.

export function money(valor) {
  return `$${Number(valor).toFixed(2)}`;
}

// Etiqueta de color para cada estado del pedido.
export function estadoBadge(estado) {
  const clase = `badge badge--${estado.toLowerCase()}`;
  return `<span class="${clase}">${estadoLegible(estado)}</span>`;
}

export function estadoLegible(estado) {
  const nombres = {
    PendienteDePago: "Pendiente de pago",
    Confirmado: "Confirmado",
    EnPreparacion: "En preparación",
    Listo: "Listo",
    Entregado: "Entregado",
    Cancelado: "Cancelado",
  };
  return nombres[estado] ?? estado;
}

let toastTimer;
export function toast(mensaje, tipo = "info") {
  const cont = document.getElementById("toast");
  cont.textContent = mensaje;
  cont.className = `toast toast--${tipo} toast--visible`;
  clearTimeout(toastTimer);
  toastTimer = setTimeout(() => (cont.className = "toast"), 3000);
}
