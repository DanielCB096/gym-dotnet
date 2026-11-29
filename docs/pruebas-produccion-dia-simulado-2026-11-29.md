# Simulación de día real en producción (2026-11-29)

**Servicio:** 1.7.15, healthy.  
**Objetivo:** crear un día con socios, planes, cobros, accesos, congelamiento, cancelación, caja y reportes; observar el comportamiento real y las fricciones de mostrador.  
**Datos:** temporales; se eliminaron al terminar.

## 1. Escenario creado

| Socio | Plan | Cobro | Situación |
|---|---|---|---|
| Ana Sofía Ramírez | Mensual | $500 efectivo | Activa, acceso concedido |
| Carlos Mendoza | Trimestral | $1,350 tarjeta | Activo, acceso concedido |
| María Fernanda López | Mensual | $500 transferencia | Activa, acceso por código |
| Jorge Alberto Ruiz | Anual | $4,800 efectivo | Activo |
| Lucía Torres | Mensual | $500 efectivo | Congelada 7 días y reanudada |
| Diego Hernández | Mensual | $500 efectivo | Vencida |
| Valeria Castillo | Mensual | $500 efectivo | Cancelada; crédito $500 |
| Roberto Sánchez | Sin plan | — | Sin membresía |
| Sofía Herrera | Mensual | $500 efectivo | Activa |

- Caja abierta con fondo $0.
- Cierre contado **$7,295** contra esperado **$7,300**: diferencia **-$5**.
- Reportes de miembros, membresías, asistencias y caja exportados a Excel (HTTP 200, archivos válidos).

## 2. Lo que funcionó

- Alta de socios y asignación de planes con métodos cash/card/transfer.
- Historial D con `created`, `renewed`, `frozen`, `resumed`.
- Congelamiento de 7 días → vencimiento `2027-01-28 → 2027-02-04`.
- Cancelación con crédito de $500.
- Acceso por código para una membresía activa.
- Cierre de caja con esperado, contado y diferencia correctos.
- Reportes Excel con datos reales del día.

## 3. Hallazgos

### A. El acceso manual deja entrar a vencidos, cancelados y sin plan

`POST /api/access/manual` registra `granted` sin validar la membresía. En la UI, **Logs de acceso → Acceso manual** permite elegir a Diego (vencido), Valeria (cancelada) o Roberto (sin plan) y registrar la entrada con un motivo. El desplegable solo muestra nombre y correo, sin estado.

- **Riesgo:** una recepcionista puede conceder acceso a cualquier socio sin advertencia; el registro queda como `manual/granted`.
- **Evidencia:** 3 accesos manuales concedidos a Diego, Valeria y Roberto.
- **Recomendación:** si el override es intencional, mostrar el estado y pedir confirmación explícita; si no, validar membresía antes de conceder.

### B. No hay controles de congelar/reanudar en la UI

El backend y el historial funcionan, pero el modal de membresía no tiene botones para congelar o reanudar. La función solo es accesible por API.

- **Riesgo:** recepción no puede usar la regla 7–30 sin ayuda técnica.
- **Recomendación:** agregar “Congelar” y “Reanudar” al modal, con fechas, validación y confirmación.

### C. Reportes sin permiso granular

Un usuario **STAFF** (13 permisos, sin `finance.view` ni acceso a caja) recibe **200** en:

- `/api/reports/cash/excel`
- `/api/reports/sales/excel`
- `/api/reports/memberships/excel`
- `/api/reports/kardex/excel`
- `/api/reports/attendance/excel`

Mientras que `/api/finance/summary` y `/api/cash-sessions` le responden **403**. El controlador de reportes solo valida autenticación, no un permiso específico.

- **Riesgo:** un recepcionista puede exportar el reporte de caja aunque no pueda abrir caja.
- **Recomendación:** exigir `reports.view` y, para caja/finanzas, un permiso adicional (`finance.view` o `cash.view`); probar la matriz rol×reporte.

### D. Fricción menor de mostrador

- El desplegable de acceso manual no muestra el estado del socio.
- El cierre de caja no pide confirmación adicional al registrar una diferencia negativa; lo muestra después de cerrar.
- La búsqueda por nombre funciona, pero no se probó con acentos porque los datos se capturaron sin ellos.

## 4. Limpieza

Se eliminaron los 9 socios, membresías, pagos, eventos, accesos, códigos, crédito, caja y usuarios temporales. Conteos finales: 0 socios, 0 membresías, 0 pagos, 0 accesos, 0 cajas, 1 usuario (`owner`).
