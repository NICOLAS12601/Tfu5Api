// Punto de entrada: navegación por pestañas y montaje de cada pantalla.
import * as productos from "./components/productos.js";
import * as nuevoPedido from "./components/nuevoPedido.js";
import * as pedidos from "./components/pedidos.js";

const vistas = {
  productos: { label: "Productos", render: productos.render },
  nuevoPedido: { label: "Nuevo pedido", render: nuevoPedido.render },
  pedidos: { label: "Pedidos", render: pedidos.render },
};

const nav = document.getElementById("nav");
const contenido = document.getElementById("contenido");
const ctx = { navegar };

let vistaActual = "productos";

function navegar(clave) {
  vistaActual = clave;
  Array.from(nav.children).forEach((btn) =>
    btn.classList.toggle("activo", btn.dataset.vista === clave)
  );
  vistas[clave].render(contenido, ctx);
}

function init() {
  Object.entries(vistas).forEach(([clave, vista]) => {
    const btn = document.createElement("button");
    btn.textContent = vista.label;
    btn.dataset.vista = clave;
    btn.addEventListener("click", () => navegar(clave));
    nav.appendChild(btn);
  });

  navegar(vistaActual);
}

init();
