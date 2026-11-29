# Pruebas de staging — 1.7.14 (2026-11-29)

**Equipo:** PC con SQL Server local.  
**Producción:** `centrofitgymservice` en **1.7.13**, healthy; no se tocó.  
**Base de staging:** `GymManager_Staging`, restaurada de un respaldo `COPY_ONLY` de producción (schema 1.7.13).  
**Objetivo:** validar el arreglo TOTP Base32 de MFA antes de desplegar 1.7.14.

## 1. Paquete

- Rama **`fix/mfa-totp-base32`**, commit `da94fdc`.
- Build: **0 errores**.
- Pruebas: **142/142** (4 nuevas: vector RFC 6238, Base32, compatibilidad Base64 y longitud).
- MSI: `artifacts/GymService-1.7.14-win-x64.msi` (48.37 MB).

## 2. Migración

- Respaldo de producción con `COPY_ONLY` + `CHECKSUM` y `RESTORE VERIFYONLY` correcto.
- Restaurado como `GymManager_Staging` (41 tablas `GYM_*`, schema 1.7.13).
- Primer arranque de 1.7.14:
  - `/health` **200**, versión **1.7.14**.
  - 42 tablas `GYM_*`: se creó `GYM_MEMBERSHIP_EVENTS` (D) con sus índices.
  - Sin errores de migración.

## 3. MFA Base32 de punta a punta

Usuario temporal `qa.mfa` (OWNER, MFA desactivado) solo en staging:

1. `POST /api/auth/mfa/setup` devolvió:
   - `secret` de **32 caracteres Base32** (`^[A-Z2-7]{32}$`).
   - `totpUri` `otpauth://totp/...` con ese secreto.
   - **10** códigos de respaldo.
2. Se calculó el TOTP con una implementación independiente (HMAC-SHA1, 30 s, 6 dígitos).
3. `POST /api/auth/mfa/verify` con el código → **MFA activado correctamente**; `MFA_ENABLED=1`.
4. Login con contraseña → `requiresMfa=true` y `mfaToken`.
5. `POST /api/auth/mfa/login` con un código calculado → **token de sesión**, rol OWNER.

**Resultado:** el secreto Base32 es compatible con el flujo estándar de apps de autenticación y el login en dos pasos funciona. La compatibilidad con secretos Base64 existentes está cubierta por pruebas unitarias (`Decode_Keeps_Legacy_Base64Url_Compatibility`).

## 4. Limpieza

- App de staging detenida.
- `GymManager_Staging` eliminada.
- Temporales y respaldo de staging eliminados.
- Servicio de producción sigue en 1.7.13, healthy.

## 5. Siguiente

1. Fusionar `fix/mfa-totp-base32` a `main` (incluye D y el arreglo TOTP).
2. Desplegar 1.7.14 en producción en una ventana con UAC.
3. En **Seguridad → MFA**, desactivar (con un código de respaldo), volver a activar y escanear el QR nuevo; guardar los 10 códigos.
4. Verificar un login completo con la app y con un código de respaldo.
