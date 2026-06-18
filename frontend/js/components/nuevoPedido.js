// Pantalla: armado y creación de un nuevo pedido (vista del cliente).
import { getProductos, crearPedido } from "../api.js";
import { money, toast } from "../ui.js";

export async function render(container, ctx) {
  container.innerHTML = `<h2>Nuevo pedido</h2><p class="muted">Cargando productos…</p>`;

  let productos;
  try {
    productos = (await getProductos()).filter((p) => p.disponible);
  } catch (error) {
    container.innerHTML = `<h2>Nuevo pedido</h2><p class="error">No se pudieron cargar los productos.</p>`;
    toast(error.message, "error");
    return;
  }

  // Estado local de la pantalla: cantidad elegida por producto y nombre del cliente.
  const cantidades = new Map(productos.map((p) => [p.id, 0]));
  let nombreCliente = "";

  function items() {
    return productos
      .filter((p) => cantidades.get(p.id) > 0)
      .map((p) => ({ producto: p, cantidad: cantidades.get(p.id) }));
  }

  function total() {
    return items().reduce((acc, i) => acc + i.producto.precio * i.cantidad, 0);
  }

  function pintar() {
    const filas = productos
      .map(
        (p) => `
        <tr>
          <td><strong>${p.nombre}</strong><div class="muted">${money(p.precio)}</div></td>
          <td class="celda-cantidad">
            <button class="btn btn--icono" data-accion="restar" data-id="${p.id}">−</button>
            <span class="cantidad">${cantidades.get(p.id)}</span>
            <button class="btn btn--icono" data-accion="sumar" data-id="${p.id}">+</button>
          </td>
        </tr>`
      )
      .join("");

    container.innerHTML = `
      <h2>Nuevo pedido</h2>
      <label class="campo">
        <span>Nombre del cliente</span>
        <input id="nombreCliente" type="text" placeholder="Ej: Juan Pérez" value="${nombreCliente}" />
      </label>

      <table class="tabla">
        <thead><tr><th>Producto</th><th>Cantidad</th></tr></thead>
        <tbody>${filas}</tbody>
      </table>

      <div class="resumen">
        <span>Total</span>
        <strong>${money(total())}</strong>
      </div>
      <button id="crear" class="btn btn--primario" ${items().length === 0 ? "disabled" : ""}>
        Crear pedido
      </button>`;

    bind();
  }

  function bind() {
    container.querySelector("#nombreCliente").addEventListener("input", (e) => {
      nombreCliente = e.target.value;
    });

    container.querySelectorAll("[data-accion]").forEach((btn) => {
      btn.addEventListener("click", () => {
        const id = Number(btn.dataset.id);
        const actual = cantidades.get(id);
        const delta = btn.dataset.accion === "sumar" ? 1 : -1;
        cantidades.set(id, Math.max(0, actual + delta));
        pintar();
      });
    });

    container.querySelector("#crear").addEventListener("click", confirmar);
  }

  async function confirmar() {
    if (!nombreCliente.trim()) {
      toast("Ingresá el nombre del cliente", "error");
      return;
    }

    const payload = {
      nombreCliente: nombreCliente.trim(),
      items: items().map((i) => ({ productoId: i.producto.id, cantidad: i.cantidad })),
    };

    try {
      const pedido = await crearPedido(payload);
      toast(`Pedido ${pedido.numero} creado`, "exito");
      ctx.navegar("pedidos");
    } catch (error) {
      toast(error.message, "error");
    }
  }

  pintar();
}
