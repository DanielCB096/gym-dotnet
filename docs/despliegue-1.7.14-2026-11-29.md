# Despliegue 1.7.14 en producción (2026-11-29)

**Equipo:** PC de producción (`DANIELCB`).  
**Servicio:** `centrofitgymservice`.  
**Base:** `GymManager` en `localhost:1433`.  
**Ventana:** 2026-11-29, 09:59:45–10:00:28.  
**Resultado:** **1.7.14 healthy**; incluye D y el arreglo TOTP Base32.

## 1. Paquete

- `artifacts/GymService-1.7.14-win-x64.msi` (48.35 MB).
- SHA-256 final: `E4BA7FE0AF710FC2395670ECE7A4C59B04D88E57FEE17F618BA324D0AF87FB01`.
- Compilado desde `main` (`a5fffb0`): D + MFA Base32 + 142 pruebas.

## 2. Preflight y respaldo

- Servicio previo: 1.7.13 healthy; 41 tablas `GYM_*`; 0 socios, 0 membresías, 0 pagos, 0 accesos, 0 ventas.
- Rollback: `D:\GymRollback\20261129_pre_1.7.14\` con la instalación 1.7.13, certificados, configuración del servicio y hash de `appsettings`.
- Respaldo: `D:\GymBackups\deploy-1.7.14-20261129\GymManager_pre_1.7.14.bak`, con `CHECKSUM` y `RESTORE VERIFYONLY` correcto.

## 3. Instalación

1. Se detuvo el servicio.
2. Se tomó y verificó el respaldo.
3. `msiexec /i ... /qn /norestart` → exit **0**.
4. `appsettings.json` conservado (hash previo = posterior).
5. Servicio arrancado: `Running`.

## 4. Verificación

- `/health` **200**, versión **1.7.14**, 14/14 módulos, base healthy.
- 42 tablas `GYM_*`: se creó `GYM_MEMBERSHIP_EVENTS` (D).
- `audit.view` presente.
- Conteos iguales: 0 socios, 0 membresías, 0 pagos, 0 accesos, 0 ventas.
- Ruta, cuenta `NT SERVICE\centrofitgymservice`, dependencias y acciones de error sin cambios.
- Sin errores en el log de arranque.
- **Humo de producción (2026-11-29):** socio temporal, alta con plan, pago/renovación, acceso manual y línea de tiempo de D; datos eliminados. Ver [`pruebas-produccion-2026-11-29.md`](pruebas-produccion-2026-11-29.md).

## 5. Incidente: panel 404 tras el primer MSI

- El primer MSI se generó con `build-msi.ps1 -SkipFrontend` y quedó **sin `wwwroot/index.html`**; el servicio respondía `/health` pero `/`, `/members` y `/security` daban **404**.
- Corrección: se copió `GymServiceFront/dist` a `C:\Program Files\Centro Fit\GymService\wwwroot` con permisos de administrador y se reinició el servicio.
- Verificación: `/`, `/security` y `/members` → **200**.
- Se reconstruyó el MSI **con frontend completo** (48.35 MB, hash final de la sección 1) para que una instalación futura no repita el problema. El binario instalado ya es 1.7.14.

## 6. MFA

- El owner completó la reconfiguración a las **10:20:55**: `MFA_ENABLED=1`, secreto **Base32 de 32 caracteres** y **10 códigos nuevos**; los 8 códigos anteriores quedaron inválidos.
- **Verificado (2026-11-29 10:23):** el owner cerró sesión y entró con el código de la app; sesión `6001` creada y **10 códigos intactos**. MFA corregido y cerrado.
- Validación previa en staging: [`pruebas-staging-2026-11-29.md`](pruebas-staging-2026-11-29.md).

## 7. Rollback

Detener el servicio, restaurar `GymManager` desde el `.bak`, volver a `D:\GymRollback\20261129_pre_1.7.14\app` (1.7.13) y arrancar. El respaldo se tomó con el servicio detenido.
