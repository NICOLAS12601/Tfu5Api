// Pantalla: catálogo de productos disponibles.
import { getProductos } from "../api.js";
import { money, toast } from "../ui.js";

export async function render(container) {
  container.innerHTML = `<h2>Catálogo de productos</h2><p class="muted">Cargando…</p>`;

  let productos;
  try {
    productos = await getProductos();
  } catch (error) {
    container.innerHTML = `<h2>Catálogo de productos</h2><p class="error">No se pudieron cargar los productos.</p>`;
    toast(error.message, "error");
    return;
  }

  const filas = productos
    .map(
      (p) => `
      <tr class="${p.disponible ? "" : "fila--inactiva"}">
        <td>
          <strong>${p.nombre}</strong>
          <div class="muted">${p.descripcion ?? ""}</div>
        </td>
        <td>${money(p.precio)}</td>
        <td>${p.stock}</td>
        <td>${p.disponible ? "Disponible" : "No disponible"}</td>
      </tr>`
    )
    .join("");

  container.innerHTML = `
    <h2>Catálogo de productos</h2>
    <table class="tabla">
      <thead>
        <tr><th>Producto</th><th>Precio</th><th>Stock</th><th>Estado</th></tr>
      </thead>
      <tbody>${filas}</tbody>
    </table>`;
}
