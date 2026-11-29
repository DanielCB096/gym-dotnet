# Despliegue 1.7.15 en producción (2026-11-29)

**Servicio:** `centrofitgymservice`.  
**Base:** `GymManager` en `localhost:1433`.  
**Ventana:** 2026-11-29, 12:37:05–12:37:47.  
**Resultado:** **1.7.15 healthy**; congelamiento con extensión validado en producción.

## 1. Paquete

- `artifacts/GymService-1.7.15-win-x64.msi` (48.36 MB).
- SHA-256: `5B5D426C950646AC5108AC0495EA9EF1BC80E5FD4B2C60953B1662628C761D0E`.
- Incluye `wwwroot/index.html` (7 archivos de frontend); se compiló con frontend completo.

## 2. Preflight y respaldo

- Servicio previo: 1.7.14 healthy; 42 tablas; 0 socios, 0 membresías, 0 pagos, 0 accesos.
- Rollback: `D:\GymRollback\20261129_pre_1.7.15\` con la instalación 1.7.14, certificados, configuración y hash de `appsettings`.
- Respaldo: `D:\GymBackups\deploy-1.7.15-20261129\GymManager_pre_1.7.15.bak`, `CHECKSUM` y `RESTORE VERIFYONLY` correcto.

## 3. Instalación y verificación

1. Servicio detenido.
2. Respaldo verificado.
3. `msiexec /i ... /qn /norestart` → exit **0**.
4. `appsettings.json` conservado (hash previo = posterior).
5. Servicio `Running`; `/health` **200**, versión **1.7.15**, 14/14 módulos.
6. 42 tablas, `audit.view`, panel con `index.html`; ruta y cuenta de servicio sin cambios.
7. Sin errores en el log de arranque.

## 4. Congelamiento en producción

Socio temporal 2001, plan Mensual, vencimiento `2026-12-29`:

1. Congelar `2026-11-22 → 2026-11-29` (7 días) → OK.
2. Reanudar → `daysExtended=7`, vencimiento **2027-01-05**.
3. Eventos:
   - `frozen`: `2026-12-29 → 2026-12-29`, detalle `dias=7`.
   - `resumed`: `2026-12-29 → 2027-01-05`, detalle `dias=7;plan=7`.
4. Membresía `active`, fechas de congelamiento en `NULL`.

**Limpieza:** se eliminaron socio, membresía, eventos y usuario temporal. Conteos finales: 0 socios, 0 membresías, 0 pagos, 0 accesos, 0 eventos; solo `owner`, MFA activo con 10 códigos.

## 5. Rollback

Detener el servicio, restaurar `GymManager` desde el `.bak`, volver a `D:\GymRollback\20261129_pre_1.7.15\app` (1.7.14) y arrancar.
