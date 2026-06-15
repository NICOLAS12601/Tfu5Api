# Coherencia entre modelo, prototipo (frontend) y API

Este documento muestra que las entidades del dominio, las pantallas del frontend y los endpoints de
la API hablan de lo mismo.

## Entidad → Frontend → Endpoint

| Entidad (dominio) | Pantalla del frontend | Endpoints que la exponen |
|-------------------|-----------------------|--------------------------|
| `Producto` | Catálogo —solo lectura— (`frontend/js/components/productos.js`) y selector de Nuevo pedido. El **ABM** (alta/edición/baja) se opera por Swagger/`.http` | `GET/POST/PUT/DELETE /api/productos` |
| `Pedido` + `ItemPedido` | Nuevo pedido y Pedidos (`nuevoPedido.js`, `pedidos.js`) | `GET/POST /api/pedidos`, transiciones `/api/pedidos/{id}/...` |
| `Pago` | Acción "Cobrar" dentro de Pedidos | `POST /api/pagos` |
| `Notificacion` | Se genera al marcar un pedido listo; se consultan por API/Swagger (no hay pantalla propia) | `GET /api/notificaciones`, `POST /api/notificaciones/{id}/marcar-enviada` |

> **Alcance de la UI:** el frontend implementa el flujo de cliente/cajero (catálogo, armar pedido,
> avanzar estados, cobrar). El ABM de productos y la bandeja de notificaciones existen como API REST
> completa y se prueban por Swagger o `Tfu5Api.http`. Es una decisión de alcance, no una falta de la API.

## Cómo se mantiene la coherencia de datos

- Los **DTOs** (`Dtos/`) definen exactamente lo que viaja por HTTP, separado de las entidades del
  dominio (`Models/`). Por ejemplo, `ItemPedidoDto` agrega `nombreProducto`, que el frontend
  necesita mostrar pero que la entidad `ItemPedido` no guarda (lo resuelve el servicio al mapear).
- Los **enums** se serializan como string (`PendienteDePago`, `Efectivo`, etc.), que es como el
  frontend los espera y los muestra.
- El **número, total, fecha y estado** del pedido los calcula/asigna el dominio, no el frontend.

## Ajustes hechos respecto al modelo inicial (UT3)

- Se simplificó el modelo a 5 entidades (`Producto`, `Pedido`, `ItemPedido`, `Pago`,
  `Notificacion`), dejando afuera lo que no aportaba al alcance.
- **State simplificado**: las transiciones de estado se resolvieron con `enum` + métodos guard-clause
  en la propia entidad (`Pedido`, `Pago`, `Notificacion`), en lugar de una jerarquía de clases de
  estado. Es más simple y suficiente para este caso.
- El **pago** se modeló para que, al aprobarse, confirme el pedido en un solo paso (es lo natural en
  un food truck y es lo que espera el frontend).
- Los **nombres de las transiciones en la URL** (`confirmar`, `preparar`, `marcar-listo`/`listo`,
  `entregar`, `cancelar`) se eligieron para que coincidan con lo que ya consumía el frontend,
  priorizando la integración real. `marcar-listo` es la ruta canónica de la consigna y `/listo`
  queda como alias para no romper el frontend existente.

## Decisiones para mantenerlo simple

- **Repositorios en memoria**: no se usó base de datos real. La API funciona y se prueba sin
  configurar nada. Cambiar a una base sería reemplazar la implementación del repositorio sin tocar
  servicios ni controllers (esa es la ventaja del patrón Repository).
- No se aplicaron patrones de más: se usaron solo los que aportan claridad (ver README raíz).
