# Pruebas de staging — 1.7.13 e historial de membresía (2026-11-28)

**Equipo:** PC con SQL Server local (`MSSQLSERVER`, puerto 1433).  
**Servicio de producción:** `centrofitgymservice` en **1.7.9**, healthy.  
**Base de staging:** `GymManager_Staging`, restaurada desde `D:\GymBackups\GymManager_20261128_081015.bak` (42 tablas).  
**Regla:** no se tocó `GymManager` ni el servicio de producción.

## 1. Paquete 1.7.13

- Se extrajo `artifacts/GymService-1.7.13-win-x64.zip` a una carpeta temporal.
- Se copió `appsettings.json` de la instalación y se apuntó a `GymManager_Staging`.
- Se ejecutó en consola en el puerto **5056** con `WebServer__Urls=http://localhost:5056`.
- `/health` respondió **200**:
  - `readiness.version = 1.7.13`
  - base healthy, 14/14 módulos, Kestrel healthy.
- Migración aditiva aplicada en staging:
  - 42 tablas.
  - Permiso `audit.view` presente en `GYM_PERMISSIONS`.
- Endpoints sin token:
  - `/api/audit` → **401**
  - `/api/members` → **401**
- Sin errores en el log de la instancia.

**Resultado:** el binario 1.7.13 arranca y migra correctamente sobre una copia de producción.

## 2. Historial de membresía (D)

- Rama **`feat/membership-history-reapply`** creada desde `main` (`3271bcf`).
- Se revirtió el revert `a742fa1` (`c862a5c`), reaplicando la tabla, eventos, endpoint y UI.
- Grafo actualizado en `c11739f`.
- Build: **0 errores** (129 advertencias preexistentes).
- Pruebas: **138/138**.
- Instancia de staging en puerto **5057** contra `GymManager_Staging`:
  - `/health` **200**, versión **1.7.13**.
  - 43 tablas.
  - Tabla `GYM_MEMBERSHIP_EVENTS` creada con:
    - `ID`, `MEMBER_ID`, `MEMBERSHIP_ID`, `EVENT_TYPE`, `EVENT_AT`, `PLAN_ID`, fechas, importe, moneda, `PAYMENT_ID`, motivo, usuario, `SOURCE`, `DETAILS` y columnas de auditoría.
    - Índices: `GYM_MEMBERSHIP_EVENTS_PK`, `IX_..._MEMBER`, `IX_..._MEMBERSHIP`, `IX_..._AT`, `IX_..._TYPE`.
  - No se creó trigger de inmutabilidad; la protección es por código. El diseño dice “triggers”; queda como diferencia a decidir.

**Resultado:** D compila, pasa pruebas y su esquema se crea correctamente en staging.

### 2.1 Prueba viva en staging (UI y API)

- Usuario temporal `qa.historial` (OWNER, MFA desactivado) creado solo en `GymManager_Staging` para la prueba. La contraseña temporal no se guarda en el repositorio.
- **Socio 1501 (QA Historial):** dos renovaciones consecutivas sobre la misma membresía:
  - 28/12/2026 → 27/01/2027, $500.00, motivo `Pago cash`.
  - 27/01/2027 → 26/02/2027, $500.00, motivo `Pago cash`.
- **Socio 2001 (QA Alta):** flujo completo sobre una membresía:
  - Alta con plan → evento `created` (— → 28/12/2026).
  - Renovación → `renewed` (28/12/2026 → 27/01/2027, $500.00, `Pago cash`).
  - Congelar 28/11/2026–05/12/2026 → `frozen`; reanudar → `resumed`.
  - Cancelar con motivo `Prueba D: cancelacion QA` → `cancelled` (27/01/2027 → —, $500.00).
  - Reasignar con el crédito de $500 → nueva membresía 502 con evento `created` (— → 28/12/2026, importe 0.00).
- **UI:** `Miembros → Membresía → Historial` mostró los eventos en orden descendente con fecha y hora, plan, vencimiento anterior/nuevo, importe, motivo y usuario (`Por QA Historial`). Etiquetas verificadas: **Alta**, **Renovación**, **Congelada**, **Reanudada**, **Cancelada**.
- **Corrección aplicada:** el alta con plan no escribía evento `created`; ahora se inserta en la misma transacción que la membresía (`MembersModule.cs`). Las membresías creadas antes del arreglo no tienen ese evento.
- **Hallazgo (no bloquea D):** congelar y reanudar no recorren `END_DATE`; los días congelados no se compensan. Queda como decisión de negocio pendiente.
- **Pruebas:** 138/138; build 0 errores.

**Resultado:** el flujo vivo de D pasa en staging y la línea de tiempo coincide con la base.

## 3. Pendiente para cerrar D

1. Backfill marcado `source=backfill` y reporte de calidad.
2. Probar que un fallo al escribir el evento revierte la operación.
3. Revisar compatibilidad cuando no hay eventos.
4. Decidir si se agrega trigger de inmutabilidad o se documenta la protección por código.
5. Decidir si el congelamiento debe recorrer el vencimiento.

## 4. Limpieza

- Se detuvieron las instancias de staging.
- Se eliminó `GymManager_Staging` después de registrar la evidencia.
- No se modificó la base de producción ni el servicio 1.7.9.
- **Incidente durante la limpieza:** el filtro `Get-Process -Name GymService` detuvo también el proceso del servicio de producción. Se reinició `centrofitgymservice`; quedó `Running` y `/health` respondió healthy en 1.7.9. No hubo cambios en su binario ni en su base.

## 5. Siguiente paso

1. Desplegar **1.7.13** en producción en una ventana con UAC, siguiendo `release-1.7.13.md`.
2. D ya pasó la prueba viva: fusionar `feat/membership-history-reapply` a `main` (hecho) y preparar el backfill marcado.
3. Después, evaluar C1 en modo sombra (`feat/collections-shadow`).
