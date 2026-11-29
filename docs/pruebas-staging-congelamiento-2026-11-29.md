# Pruebas de staging — congelamiento con extensión (2026-11-29)

**Rama:** `feat/congelamiento-extiende-vencimiento`.  
**Versión:** 1.7.15.  
**Base:** `GymManager_Staging`, restaurada de producción 1.7.14.  
**Objetivo:** validar que al reanudar se recorra el vencimiento por los días realmente congelados, con límites 7–30.

## 1. Implementación

- `MembershipFreezePolicy`: ventana planeada de **7–30 días**; extensión por días reales, sin prorrateo; si se reanuda antes, solo se abonan los días pausados.
- `FreezeMembership`: exige membresía activa y valida la ventana.
- `ResumeMembership`: exige membresía congelada, calcula días reales, actualiza `END_DATE` y registra el evento con vencimiento anterior/nuevo.
- Pruebas: **150/150** (8 nuevas: rangos, extensión y días reales).

## 2. Escenario válido

Socio 2001, plan Mensual, vencimiento `2026-12-29`.

1. Congelar `2026-11-22` → `2026-11-29` (7 días) → **OK**.
2. Reanudar → `daysExtended=7`, nuevo vencimiento **2027-01-05**.
3. `GYM_MEMBERSHIPS.END_DATE` = `2027-01-05`, estado `active`, fechas de congelamiento en `NULL`.
4. Eventos:
   - `frozen`: `2026-12-29 → 2026-12-29`, detalle `dias=7`.
   - `resumed`: `2026-12-29 → 2027-01-05`, detalle `dias=7;plan=7`.

## 3. Validaciones

- Congelamiento de **6 días** → **400** con mensaje de mínimo 7; la membresía sigue activa.
- Congelamiento de 7 días y reanudación inmediata → `daysExtended=0`; el vencimiento **no cambia** (no se abonan días no pausados).

## 4. Limpieza

- App de staging detenida.
- `GymManager_Staging` eliminada.
- Temporales y respaldo de staging eliminados.
- Producción sigue en **1.7.14**, healthy; MFA activo con 10 códigos; 0 socios.

## 5. Siguiente

Empaquetar 1.7.15 y desplegar en una ventana con UAC. Después, probar en producción un congelamiento de 7 días y su reanudación.
