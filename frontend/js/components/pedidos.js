// Pantalla: gestión de pedidos (cocina + pago).
// Lista los pedidos, permite avanzar su estado y registrar el pago de los pendientes.
import { getPedidos, transicionarPedido, pagarPedido } from "../api.js";
import { money, estadoBadge, estadoLegible, toast } from "../ui.js";

const MEDIOS_PAGO = ["Efectivo", "TarjetaFisica", "MercadoPago"];

// Acciones de avance de estado disponibles según el estado actual del pedido.
const ACCIONES = {
  Confirmado: [{ accion: "preparar", texto: "Enviar a preparar" }],
  EnPreparacion: [{ accion: "listo", texto: "Marcar listo" }],
  Listo: [{ accion: "entregar", texto: "Marcar entregado" }],
};

export async function render(container) {
  container.innerHTML = `<h2>Pedidos</h2><p class="muted">Cargando…</p>`;

  let pedidos;
  try {
    pedidos = await getPedidos();
  } catch (error) {
    container.innerHTML = `<h2>Pedidos</h2><p class="error">No se pudieron cargar los pedidos.</p>`;
    toast(error.message, "error");
    return;
  }

  if (pedidos.length === 0) {
    container.innerHTML = `<h2>Pedidos</h2><p class="muted">Todavía no hay pedidos. Creá uno desde "Nuevo pedido".</p>`;
    return;
  }

  container.innerHTML = `<h2>Pedidos</h2><div class="grilla">${pedidos.map(tarjeta).join("")}</div>`;
  bind(container);
}

function tarjeta(pedido) {
  const lineas = pedido.items
    .map((i) => `<li>${i.cantidad}× ${i.nombreProducto} <span class="muted">${money(i.subtotal)}</span></li>`)
    .join("");

  return `
    <article class="tarjeta">
      <header class="tarjeta__head">
        <div>
          <strong>${pedido.numero}</strong>
          <div class="muted">${pedido.nombreCliente}</div>
        </div>
        ${estadoBadge(pedido.estado)}
      </header>
      <ul class="tarjeta__items">${lineas}</ul>
      <div class="resumen"><span>Total</span><strong>${money(pedido.total)}</strong></div>
      ${acciones(pedido)}
    </article>`;
}

function acciones(pedido) {
  if (pedido.estado === "PendienteDePago") {
    const opciones = MEDIOS_PAGO.map((m) => `<option value="${m}">${m}</option>`).join("");
    return `
      <div class="acciones">
        <select class="medio-pago" data-id="${pedido.id}">${opciones}</select>
        <button class="btn btn--primario" data-pagar="${pedido.id}">Cobrar</button>
        <button class="btn btn--peligro" data-transicion="cancelar" data-id="${pedido.id}">Cancelar</button>
      </div>`;
  }

  const avances = (ACCIONES[pedido.estado] ?? [])
    .map((a) => `<button class="btn btn--primario" data-transicion="${a.accion}" data-id="${pedido.id}">${a.texto}</button>`)
    .join("");

  const cancelar =
    pedido.estado === "Confirmado" || pedido.estado === "EnPreparacion"
      ? `<button class="btn btn--peligro" data-transicion="cancelar" data-id="${pedido.id}">Cancelar</button>`
      : "";

  if (!avances && !cancelar) {
    return `<p class="muted">Pedido ${estadoLegible(pedido.estado).toLowerCase()}.</p>`;
  }
  return `<div class="acciones">${avances}${cancelar}</div>`;
}

function bind(container) {
  container.querySelectorAll("[data-transicion]").forEach((btn) => {
    btn.addEventListener("click", async () => {
      try {
        await transicionarPedido(Number(btn.dataset.id), btn.dataset.transicion);
        await render(container);
      } catch (error) {
        toast(error.message, "error");
      }
    });
  });

  container.querySelectorAll("[data-pagar]").forEach((btn) => {
    btn.addEventListener("click", async () => {
      const id = Number(btn.dataset.pagar);
      const medioPago = container.querySelector(`.medio-pago[data-id="${id}"]`).value;
      try {
        await pagarPedido({ pedidoId: id, medioPago });
        toast("Pago registrado", "exito");
        await render(container);
      } catch (error) {
        toast(error.message, "error");
      }
    });
  });
}
