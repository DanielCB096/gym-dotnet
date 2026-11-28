# Despliegue 1.7.9 → 1.7.13 en producción (2026-11-28)

**Equipo:** PC de producción (`DANIELCB`).  
**Servicio:** `centrofitgymservice` (`C:\Program Files\Centro Fit\GymService`).  
**Base:** `GymManager` en `localhost:1433` (SQL Server Express, FULL).  
**Ventana:** 2026-11-28, 09:05–09:09 (hora local).  
**Resultado:** **desplegado y healthy**; 1.7.9 → 1.7.13.

## 1. Paquete

- `artifacts/GymService-1.7.13-win-x64.msi` (50,679,101 bytes, compilado 2026-11-25).
- SHA-256: `E58A5F931ECFABC96E5A6EEB08EDE880A384360E2AEE3729CE532ED48B5B6405`.
- El MSI **no incluye D (historial de membresía)**: se compiló antes de esa rama. D queda para 1.7.14.

## 2. Preflight

- Servicio en 1.7.9, healthy, cuenta `NT SERVICE\centrofitgymservice`, inicio automático (retrasado), dependencia `MSSQLSERVER`.
- Acciones de error: reiniciar a los 60/120/180 s.
- Certificado `C:\ProgramData\GymService\certs\gymservice.pfx` (CN `192.168.100.53`, CA `GymService LAN Root CA`).
- Espacio libre: C: 318.6 GB, D: 926.6 GB.
- Conteos previos: 41 tablas `GYM_*`; 0 socios, 0 membresías, 0 pagos, 0 accesos, 0 ventas; 1 usuario, 3 planes, 27 permisos, 2 kioscos.

## 3. Respaldo y rollback

- Respaldo completo con `CHECKSUM` y `RESTORE VERIFYONLY` correcto:
  - `D:\GymBackups\deploy-1.7.13-20261128\GymManager_pre_1.7.13.bak` (12.4 MB).
  - Copia temporal en `C:\Users\PC\AppData\Local\Temp\opencode\GymManager_pre_1.7.13.bak`.
- Carpeta de rollback: `D:\GymRollback\20261128_pre_1.7.13\`
  - `app\` (430 archivos, 141.8 MB) con la instalación 1.7.9 completa.
  - `certs\` con el PFX.
  - `servicio-qc.txt`, `servicio-qfailure.txt` y `msi-1.7.13.log`.

## 4. Instalación

1. `Stop-Service centrofitgymservice` (estado `Stopped`).
2. Respaldo completo de `GymManager` y verificación.
3. `msiexec /i GymService-1.7.13-win-x64.msi /qn /norestart /l*v ...` → **exit 0**.
4. Verificación posterior:
   - `GymService.exe` **1.7.13.0** (producto `1.7.13+d28089b`).
   - `appsettings.json` idéntico al previo (mismo SHA-256).
   - Ruta, cuenta de servicio, dependencias y acciones de error sin cambios.
   - Certificado y `wwwroot` presentes.
5. `Start-Service centrofitgymservice` → `Running`.

## 5. Humo

- `/health` **200**: 14/14 módulos, base healthy, Kestrel healthy, versión **1.7.13**.
- `GYM_PERMISSIONS` incluye `audit.view`.
- 41 tablas `GYM_*`; sin diferencias de esquema en el arranque.
- `/api/members` y `/api/audit` sin token → **401**.
- Login con usuario inexistente → **401**.
- Panel `https://192.168.100.53:5055/` → **200** y pantalla de login renderizada.
- Conteos posteriores iguales a los previos (0 socios, 0 membresías, 0 pagos, 0 accesos, 0 ventas).
- Tareas de respaldo `GymService-Full`, `GymService-Log`, `GymService-Offsite` y `GymService-RestoreVerify` con último resultado **0** y siguientes ejecuciones programadas.

**Pendiente de humo con credenciales:** login real del owner con MFA, acceso de socio y pago de prueba. No se crearon socios ni pagos de prueba en producción; la base no tiene socios actualmente.

## 6. Rollback disponible

Si hiciera falta: detener el servicio, restaurar `GymManager` desde el `.bak`, volver a `D:\GymRollback\20261128_pre_1.7.13\app` y arrancar. El respaldo se tomó con el servicio detenido, así que no se pierden escrituras posteriores al respaldo salvo las ocurridas durante la ventana.
