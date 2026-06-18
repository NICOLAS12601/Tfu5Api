# Frontend — Truck & Roll 🚚

Este es el **frontend** del trabajo final de UT5/6. Es la parte visual que acompaña a la API REST
del backend (`Tfu5Api`), un sistema para gestionar los pedidos de un food truck.

La idea de esta parte es simple: que se pueda **ver y usar** lo que hace el backend desde una
pantalla, sin tener que andar probando los endpoints a mano con Postman o el archivo `.http`.

Lo hicimos con **HTML, CSS y JavaScript "puro"** (sin React, Angular ni nada que haya que instalar
ni compilar). La decisión fue a propósito y la explicamos más abajo, pero el resumen es: el alcance
del trabajo no justifica meter un framework, y así es mucho más fácil de correr y de defender.

---

## 1. Cómo lo corro

El frontend usa **módulos de JavaScript** (`import` / `export`). Por una regla de seguridad de los
navegadores, los módulos **no funcionan si abrís el `index.html` haciendo doble clic** (eso usa
`file://` y el navegador lo bloquea). Hay que levantar un servidor chiquito que sirva la carpeta.

La forma más fácil, si tenés Python instalado:

```bash
cd frontend
python3 -m http.server 8123
```

Y después abrís el navegador en **<http://localhost:8123>**.

> Si no usás Python, cualquier servidor estático sirve igual. Por ejemplo `npx serve` (si tenés
> Node) o la extensión **Live Server** de VS Code (botón "Go Live"). Todas hacen lo mismo:
> servir la carpeta por HTTP en vez de abrir el archivo directo.

Por defecto el frontend **consume la API real** (el backend tiene que estar corriendo, ver el
README de la raíz). Si querés mostrar solo la UI sin backend, está el modo mock (punto 2).

---

## 2. Modo "mock" vs. API real (importante)

El frontend tiene dos modos, que se eligen con un flag en `js/api.js`:

```js
export const config = {
  BASE_URL: "http://localhost:5083/api", // URL del backend (perfil http de la API)
  USE_MOCK: false,                        // false = consume la API real (default)
};
```

- **`USE_MOCK: false` (default):** consume la API REST real. Hay que tener el backend corriendo.
- **`USE_MOCK: true`:** usa datos de ejemplo en memoria (`js/mock.js`), sin necesidad de backend.
  Sirve para mostrar la interfaz sola. El mock respeta las reglas del dominio (por ejemplo, no te
  deja cancelar un pedido ya entregado), así que se comporta parecido a la API real.

Empezamos con el mock mientras el backend no existía; hoy quedó como alternativa para demos.

👉 **Todo lo que tenga que ver con URLs y endpoints está en `js/api.js`.** Es el único archivo que
hay que tocar para conectar el backend. El resto del código ni se entera de si los datos vienen
del mock o de la API real, porque siempre pasa por ese archivo.

---

## 3. Cómo está organizado

```
frontend/
├── index.html              La página: la barra de arriba, el menú y el espacio donde se dibuja todo
├── css/
│   └── styles.css          Todos los estilos (colores, tablas, botones, tarjetas)
└── js/
    ├── api.js              Configuración (URL + mock) y las llamadas a la API
    ├── mock.js             Datos de ejemplo en memoria (solo se usan en modo mock)
    ├── ui.js               Funciones de ayuda para mostrar cosas (formato de plata, etiquetas, avisos)
    ├── app.js              El "main": arma el menú y muestra la pantalla que corresponde
    └── components/
        ├── productos.js    Pantalla del catálogo de productos
        ├── nuevoPedido.js  Pantalla para armar y crear un pedido
        └── pedidos.js      Pantalla de gestión de pedidos (estados de cocina + pago)
```

La idea de separar en archivos es que **cada uno tenga una sola responsabilidad** y sea fácil de
encontrar. Cada pantalla es un componente que sabe dibujarse solo en un contenedor.

### Cómo se conecta todo (resumido)

1. `app.js` arranca, dibuja el menú de pestañas y muestra la primera pantalla.
2. Cuando hacés clic en una pestaña, `app.js` llama al `render(...)` de ese componente.
3. El componente le pide los datos a `api.js` (`getProductos`, `getPedidos`, etc.).
4. `api.js` decide: si está en modo mock, los pide a `mock.js`; si no, los pide al backend con `fetch`.
5. El componente recibe los datos y arma el HTML de su pantalla.

---

## 4. Qué pantallas tiene (los casos de uso)

Son las tres pestañas de arriba, que cubren los casos de uso principales del trabajo:

### 🍔 Productos
Muestra el catálogo: nombre, precio, stock y si está disponible o no. Los que no están disponibles
(sin stock o desactivados) aparecen apagados. Es lo que vería el cliente para saber qué hay.

### 📝 Nuevo pedido
La pantalla para armar un pedido (como lo haría el cliente):
- Escribís el **nombre del cliente**.
- Sumás o restás cantidades de cada producto con los botones `+` / `−`.
- Se ve el **total** actualizándose solo.
- El botón "Crear pedido" recién se habilita cuando elegiste al menos un producto, y si no pusiste
  nombre te avisa. Esas son las **validaciones simples** del lado del front.

