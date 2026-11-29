# Pruebas de staging — hallazgos del día real (2026-11-29)

**Rama:** `fix/hallazgos-dia-real`.  
**Versión:** 1.7.16.  
**Base:** `GymManager_Staging` restaurada de producción 1.7.15.  
**Objetivo:** validar acceso manual, congelar/reanudar en UI y permisos de reportes.

## 1. Backend

- **174/174** pruebas y build 0 errores.
- Acceso manual de un socio vencido:
  - sin `force` → **400** con `requiresOverride=true`; no registra entrada;
  - con `force=true` → **200**, `override=true`, entrada auditada.
- Reportes con usuario **STAFF**:
  - caja, ventas e inventario → **403**;
  - miembros y asistencias → **200**;
  - programar un reporte de caja → **403**.
- Reportes con **OWNER**: caja → **200**.

## 2. UI

- **Congelar:** el modal muestra “Congelar membresía”, abre fechas y confirma; el socio pasa a **Congelada**.
- **Reanudar:** el modal muestra “Reanudar membresía” y pide confirmación; el socio vuelve a **Activo**.
- **Acceso manual:** el desplegable muestra el estado (`Vencida`, `Activa`, etc.); si no hay membresía vigente, aparece la advertencia y la casilla “Confirmo el acceso excepcional”. Sin la casilla, el botón queda deshabilitado.
- **STAFF:** no ve el botón “Acceso manual” y en Reportes solo aparecen Miembros, Asistencia y Membresías; no Caja, Ventas, Inventario ni Kardex.

## 3. Nota

Los reportes programados ahora filtran listado y borrado por el permiso del tipo; la creación ya validaba. Esa última parte se verificó por build y pruebas, no se repitió el recorrido completo en staging.

## 4. Limpieza

App detenida, `GymManager_Staging` eliminada y temporales borrados. Producción siguió en 1.7.15, healthy, sin datos.
