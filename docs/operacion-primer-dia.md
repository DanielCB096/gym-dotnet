# Operación — primer día real (Centro Fit)

**Versión:** 1.7.16  
**Uso:** abrir el gimnasio, registrar al primer socio real y cerrar el día sin datos de prueba.  
**Regla:** si algo falla, no se inventan datos ni se edita la base a mano; se corrige desde el panel o se restauran los respaldos.

## 1. Antes de abrir

- [ ] Servicio `centrofitgymservice` en **Running**.
- [ ] `/health` responde **200** y versión **1.7.16**.
- [ ] Panel abre en `https://192.168.100.53:5055/`.
- [ ] Último respaldo completo con resultado **0** y offsite reciente.
- [ ] Fondo de caja contado y turno abierto en **Caja**.

## 2. Primer socio real

1. **Miembros → Nuevo miembro**: nombre, apellido, correo, teléfono y plan.
2. Verificar el **vencimiento** calculado y la forma de pago.
3. Guardar y revisar:
   - [ ] Aparece en la lista como **Activo**.
   - [ ] **Membresía → Historial** muestra el alta.
   - [ ] **Recibo** se genera y se envía/imprime.
4. Probar un acceso:
   - [ ] Código desde el kiosco/recepción, o
   - [ ] Acceso manual solo si es una excepción autorizada.
5. Anotar el folio del recibo y el importe en el control del día.

## 3. Durante el día

- **Renovar:** Miembros → Membresía → Renovar; confirmar vencimiento e importe.
- **Congelar:** Miembros → Membresía → Congelar; 7–30 días; al reanudar se suman los días reales.
- **Cancelar:** Miembros → Cancelar membresía; motivo obligatorio; revisar el crédito generado.
- **Acceso manual:** solo dueño/encargado con `access.override`; motivo y confirmación. No usarlo como entrada normal.
- **Caja:** cada cobro en efectivo debe quedar en el turno abierto; tarjeta y transferencia no cuentan como efectivo.

## 4. Cierre del día

- [ ] Contar el efectivo físico.
- [ ] **Caja → Cerrar caja**: capturar el contado y una nota si hay diferencia.
- [ ] Revisar esperado vs contado; investigar diferencias antes de cerrar.
- [ ] Verificar que el respaldo del día terminó con resultado **0**.
- [ ] Revisar **Reportes** del día (caja, miembros, asistencias) si se necesitan.
- [ ] Guardar recibos y notas del turno.

## 5. Roles

- **OWNER:** todo, incluidos caja, finanzas, auditoría, usuarios y accesos excepcionales.
- **STAFF:** socios, accesos, clases, rutinas, fisio y reportes de miembros/asistencias. No ve caja, ventas, inventario ni finanzas.
- **CASHIER / ADMIN:** según la matriz; si reception necesita caja, crear el usuario con el rol adecuado, no compartir el owner.

## 6. Si algo falla

| Síntoma | Qué revisar |
|---|---|
| No abre el panel | Servicio detenido, `wwwroot` incompleto o certificado |
| No entra el owner | MFA: usar código de la app o un código de respaldo |
| Acceso denegado a un socio activo | Vencimiento, estado de membresía o límite diario |
| El acceso manual no deja entrar | Es una excepción: confirmar estado y casilla de excepción |
| La caja no cuadra | Pagos en efectivo del turno, fondo inicial y notas |
| Reporte 403 | El rol no tiene el permiso del tipo de reporte |

## 7. Respaldos y rollback

- Respaldos: `D:\GymBackups`.
- Rollback de la versión: `D:\GymRollback\20261129_pre_1.7.16` (1.7.15).
- No restaurar ni borrar la base sin respaldo verificado y autorización del dueño.

## 8. Pendiente conocido

- Al cerrar caja con faltante, el sistema muestra la diferencia pero **no pide una confirmación adicional** antes de cerrar. Anotado para una versión futura.