Cuando creás el pedido, te lleva directo a la pantalla de Pedidos.

### 👨‍🍳 Pedidos (cocina + pago)
La vista del que atiende / cocina. Cada pedido es una tarjeta que muestra su estado con un color, y
según en qué estado esté aparecen los botones que correspondan:
- **Pendiente de pago** → se elige el medio de pago y se **cobra**, o se cancela.
- **Confirmado** → "Enviar a preparar" o cancelar.
- **En preparación** → "Marcar listo" o cancelar.
- **Listo** → "Marcar entregado".
- **Entregado / Cancelado** → ya no hay más acciones (son estados finales).

Si intentás hacer algo que no se puede (por una regla del negocio), te salta un aviso de error
abajo en vez de romperse.

> **¿Por qué el pago no es una pantalla aparte?** Porque un pago siempre es de **un pedido
> concreto** (en el modelo, la clase `Pago` tiene un `PedidoId`). Ponerlo como una pantalla suelta
> no tenía sentido: lo natural es cobrar el pedido desde la misma tarjeta del pedido. Por eso el
> caso de uso "pago" vive como una acción dentro de Pedidos.

---

## 5. Qué espera del backend (contrato de la API)

Como el frontend lo armamos antes que los endpoints, dejamos documentado **qué rutas espera** para
que cuando se programe el backend coincidan. Si las rutas terminan siendo otras, se cambian en
`js/api.js` y listo.

| Método | Ruta                            | Para qué                          |
|--------|---------------------------------|-----------------------------------|
| GET    | `/api/productos`                | Traer la lista de productos       |
| GET    | `/api/pedidos`                  | Traer la lista de pedidos         |
| POST   | `/api/pedidos`                  | Crear un pedido                   |
| POST   | `/api/pedidos/{id}/confirmar`   | Pasar el pedido a Confirmado      |
| POST   | `/api/pedidos/{id}/preparar`    | Pasar a En preparación (opcional) |
| POST   | `/api/pedidos/{id}/marcar-listo`| Pasar a Listo (alias: `/listo`)   |
| POST   | `/api/pedidos/{id}/entregar`    | Pasar a Entregado                 |
| POST   | `/api/pedidos/{id}/cancelar`    | Cancelar el pedido                |
| POST   | `/api/pagos`                    | Registrar el pago de un pedido    |

> **Nota de compatibilidad:** la ruta canónica para marcar listo es `/marcar-listo` (la que pide la
> consigna). El backend mantiene además `/listo` como **alias** porque es la acción que ya usaba este
> frontend (`js/components/pedidos.js`). Ambas rutas ejecutan la misma transición. La transición
> `marcar-listo` acepta el pedido desde `Confirmado` o desde `EnPreparacion`, así el paso de
> preparación es opcional.

**Qué le mandamos al crear un pedido** (`POST /api/pedidos`):

```json
{
  "nombreCliente": "Juan Pérez",
  "items": [
    { "productoId": 1, "cantidad": 2 },
    { "productoId": 4, "cantidad": 1 }
  ]
}
```

**Qué le mandamos al pagar** (`POST /api/pagos`):

```json
{ "pedidoId": 1, "medioPago": "Efectivo" }
```

Algunas cosas a tener en cuenta del lado del backend:

- Los **estados** del pedido los esperamos como texto, igual que el enum del dominio:
  `PendienteDePago`, `Confirmado`, `EnPreparacion`, `Listo`, `Entregado`, `Cancelado`.
  En ASP.NET Core esto se logra agregando `JsonStringEnumConverter` (si no, los manda como números
  y habría que ajustar el front).
- Cada pedido que devuelve la API tiene que traer sus `items` (con `nombreProducto`, `cantidad`,
  `precioUnitario` y `subtotal`) y el `total`.
- Cuando se conecte de verdad (`USE_MOCK = false`), el backend tiene que tener **CORS habilitado**
  para el origen del frontend, si no el navegador bloquea las llamadas.

---

## 6. Decisiones que tomamos (para defender)

- **Sin framework ni "build":** el trabajo no pedía algo grande, así que metimos solo HTML, CSS y
  JS. Igual está prolijo y separado en módulos, pero sin la complicación de instalar dependencias
  ni compilar nada. Es más fácil de correr y de explicar.
- **Una sola capa para hablar con la API (`api.js`):** los componentes nunca llaman a `fetch`
  directo. Siempre pasan por `api.js`. Eso hace que cambiar del mock a la API real sea un solo flag,
  y que si cambia una ruta haya un único lugar para tocar.
- **Modo mock:** lo agregamos para no depender del backend mientras lo terminaban, y de paso quedó
  buenísimo para mostrar la app funcionando en la defensa sin tener que levantar el servidor.
- **El estado lo maneja cada pantalla:** no usamos ninguna librería de estado. Por ejemplo, el
  carrito del nuevo pedido vive dentro de ese componente nomás. Para este tamaño de app alcanza y
  sobra.
- **Las validaciones fuertes las hace el backend:** el front valida lo básico (que haya nombre y
  al menos un producto) para no mandar pavadas, pero las reglas del negocio (estados, precios)
  son responsabilidad del dominio. El front solo muestra el error si la API lo rechaza.
```
