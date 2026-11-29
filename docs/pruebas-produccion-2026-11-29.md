# Humo de producción 1.7.14 (2026-11-29)

**Servicio:** `centrofitgymservice` en 1.7.14, healthy.  
**Base:** `GymManager` (sin socios antes de la prueba).  
**Objetivo:** validar alta con plan, pago/renovación, acceso manual y línea de tiempo de D en producción, con datos temporales.

## 1. Datos de prueba

- Usuario temporal `qa.smoke` (OWNER, MFA desactivado), creado solo para el humo.
- Socio **1501** `Humo Produccion` / `qa.humo@example.com`, plan **Mensual**.

## 2. Resultado

1. **Alta con plan** → evento `created`: `— → 2026-12-29`, motivo `Alta con plan`, usuario `QA Humo`.
2. **Renovación con pago** → evento `renewed`: `2026-12-29 → 2027-01-28`, **$500.00 MXN**, motivo `Pago cash`, usuario `QA Humo`.
3. **Acceso manual** → `granted`, tipo `manual`, dispositivo `reception`, autorizado por `920001`; registrado en `GYM_ACCESS_LOG`.
4. **Línea de tiempo** (`GET /api/members/1501/memberships`): devolvió los dos eventos con fechas, plan, importe y usuario.
5. **Pago** en `GYM_PAYMENTS`: 1 registro de $500.00.

## 3. Limpieza

Se eliminaron en una transacción:

- eventos de membresía, pago, créditos, acceso, facturas, membresía y socio 1501;
- sesiones y usuario `qa.smoke`.

Verificación posterior: **0** socios, **0** membresías, **0** pagos, **0** accesos, **0** eventos; **1** usuario (owner). La tabla `GYM_MEMBERSHIP_EVENTS` permanece con su esquema.

## 4. Resultado

**Humo aprobado.** Alta, cobro, acceso y D funcionan en producción con 1.7.14. No quedaron datos de prueba.
