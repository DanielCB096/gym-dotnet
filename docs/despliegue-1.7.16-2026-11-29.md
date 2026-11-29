# Despliegue 1.7.16 en producción (2026-11-29)

**Servicio:** `centrofitgymservice`.  
**Base:** `GymManager` en `localhost:1433`.  
**Ventana:** 2026-11-29, 14:46:04–14:46:50.  
**Resultado:** **1.7.16 healthy**; hallazgos del día real corregidos.

## 1. Paquete

- `artifacts/GymService-1.7.16-win-x64.msi` (48.34 MB).
- SHA-256: `7413F9FA369DB05020A9A138C8015D79851D43B5773017A032F3B9E6B58F7671`.
- Incluye `wwwroot/index.html` (7 archivos de frontend).

## 2. Preflight y respaldo

- Servicio previo: 1.7.15 healthy; 0 socios, 0 membresías, 0 pagos.
- Rollback: `D:\GymRollback\20261129_pre_1.7.16\` con la instalación 1.7.15, certificados, configuración y hash de `appsettings`.
- Respaldo: `D:\GymBackups\deploy-1.7.16-20261129\GymManager_pre_1.7.16.bak`, `CHECKSUM` y `RESTORE VERIFYONLY` correcto.

## 3. Instalación y verificación

1. Servicio detenido.
2. Respaldo verificado.
3. `msiexec /i ... /qn /norestart` → exit **0**.
4. `appsettings.json` conservado.
5. Servicio `Running`; `/health` **200**, versión **1.7.16**, 14/14 módulos.
6. 42 tablas, panel con `index.html`; ruta y cuenta de servicio sin cambios.

## 4. Verificación de las correcciones

- **Acceso manual** de un socio vencido:
  - sin `force` → **400** y no registra;
  - con `force` → **200**, `override=true` y entrada auditada.
- **STAFF:** caja, ventas e inventario → **403**; miembros y asistencias → **200**; listado de programados → **200** filtrado.
- **OWNER:** caja → **200**.
- UI validada en staging: Congelar/Reanudar, advertencia de acceso excepcional y exportaciones filtradas.

**Limpieza:** socio, membresía, eventos, accesos y usuarios temporales eliminados. Conteos finales: 0 socios, 0 membresías, 0 pagos, 0 accesos; solo `owner` con MFA y 10 códigos.

## 5. Rollback

Detener el servicio, restaurar `GymManager` desde el `.bak`, volver a `D:\GymRollback\20261129_pre_1.7.16\app` (1.7.15) y arrancar.
