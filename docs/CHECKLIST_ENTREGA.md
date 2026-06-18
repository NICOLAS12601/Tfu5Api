# Checklist de entrega — UT5/6 Truck & Roll

Estado al cierre. Leyenda: `[x]` hecho/verificado · `[~]` hecho pero **no verificado en este entorno**
(falta SDK de .NET para ejecutar) · `[ ]` pendiente de acción del autor.

## Funcionamiento

- [~] **Proyecto compila** (`dotnet build`) — código revisado manualmente y consistente; no se pudo
  ejecutar acá porque el entorno no tiene SDK de .NET (solo runtimes). Verificar con el comando.
- [~] **Proyecto ejecuta** (`dotnet run`) — pendiente de correr en máquina con SDK 10.
- [~] **Swagger abre** (`http://localhost:5083/swagger`) — configurado en `Program.cs`; verificar al ejecutar.
- [x] **Endpoints de productos** implementados (GET/GET{id}/POST/PUT/DELETE) — `Controllers/ProductosController.cs`.
- [x] **Endpoints de pedidos** implementados (listar/ver/crear + confirmar/preparar/marcar-listo/entregar/cancelar) — `Controllers/PedidosController.cs`.
- [x] **Endpoints de pagos** implementados (GET/GET{id}/POST) — `Controllers/PagosController.cs`.
- [x] **Endpoints de notificaciones** implementados (GET/GET{id}/POST/marcar-enviada) — `Controllers/NotificacionesController.cs`.
- [~] **Frontend levanta** (`python3 -m http.server 8123` en `frontend/`) — verificar al ejecutar.
- [x] **Frontend consume backend** — `frontend/js/api.js` (`USE_MOCK: false`) hace `fetch` a la API; CORS habilitado en `Program.cs`.

## Documentación

- [x] **README actualizado** — `README.md` (instalación, ejecución, Swagger, pruebas, patrones, alcance, limitaciones).
- [x] **Casos de uso documentados** — `docs/CASOS_DE_USO.md`.
- [x] **Coherencia documentada** — `docs/COHERENCIA.md`.
- [x] **Defensa técnica documentada** — `docs/DEFENSA_TECNICA.md`.
- [x] **Guía de desarrollo coherente con el código** — `GUIA_DESARROLLO.md` (corregida: sin patrones inexistentes).

## Pruebas

- [x] **`Tfu5Api.http` actualizado** y alineado con los endpoints reales (flujo ejecutable en orden).
- [~] **`Tfu5Api.http` probado en vivo** — pendiente de ejecutar con el backend corriendo.

## Git / Entrega (acciones del autor — NO ejecutadas por pedido del usuario)

- [x] **Git status revisado** — rama `feature/backend-api`; todo el backend está como *untracked*.
- [ ] **Cambios commiteados** — ⚠️ PENDIENTE. El backend NO está commiteado.
- [ ] **Cambios pusheados** — ⚠️ PENDIENTE. `origin` no contiene el backend todavía.
- [ ] **Link de GitHub listo para entregar** — requiere commitear y pushear primero.

## Comandos para cerrar la entrega (ejecutar manualmente cuando corresponda)

```bash
# 1) Verificar que compila y corre (en máquina con .NET 10 SDK)
dotnet restore
dotnet build
dotnet run            # luego abrir http://localhost:5083/swagger

# 2) Cuando esté validado, versionar (ejemplo)
git add .
git commit -m "Backend API REST de dominio + documentación de defensa (UT5/6)"
git push -u origin feature/backend-api
# y abrir PR hacia master (o mergear) para que el remoto tenga el backend
```
