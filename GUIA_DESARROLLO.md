# Guía de desarrollo - Tfu5Api

Backend en ASP.NET Core (.NET 10) para **Truck & Roll**, un sistema de gestión de pedidos para food trucks. Es el Trabajo Final de UT5/6 ("Patrones de diseño y arquitectura"), basado en el diagrama de clases de UT3 y el prototipo de UI de UT4.

## Filosofía del proyecto

El profesor pidió explícitamente **no sobre-invertir esfuerzo**: no hace falta aplicar todos los principios SOLID ni todos los patrones de diseño, sino unos pocos, bien elegidos y bien justificados. Ante una duda entre "la versión de libro" y "la versión simple", **priorizamos la simple**, siempre que siga cumpliendo el principio que justifica el patrón.

## Cómo correr el proyecto

Requiere .NET 10 SDK.

```bash
dotnet build
dotnet run
```

La API expone OpenAPI/Swagger (paquete `Microsoft.AspNetCore.OpenApi`).

## Modelo de dominio (v1)

Simplificación del modelo de UT3 a 5 entidades:

- **Producto**: `Id`, `Nombre`, `Descripcion`, `Precio`, `Stock`, `Activo`, `Disponible` (calculada = `Activo && Stock > 0`)
- **Pedido** (Aggregate Root): `Id`, `Numero`, `CodigoQR`, `Estado` (`EstadoPedido`), `FechaCreacion`, `Total`, `NombreCliente`, `Items` (colección de `ItemPedido`)
- **ItemPedido** (parte del agregado `Pedido`): `Id`, `ProductoId`, `Cantidad`, `PrecioUnitario`, `Subtotal` (calculada = `Cantidad * PrecioUnitario`)
- **Pago**: `Id`, `PedidoId`, `MedioPago`, `Monto`, `Estado` (`EstadoPago`)
- **Notificacion**: `Id`, `PedidoId`, `Mensaje`, `FechaEnvio`, `Estado` (`EstadoNotificacion`)

**Enums** (en `Models/Enums/`, namespace `Tfu5Api.Models.Enums`):
- `EstadoPedido`: PendienteDePago, Confirmado, EnPreparacion, Listo, Entregado, Cancelado
- `EstadoPago`: Pendiente, Aprobado, Rechazado, Devuelto
- `EstadoNotificacion`: Pendiente, Enviada, Fallida
- `MedioPago`: Efectivo, TarjetaFisica, MercadoPago

## Patrones de diseño elegidos (5)

1. **Repository** (DIP) - abstrae la persistencia de `Pedido`/`Producto`.
2. **Strategy** - `IPagoStrategy` con una implementación por `MedioPago`.
3. **State** - transiciones de `EstadoPedido` (y de forma análoga `EstadoPago`/`EstadoNotificacion`) como **enum + métodos guard-clause** en la propia entidad. Se descartó deliberadamente la versión "de libro" con jerarquía de clases de estado: agrega complejidad que no se justifica para este alcance.
4. **Factory Method** - crea la `IPagoStrategy` correcta a partir de un `MedioPago`.
5. **Observer** - cuando `Pedido` pasa a `Listo`, se notifica para generar una `Notificacion`.

DDD: `Pedido` es Aggregate Root/Entity, `ItemPedido` es parte de ese agregado, y habrá una capa de Services (`PedidoService`, `PagoService`, `NotificacionService`) que orquesta todo esto.

## Convenciones de código (seguir en todas las entidades)

Estas reglas salieron de revisar `Producto`, `ItemPedido` y `Pedido` - mantenerlas para que el código sea consistente:

- **Namespaces con file-scoped namespace**: `namespace Tfu5Api.Models;` (una sola línea, sin llaves). Las entidades van en `Models/`, los enums en `Models/Enums/` con namespace `Tfu5Api.Models.Enums` - si una entidad usa un enum, necesita `using Tfu5Api.Models.Enums;` arriba (los namespaces no se heredan por estar en una subcarpeta).

- **`Id`**: siempre `public int Id { get; set; }` (con `set` público) porque lo asigna la capa de persistencia, no es responsabilidad del dominio. **No** va como parámetro del constructor.

- **Resto de las propiedades**: `private set`. Solo se modifican a través del constructor o de métodos de la propia clase (evita el anti-patrón "Anemic Domain Model" - el comportamiento vive en la entidad, no afuera).

- **Validaciones en el constructor** (y en métodos que cambian datos): si algo no es válido, se lanza una excepción. Dos casos distintos:
  - `ArgumentException("mensaje", nameof(parametro))` - cuando el dato recibido (argumento) es inválido en sí mismo, sin importar el estado del objeto. Ej: precio `<= 0`, nombre vacío, lista de items vacía.
  - `InvalidOperationException("mensaje")` - cuando la operación no es válida **para el estado actual** del objeto. Ej: intentar `Confirmar()` un pedido que ya está `Entregado`. **Ojo**: `InvalidOperationException` no tiene el overload con `nameof`, solo recibe el mensaje.

- **Propiedades calculadas**: expression-bodied, sin campo de respaldo. Ej: `public bool Disponible => Activo && Stock > 0;`, `public decimal Subtotal => Cantidad * PrecioUnitario;`.

- **Colecciones**: campo privado `private readonly List<T> _items;` + propiedad pública `public IReadOnlyCollection<T> Items => _items;` (no se expone el `List<T>` mutable hacia afuera).

- **State pattern (enum + guard clauses)**: cada transición es un método público en PascalCase (`Confirmar()`, `MarcarEnPreparacion()`, `MarcarListo()`, `MarcarEntregado()`, `Cancelar()`, ...) que:
  1. Verifica que el `Estado` actual sea uno de los válidos para esa transición; si no, `throw new InvalidOperationException($"...{Estado}")`.
  2. Si es válido, actualiza `Estado`.

- **Reglas numéricas de negocio**: precios y montos deben ser `> 0` (no se permiten productos/pagos en $0), cantidades `> 0`, stock no puede quedar negativo.

## Estado actual

Hecho:
- Enums (`EstadoPedido`, `EstadoPago`, `EstadoNotificacion`, `MedioPago`)
- `Producto`, `ItemPedido`, `Pedido` (con sus métodos de transición de estado)

En progreso / pendiente:
- `Pago` y `Notificacion` (con sus transiciones de estado)
- Strategy de pago (`IPagoStrategy` + implementaciones por `MedioPago`)
- Factory Method para `IPagoStrategy`
- Observer (Pedido -> Listo -> Notificacion)
- Services (`PedidoService`, `PagoService`, `NotificacionService`)
- Repository (interfaces + implementación)
- Endpoints REST
- Documentación final (README con instrucciones de setup, `.http` para probar endpoints, justificación de patrones)

## Forma de trabajo

- Compilar seguido (`dotnet build`) para detectar errores de sintaxis temprano - los típicos son: olvidar `;` después de un `throw` multilínea, namespaces sin el `using` correspondiente, y mayúsculas/minúsculas en nombres (C# es case-sensitive).
- Antes de armar una entidad o método nuevo, mirar cómo está hecho algo similar ya existente y mantener el mismo estilo (ver convenciones arriba).
