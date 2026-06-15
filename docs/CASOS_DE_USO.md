# Casos de uso — Truck & Roll

Sistema de gestión de pedidos para un food truck. Hay dos actores:

- **Cliente**: arma y paga su pedido.
- **Operador** (cajero/cocina): gestiona el catálogo y hace avanzar los pedidos.

Cada caso de uso indica actor, descripción, endpoint y resultado esperado.

| # | Caso de uso | Actor | Descripción | Endpoint | Resultado esperado |
|---|-------------|-------|-------------|----------|--------------------|
| 1 | Listar productos | Cliente / Operador | Ver el catálogo con precio, stock y disponibilidad. | `GET /api/productos` | 200 con la lista de productos. |
| 2 | Gestionar productos | Operador | Alta, edición y baja de productos. | `POST/PUT/DELETE /api/productos` | 201 al crear, 200 al editar, 204 al borrar. |
| 3 | Crear pedido | Cliente | Elegir productos y cantidades e ingresar su nombre. | `POST /api/pedidos` | 201 con el pedido en estado `PendienteDePago` y su total calculado. |
| 4 | Consultar pedidos | Operador | Ver todos los pedidos y el detalle de cada uno. | `GET /api/pedidos`, `GET /api/pedidos/{id}` | 200 con los pedidos y sus items. |
| 5 | Registrar pago | Cliente / Operador | Cobrar un pedido eligiendo el medio de pago. | `POST /api/pagos` | 201 con el pago `Aprobado`; el pedido pasa a `Confirmado`. |
| 6 | Confirmar pedido | Operador | Confirmar un pedido pendiente sin pasar por el pago. | `POST /api/pedidos/{id}/confirmar` | 200 con el pedido `Confirmado`. |
| 7 | Enviar a preparar (opcional) | Operador | Pasar un pedido confirmado a cocina. | `POST /api/pedidos/{id}/preparar` | 200 con el pedido `EnPreparacion`. |
| 8 | Marcar pedido listo | Operador | Indicar que el pedido está listo para retirar (desde `Confirmado` o `EnPreparacion`). | `POST /api/pedidos/{id}/marcar-listo` (alias `/listo`) | 200 con el pedido `Listo`; se genera una notificación. |
| 9 | Entregar pedido | Operador | Marcar el pedido como entregado. | `POST /api/pedidos/{id}/entregar` | 200 con el pedido `Entregado`. |
| 10 | Cancelar pedido | Operador | Cancelar un pedido todavía no entregado. | `POST /api/pedidos/{id}/cancelar` | 200 con el pedido `Cancelado`. |
| 11 | Consultar notificaciones | Operador | Ver las notificaciones generadas. | `GET /api/notificaciones` | 200 con la lista de notificaciones. |
| 12 | Marcar notificación enviada | Operador | Registrar que una notificación se envió. | `POST /api/notificaciones/{id}/marcar-enviada` | 200 con la notificación `Enviada`. |

## Ciclo de vida de un pedido

```
                              (preparar, opcional)
                          +----------------------------+
                          |                            v
PendienteDePago --confirmar/pago--> Confirmado --marcar-listo--> Listo --entregar--> Entregado
        |                     |            |
        +------ cancelar -----+------------+--> Cancelado
```

`marcar-listo` acepta el pedido tanto desde `Confirmado` como desde `EnPreparacion`,
por eso el paso de preparación es opcional.

Las transiciones inválidas (por ejemplo cancelar un pedido ya entregado) devuelven **409 Conflict**.
