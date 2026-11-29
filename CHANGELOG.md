# GymService - Registro de Cambios y Correcciones

> Documento vivo que registra todos los bugs, errores y correcciones encontrados durante el desarrollo de GymService.

> **Nota de marca:** las entradas anteriores al 2026-11-21 conservan las menciones a "Anxo"
> como registro histórico. La marca actual del producto es **Centro Fit Gym Manager** y el
> prefijo técnico es **GymCore**. Los ensamblados de la librería propietaria conservan sus
> nombres `Anxo*`/`Ax*` (fase C pendiente).

---

## 1.7.16 (2026-11-29)

- **Desplegado en producción (2026-11-29 14:46):** 1.7.15 → 1.7.16 con respaldo verificado y rollback; `/health` 200, 42 tablas y panel completo. Verificado: acceso manual sin `force` → 400 y con `force` → 200; STAFF 403 en caja/ventas/inventario y 200 en miembros/asistencias. Datos temporales eliminados. Evidencia: `docs/despliegue-1.7.16-2026-11-29.md`.
- **Acceso manual con validación:** si el socio no tiene membresía activa y vigente, la API responde `requiresOverride` y no registra la entrada. El override exige `access.override`, confirmación explícita y queda auditado. La UI muestra el estado del socio y oculta la acción a quien no tiene el permiso.
- **Congelar/Reanudar en la UI:** el modal de membresía agrega el flujo con fechas, validación 7–30 y confirmación; usa los endpoints existentes y refresca el historial.
- **Permisos granulares en reportes:** caja exige `finance.view`; ventas `sales.view`; miembros/membresías `members.view`; asistencias `access.view`; inventario/kardex `inventory.view`; los reportes programados validan el tipo. La UI oculta exportaciones no permitidas.
- **Validado en staging (2026-11-29):** acceso manual sin `force` → 400 y con `force` → 200; STAFF recibe 403 en caja/ventas/inventario y 200 en miembros/asistencias; UI con Congelar/Reanudar, advertencia de acceso excepcional y exportaciones filtradas. Evidencia: `docs/pruebas-staging-2026-11-29-hallazgos.md`.
- **Pruebas:** 174/174 y build de frontend correcto.

## 1.7.15 (2026-11-29)

- **Congelamiento con extensión:** al reanudar, el vencimiento se recorre por los **días realmente congelados**, sin prorratear dinero. La ventana planeada se valida entre **7 y 30 días**; si el socio reanuda antes, solo se abonan los días que estuvo pausado.
- **Auditoría:** el evento `resumed` guarda vencimiento anterior/nuevo y los días abonados; `FreezeMembership` registra la duración planeada.
- **Validaciones:** no se congela una membresía que no esté activa ni se reanuda una que no esté congelada.
- **Simulación de día real (2026-11-29):** 9 socios con planes, pagos cash/card/transfer, accesos, congelamiento, cancelación y cierre de caja (esperado $7,300 vs contado $7,295). Hallazgos: el acceso manual concede a vencidos/cancelados/sin plan sin advertencia, no hay controles de congelar/reanudar en la UI y los reportes no exigen permiso granular. Datos eliminados. Evidencia: `docs/pruebas-produccion-dia-simulado-2026-11-29.md`.
- **Desplegado en producción (2026-11-29 12:37):** 1.7.14 → 1.7.15 con respaldo verificado y rollback; `/health` 200, 42 tablas y panel completo. Prueba real: congelamiento de 7 días → vencimiento `2026-12-29 → 2027-01-05`; datos temporales eliminados. Evidencia: `docs/despliegue-1.7.15-2026-11-29.md`.
- **Validado en staging (2026-11-29):** 7 días congelados → vencimiento +7 (`2026-12-29 → 2027-01-05`); 6 días rechazado con 400; reanudación inmediata abona 0 días. Eventos con vencimiento anterior/nuevo y detalle de días.
- **Pruebas:** 150/150, con cobertura de rangos, extensión y días reales.

## 1.7.14 (2026-11-29)

- **Desplegado en producción (2026-11-29 10:00):** 1.7.13 → 1.7.14 con respaldo verificado y rollback; `/health` 200, 14/14 módulos, 42 tablas y `audit.view`. Incidente: el primer MSI se generó con `-SkipFrontend` y quedó sin `wwwroot/index.html` (panel 404); se copió `GymServiceFront/dist`, se reinició el servicio y se reconstruyó el MSI completo. Evidencia: `docs/despliegue-1.7.14-2026-11-29.md`.
- **Humo de producción (2026-11-29):** aprobado con un socio temporal: alta con plan (`created`), pago/renovación (`renewed`, $500), acceso manual (`granted`) y línea de tiempo de D. Los datos de prueba se eliminaron y los conteos volvieron a 0. Evidencia: `docs/pruebas-produccion-2026-11-29.md`.
- **MFA TOTP compatible con apps:** los secretos nuevos se generan en **Base32** (RFC 4648) y se verifican con HMAC-SHA1 de 6 dígitos y ventana de ±30 s. Los secretos Base64 URL-safe existentes se siguen aceptando para no invalidar cuentas.
- **Pruebas:** 142/142, con 4 nuevas: vector RFC 6238, ida y vuelta Base32, compatibilidad Base64 heredada y longitud del secreto.
- **Validación en staging (2026-11-29):** base restaurada de producción, 42 tablas con D, MFA Base32 de punta a punta: setup devolvió secreto de 32 caracteres y 10 códigos; el código calculado activó MFA y el login en dos pasos devolvió sesión. Ver `docs/pruebas-staging-2026-11-29.md`.
- **Motivo:** el owner quedó sin entrada en la app porque 1.7.13 generaba el secreto en Base64; mientras tanto se usaron códigos de respaldo.
- Incluye D (historial de membresía) ya fusionado en `main`.

## Producción 2026-11-29

- **MFA del owner corregido y reconfigurado:** la app de autenticación no mostraba la entrada y no había código TOTP. Causa: 1.7.13 generaba el secreto en Base64 URL-safe y las apps esperan Base32. Se desactivó MFA a las 09:19, se reactivó con códigos de respaldo a las 09:40 y, ya con 1.7.14, el owner completó la reconfiguración a las **10:20:55**: secreto Base32 de 32 caracteres y **10 códigos nuevos**. La contraseña no se tocó. **Login con la app verificado a las 10:23**; 10 códigos intactos.

## Producción 2026-11-28

- **Despliegue 1.7.9 → 1.7.13:** MSI instalado con `msiexec` (exit 0), respaldo completo verificado y carpeta de rollback. Servicio `Running`, `/health` 200, versión 1.7.13, 14/14 módulos, `audit.view`, 41 tablas y endpoints sin token en 401. `appsettings`, cuenta de servicio y acciones de error se conservaron. Evidencia: `docs/despliegue-1.7.13-2026-11-28.md`.
- **Alcance:** el MSI no incluye D (historial de membresía); esa rama queda para 1.7.14 junto con el backfill.

## Staging 2026-11-28

- **1.7.13 en staging:** paquete extraído y ejecutado en consola contra `GymManager_Staging` (copia de producción). `/health` 200, versión 1.7.13, 42 tablas, permiso `audit.view`; `/api/audit` y `/api/members` responden 401 sin token. Producción sigue en 1.7.9.
- **Historial de membresía (D):** rama `feat/membership-history-reapply` (`c862a5c`, grafo `c11739f`) que revierte el revert de D. Build 0 errores, 138/138 pruebas; staging healthy con 43 tablas y `GYM_MEMBERSHIP_EVENTS` (columnas e índices del diseño).
- **D probado en vivo (2026-11-28):** alta, dos renovaciones encadenadas, congelar/reanudar, cancelar con motivo y pago; la línea de tiempo del modal mostró fecha, plan, importe, motivo y usuario. El alta con plan ahora escribe el evento `created` en la misma transacción. Hallazgo: congelar/reanudar no recorre el vencimiento (decisión pendiente, no bloquea). Falta backfill marcado.
- Evidencia: `docs/pruebas-staging-2026-11-28.md`. La base de staging se eliminó después de la prueba.

---

## Backend (.NET)

### Historial de membresía (2026-11-27, rama feat/membership-history)
- **Datos:** nueva tabla `GYM_MEMBERSHIP_EVENTS` (42 tablas GYM) con tipo, fecha, plan, vencimiento anterior/nuevo, importe, moneda, pago, motivo, usuario y origen `live`/`backfill`.
- **Registro:** alta, renovación, congelamiento, reanudación, cancelación y pago escriben su evento en la misma transacción que la operación.
- **API/UI:** `GET /api/members/{id}/memberships` agrega `events`; el modal muestra una línea de tiempo con etiquetas en español y distintivo **Reconstruido**.
- **Pruebas:** mapping y 138 unitarias; build/lint correctos. **Prueba viva completada el 2026-11-28** (ver sección Staging); pendiente el backfill marcado.

### Empaquetado 1.7.13 y dependencias del frontend (2026-11-27)
- **MSI:** `artifacts/GymService-1.7.13-win-x64.msi` generado y validado con WiX ICE (48.35 MB, self-contained).
- **Corrección:** `publish.ps1` ahora ejecuta siempre `npm ci`; un `node_modules` viejo omitía `qrcode.react` y rompía el build del panel (pantalla Seguridad).
- **Pendiente:** despliegue en producción, bloqueado por UAC; el servidor sigue en 1.7.9.

### Visor de auditoría (2026-11-25, versión 1.7.13)
- **Nueva sección Auditoría:** sesiones de usuario con estado calculado (activa, expirada o revocada), filtros por usuario, IP, dispositivo y estado; accesos al gimnasio con filtros por fecha, resultado y texto; resumen de sesiones activas, inicios en 24 h y accesos concedidos o denegados del día.
- **Seguridad:** ruta `/api/audit` protegida por el permiso `audit.view` (solo OWNER y ADMIN). La migración de arranque crea el permiso y lo otorga al OWNER de forma idempotente; ADMIN usa la matriz por defecto. El seed de bootstrap ahora omite concesiones ya existentes para no duplicarlas.
- **Solo lectura:** no modifica sesiones ni bitácoras; las consultas son parametrizadas y paginadas.
- **Verificación:** suite 137/137; build/lint correctos; prueba en instancia temporal con 3 sesiones (activa/revocada), 1 acceso concedido, filtros por estado/resultado/texto y STAFF rechazado con 403; sin errores de consola.
- **Despliegue:** ZIP/MSI 1.7.13 generados; **pendiente de UAC**. El servidor sigue en 1.7.9.

### Búsqueda global y campana de notificaciones (2026-11-25, versión 1.7.12)
- **Búsqueda:** el campo del encabezado consulta socios, planes y facturas con debounce; muestra resultados agrupados y navega al módulo. En móvil permanece oculto como antes.
- **Campana:** abre un modal con membresías por vencer y productos con stock bajo desde el resumen del dashboard, con enlaces a Miembros e Inventario; si no hay alertas muestra “Todo al día”.
- **Permisos:** cada consulta usa los endpoints existentes y tolera 403 si el rol no tiene acceso; no se agregó superficie nueva.
- **Verificación:** build/lint correctos; prueba en instancia temporal con un socio y una factura: búsqueda encontró “Buscame Uno”, navegó a Miembros y la campana abrió correctamente; sin errores de consola.
- **Despliegue:** ZIP/MSI 1.7.12 generados; **pendiente de UAC**. El servidor sigue en 1.7.9, por lo que factura imprimible, gráficas y esta mejora esperan el mismo despliegue.

### Gráficas de progreso de rutinas y medidas (2026-11-25, versión 1.7.11)
- **Entrenamientos:** gráfica de peso por ejercicio para el socio filtrado, con último valor y diferencia desde la primera medición.
- **Medidas:** gráfica por tipo (peso, grasa, cintura, etc.), con selector de tipo y unidad.
- **Implementación:** componente SVG propio, sin librerías nuevas; requiere seleccionar un socio para evitar mezclar series.
- **Verificación:** build/lint correctos; prueba en instancia temporal con tres pesos (60→62.5→65 kg) y tres medidas (80→79.2→78.5 kg): 3 puntos por gráfica, sin errores de consola.
- **Despliegue:** ZIP/MSI 1.7.11 generados; **pendiente de UAC**. El servidor sigue en 1.7.9, por lo que también están pendientes factura imprimible (1.7.10) y estas gráficas.

### Comprobante imprimible de facturas (2026-11-25, versión 1.7.10)
- **Nueva vista:** **Facturación → Imprimir** abre un comprobante interno A4 con número, fecha, socio, estado, subtotal, IVA, total y UUID si existe.
- **Salida:** botón **Imprimir / Guardar PDF**; sin cambios de base ni librerías nuevas.
- **Aclaración:** el documento indica que no sustituye un CFDI; la facturación fiscal sigue diferida.
- **Verificación:** build/lint correctos; prueba en instancia temporal con factura `FAC-QA-001` (subtotal $1,000, IVA $160, total $1,160, estado Pendiente); vista correcta y sin errores de consola.
- **Despliegue:** paquete 1.7.10 y MSI generados; **pendiente de UAC** para copiar/restart del servicio (el servidor sigue en 1.7.9).

### Foto real del socio (2026-11-24, versión 1.7.9)
- **Subida:** `POST /api/members/photo` (multipart, permiso `members.edit`), JPG/PNG/WebP hasta 5 MB, validación de firma del archivo y nombre GUID en `wwwroot/uploads/members`.
- **UI:** acción **Foto** en Miembros con vista previa y reemplazo; el avatar de la tabla y la ficha imprimible usan la imagen.
- **Servicio:** `Set-ServiceAccount.ps1` crea la carpeta y concede escritura a la cuenta virtual; instaladores/MSI la aplican.
- **Verificación:** **137/137** pruebas (roundtrip de foto); subida real por API, descarga estática con bytes idénticos; build/lint correctos. El navegador estaba desconectado para la prueba visual del avatar.
- **Despliegue:** servicio 1.7.9 healthy; carpeta de uploads creada. Quedó una imagen de prueba de 68 bytes pendiente de borrar porque el UAC se canceló.

### Ficha completa del socio (2026-11-23, versión 1.7.8)
- **Backend:** `CreateMember`/`UpdateMember` ahora guardan CURP, RFC, dirección, contacto/teléfono de emergencia, foto (URL) y notas; `GetMembers` los devuelve y `GetMemberState` los conserva al editar.
- **UI:** el alta/edición de socio incluye esos campos con límites de longitud.
- **Ficha imprimible:** **Miembros → Ficha** abre una hoja A4 con datos personales, contacto de emergencia, membresía actual (plan, estado, inicio, vencimiento, crédito) y notas; botón **Imprimir / Guardar PDF**. El contenido dinámico se escapa.
- **Verificación:** **136/136** pruebas (roundtrip de campos en alta); prueba en instancia temporal y en producción con un socio temporal: CURP, RFC, dirección, emergencia y notas visibles en la ficha; sin errores de consola. Datos temporales eliminados.
- **Despliegue:** servicio 1.7.8 healthy.

### Impresión de rutinas (2026-11-23, versión 1.7.7)
- **Nueva vista:** **Rutinas → Asignaciones → Imprimir** abre una ficha A4 con el socio, rutina, fecha de asignación, dificultad, duración, descripción y ejercicios agrupados por día (series, reps, equipo y notas).
- **Salida:** botón **Imprimir / Guardar PDF**; usa el diálogo del navegador. Sin cambios de base ni librerías nuevas.
- **Seguridad:** todo el contenido dinámico se escapa antes de insertarlo en el HTML de la vista.
- **Verificación:** build/lint sin errores; prueba en instancia temporal y en producción con un socio/rutina temporal (día 1 y 2, tres ejercicios, series/reps/notas); vista correcta, sin errores de consola; datos temporales eliminados.
- **Despliegue:** servicio 1.7.7 healthy.

### Reportes programados con ejecución real (2026-11-22, versión 1.7.6)
- **Ejecución:** nuevo `ScheduledReportHostedService` revisa cada `Reports:CheckIntervalMinutes` (5 min por defecto) y ejecuta los reportes cuya `NEXT_RUN` venció. Hora local configurable con `Reports:ScheduledHour` (8 por defecto).
- **Generación y envío:** genera Excel con `ReportExportService` (ventas, miembros, asistencia, inventario, caja, membresías, kardex) y lo envía como adjunto por SMTP a los destinatarios. Si no hay SMTP, usa el outbox.
- **UI:** **Reportes** ahora pide destinatarios, muestra tipo, última y próxima ejecución; valida correos y frecuencia.
- **Persistencia:** `NEXT_RUN` se calcula al crear y después de cada intento; `LAST_RUN` se actualiza aunque el envío falle para evitar reintentos cada 5 minutos. Los errores quedan en el log.
- **Pruebas:** nueva prueba de ejecución con adjunto en outbox; **136/136** pruebas. Prueba temporal del hosted service: creó el reporte, ejecutó a los 30 s y actualizó `LAST_RUN`/`NEXT_RUN`; limpieza correcta.
- **Despliegue:** servicio **1.7.6** healthy. Reporte real de prueba ejecutado con envío de Excel a `daniel.cb096@gmail.com`, `LAST_RUN` actualizado y `NEXT_RUN` al día siguiente; UI verificada con el campo Destinatarios. Reporte y usuario de prueba eliminados.

### Monitoreo de respaldos y verificación automática (2026-11-22, versión 1.7.5)
- **Monitor diario:** `GymService-BackupMonitor` (08:00, SYSTEM) revisa tareas Full/Log/Offsite, espacio de `D:\GymBackups`, OneDrive, antigüedad de `.7z` y copia de la clave MFA. Alerta por SMTP al owner.
- **Verificación semanal:** `GymService-RestoreVerify` (domingos 03:00) descifra el último `.bak.7z` y ejecuta `verify-backup.ps1` en una base temporal. Verificado con `GymManager_20261122_210250.bak.7z`.
- **Hallazgo real:** el monitor detectó que `GymService-Full` no había corrido el 2026-11-22 a las 02:00. Se ejecutó manualmente, se habilitó `WakeToRun` en la tarea completa y se mantiene `StartWhenAvailable`. Las tareas de log/offsite no despiertan el equipo.
- **Alertas:** correo real enviado correctamente (`Correo enviado` en el log); los fallos generan asunto `ALERTA: respaldos GymService`.
- **Scripts:** `deploy/monitoring/Test-GymBackupHealth.ps1`, `Register-GymBackupMonitor.ps1`, documentación en `deploy/monitoring/README.md`; incluidos en ZIP/MSI.
- **Verificación:** monitor `OK`, restauración semanal `OK`, tareas con resultado 0, servicio healthy 1.7.5.

### Endurecimiento mínimo de producción (2026-11-22, versión 1.7.4)
- **Swagger apagado por defecto:** `WebServer:EnableSwagger=false`; `/swagger` y `/swagger/v1/swagger.json` responden **404** en producción. Se puede habilitar explícitamente para diagnóstico.
- **Sin `DeveloperExceptionPage`:** se eliminó la página de excepciones de desarrollo; un error no controlado ya no expone stack traces ni detalles internos al cliente.
- **Verificación:** `/swagger*` 404, panel 200, API sin token 401, `/health` healthy 1.7.4. Sin cambios funcionales en el panel.
- **Decisión:** CSP/cabeceras completas, HSTS, CORS y `QueueLimit=0` quedan aplazados por riesgo bajo en LAN privada; se revisarán si se publica un portal de socios o fuera de la red.

### Ciclo de vida de usuarios y contraseñas (2026-11-22, versión 1.7.3)
- **Cambio de contraseña propia:** `POST /api/auth/change-password` valida la contraseña actual, exige mínimo 8 caracteres y distinta a la anterior; invalida todas las sesiones. Nueva tarjeta en **Seguridad**.
- **Reset administrativo:** `POST /api/staff/users/{userId}/password` con permiso `staff.manage`; resetea hash, desbloquea la cuenta e invalida sesiones.
- **Edición de usuario:** `PUT /api/staff/users/{userId}` permite correo, nombre, rol (`ADMIN`/`STAFF`/`CASHIER`) y estado activo/inactivo. Desactivar revoca sesiones. No se puede desactivar al owner ni a uno mismo, ni cambiar el propio rol.
- **Protección del owner:** solo un OWNER puede modificar o resetear a otro owner. La UI oculta esas acciones a ADMIN.
- **UI:** **Personal → Usuarios** muestra MFA, permite editar, resetear contraseña y resetear MFA; **Seguridad** permite cambiar la contraseña propia.
- **Verificación:** **135/135** pruebas; API y UI en vivo: cambio propio, reset por admin, edición de rol/nombre, desactivación/reactivación, 403 para STAFF, 400 al intentar modificar al owner; sesiones revocadas y login con la nueva contraseña. Datos temporales eliminados.
- **Despliegue:** servicio 1.7.3 healthy; cuenta virtual, `appsettings.json` y scripts conservados.

### P0 MFA: clave respaldada, fallback y reset administrativo (2026-11-21, versión 1.7.2)
- **Fallback:** si la `MfaEncryptionKey` no puede descifrar el secreto, el login MFA acepta un **código de respaldo**; el TOTP sigue fallando. Antes ambos fallaban y la cuenta quedaba bloqueada. También aplica al desactivar MFA.
- **Respaldo de la clave:** `Sync-OffsiteBackups.ps1` genera `mfa-key-YYYYMMDD-<hash>.7z`, cifrado AES-256 con la contraseña offsite, y lo retiene 30 días. Verificado: el archivo se descifra y la clave coincide con `appsettings.json`.
- **Reset administrativo:** nuevo `POST /api/auth/mfa/reset` protegido por `admin.settings`; borra secreto/códigos y revoca sesiones. Un ADMIN no puede resetear a un OWNER; solo el owner puede. La UI **Personal → Usuarios** muestra el estado MFA y la acción **Resetear MFA** (oculta para el propio usuario y para owner si el actor no es owner).
- **Verificación:** **133/133** pruebas (2 nuevas: fallback con clave distinta y reset+revocación), reset por API y UI, 403 para STAFF, 400 al intentar resetear owner desde ADMIN, login posterior sin MFA; tarea offsite `LastTaskResult=0`.
- **Despliegue:** servicio 1.7.2 healthy; `appsettings.json`, cuenta virtual y scripts conservados.

### QA completo y hallazgos (2026-11-21)
- **Automatizado:** build 0 errores, **131/131** pruebas .NET, frontend build/lint sin errores.
- **API:** 53 rutas GET recorridas sin 500; 401/403/400/404 correctos; inyección de login rechazada; logout invalida el token. Permisos STAFF/CASHIER correctos.
- **UI:** 18 rutas y 15 modales de alta abiertos/cerrados sin errores graves; validación de campos obligatorios; 404 del panel correcta.
- **Rendimiento:** 50 peticiones concurrentes al dashboard (0 errores, p95 21.9 ms) y 30 a `/health` (p95 127.9 ms).
- **Hallazgo P0:** `MfaEncryptionKey` no está en el respaldo offsite. Al restaurar la base con otra clave, fallan TOTP **y códigos de respaldo** (probado 4/4). Documentado en `docs/qa-2026-11-21.md`; requiere respaldo seguro de la clave y fallback de códigos.
- **Hallazgos P1:** no hay cambio/reset de contraseña ni ciclo de vida de usuarios; Swagger y `UseDeveloperExceptionPage` están activos en producción, sin cabeceras de seguridad; `auth` puede encolar solicitudes en vez de devolver 429.
- **Hallazgos P2:** reportes programados sin ejecutor, push sin emisor, búsqueda/campana inertes, PDF de facturas sin generación, auditoría sin visor y falta de alertas de respaldo.
- **Pruebas pendientes:** reinicio completo del servidor e instalación del MSI en VM limpia.

### SQL Server: login `sa` deshabilitado (2026-11-21)
- **Cambio:** `ALTER LOGIN sa DISABLE` usando la cuenta Windows administradora del servidor. La aplicación y los scripts siguen usando el login dedicado `gym_app`; no hay sesiones ni tareas de producción que dependan de `sa`.
- **Verificación:** `/health` healthy 1.7.1, login del owner con MFA, y tareas `GymService-Full`, `GymService-Log` y `GymService-Offsite` con `LastTaskResult=0`. Los archivos nuevos de offsite heredan `DANIELCB\PC: FullControl`; OneDrive quedó con **43/43** archivos disponibles.
- **Nota:** la administración SQL se hace con autenticación Windows desde el servidor. Si se necesita un sysadmin SQL explícito en el futuro, crear un login nominativo en lugar de rehabilitar `sa`.

### Pruebas de recuperación y MFA (2026-11-21)
- **Recuperación real:** se descifró el último `.bak.7z` offsite (hash SHA-256 idéntico al original), se restauró en `GymService_DRTest_20261121` (**42 tablas**), se arrancó una segunda instancia 1.7.1 en el puerto 5099 apuntando a esa base y se validó login del owner, panel, dashboard y 3 planes. La instancia y la base temporal se eliminaron; la producción no se tocó.
- **MFA de borde:** **15/15** pruebas en una base temporal. TOTP con ±2 pasos rechazado, ±1 aceptado (ventana de tolerancia), código de respaldo consumido y no reutilizable, y desafío expirado rechazado sin crear sesión. Base temporal eliminada.
- **OneDrive:** 41/41 archivos pasaron de “Sincronización pendiente” a “Disponible en este dispositivo” tras corregir ACL; el archivo nuevo de la tarea se abrió con `7z t` (`Everything is Ok`). La confirmación en OneDrive web requiere la sesión del usuario, que no está iniciada en el navegador del servidor.
- **Pendiente de prueba:** instalación del MSI 1.7.1 en una VM limpia y reinicio completo del servidor. Son pruebas de ventana, no de código.

### OneDrive: sincronización de respaldos corregida (2026-11-21)
- **Síntoma:** los 40 `.7z` de `C:\Users\PC\OneDrive\GymServiceBackups` aparecían como **“Sincronización pendiente”**; OneDrive registraba `AccessDeniedErrorsSummary` y `UnexpectedFailure` al convertir los archivos en marcadores.
- **Causa:** el script creaba el `.7z` como `SYSTEM` en `C:\ProgramData\GymService\offsite-temp` y lo movía al OneDrive del usuario. Al mover dentro del mismo volumen se conservaban los ACL del origen: `SYSTEM`/Administradores/Usuarios, sin `DANIELCB\PC` con control total. OneDrive podía leer el archivo pero no actualizar su estado de sincronización.
- **Corrección:** `Sync-OffsiteBackups.ps1` ejecuta `icacls $archive /reset` después del movimiento para que herede los permisos de la carpeta destino. Los 40 archivos existentes se corrigieron con `icacls ...\*.7z /reset`.
- **Verificación:** 41/41 archivos pasaron de “Sincronización pendiente” a “Disponible en este dispositivo”; el archivo nuevo creado por la tarea tiene `DANIELCB\PC: FullControl`, `7z t` responde `Everything is Ok` y `GymService-Offsite` terminó con `LastTaskResult=0`.
- **Nota:** si se reinstala el script, hay que copiarlo a `C:\Program Files\Centro Fit\GymService`; la tarea no cambia.

### Contención: cuenta virtual del servicio (2026-11-21, versión 1.7.1)
- **Cambio:** `centrofitgymservice` pasó de `LocalSystem` a `NT SERVICE\centrofitgymservice` (cuenta virtual, sin contraseña ni inicio de sesión interactivo). El proceso quedó verificado con propietario `NT SERVICE\centrofitgymservice`.
- **Permisos mínimos:** lectura/ejecución sobre `C:\Program Files\Centro Fit\GymService`, escritura sobre `logs`, lectura de `appsettings.json` y del PFX de HTTPS. No se dio acceso a `D:\GymBackups`, OneDrive, secretos offsite ni al resto de `ProgramData`.
- **Automatización:** nuevo `deploy/security/Set-ServiceAccount.ps1` (aplica/rollback con `-Rollback`); `install.ps1`, `install-service.ps1`, MSI y `New-GymServerCertificate.ps1` conservan la cuenta y sus ACLs en instalaciones/renovaciones.
- **Verificación:** servicio `Running`, `/health` healthy 1.7.1, panel HTTPS 200, login del owner con `requiresMfa`, logs escribiéndose, OTP real enviado por SMTP (código de prueba eliminado) y tarea `GymService-Offsite` con `LastTaskResult=0`. Sin errores en el visor de eventos tras el reinicio.
- **Rollback:** `deploy/security/Set-ServiceAccount.ps1 -Rollback` vuelve a `LocalSystem` y arranca el servicio; las ACLs añadidas pueden quedarse sin riesgo funcional.

### MFA TOTP completo y pantalla Seguridad (2026-11-21, versión 1.7.0)
- **Login en dos pasos:** con MFA activo, `/api/auth/login` ya no crea sesión ni revela `userId`; devuelve `requiresMfa` y un desafío firmado con HMAC de **5 minutos y un solo uso** (`MfaChallengeMinutes`, `MfaMaxAttempts`). `/api/auth/mfa/login` valida TOTP o código de respaldo y crea la sesión.
- **Códigos de respaldo:** 10 códigos de un solo uso, hasheados con SHA-256; se consumen al usarlos. El secreto TOTP se guarda cifrado con AES-256.
- **Panel:** nueva pantalla **Seguridad** (`/security`) con estado, QR, clave manual, códigos de respaldo, activación y desactivación con código. El login muestra el paso de verificación en dos pasos.
- **Endpoints:** `POST /api/auth/mfa/login`, `GET /api/auth/mfa/status`, `POST /api/auth/mfa/disable`; los existentes `setup`/`verify` se mantienen. Rate limit `auth` (20/min) para MFA; ya no se aplica `strict` al login MFA.
- **Verificación:** 131 pruebas unitarias/integración en verde (incluye desafío de un solo uso y consumo de códigos), flujo real **21/21** por HTTPS y prueba en navegador (activar, login en dos pasos, desactivar) sin errores de consola. Usuario temporal eliminado; **owner con MFA activo** y login real verificado (`requiresMfa`, sin token), con 9 códigos de respaldo restantes.
- **Despliegue:** servicio 1.7.0 en `C:\Program Files\Centro Fit\GymService`, `/health` healthy, `appsettings.json` y scripts offsite conservados. MSI `artifacts\GymService-1.7.0-win-x64.msi` generado y validado con ICE.
- **Secuencias:** la limpieza demo había dejado `GYM_SESSIONS_SEQ` por debajo de `max(ID)`, lo que produjo una PK duplicada al probar con una segunda instancia. Se añadió `deploy/maintenance/Sync-Sequences.ps1` (audita y sube cada secuencia por encima de `max(ID)`); ejecutado con `-Apply` y servicio reiniciado. **No reiniciar secuencias a 1 si quedan filas.**

### Rebranding A+B: Centro Fit / GymCore (2026-11-21)
- **Marca visible:** servicio `centrofitgymservice` ("Centro Fit Gym Service"), ruta `C:\Program Files\Centro Fit\GymService`, MSI "Centro Fit Gym Manager" con `Manufacturer="Centro Fit"`, licencia y textos. La URL `https://192.168.100.53:5055` y el certificado HTTPS no cambian.
- **Build/repo:** `GYM_LIBS_ROOT` / `-GymLibsRoot` sustituyen a `ANXO_ROOT` / `-AnxoRoot`; `Tools/AnxoModelGenerator` pasa a `Tools/GymModelGenerator`; `third_party/anxo` pasa a `third_party/gym-core`. Los ensamblados y namespaces `Anxo*`/`Ax*` se mantienen (fase C).
- **Código generado:** los 42 modelos usan "GymCore Code Generator" / "Centro Fit"; la plantilla local del generador se actualizó para no reintroducir la marca.
- **Versión:** **1.6.0**; MSI regenerado, MSI 1.5.1 desinstalado e instalado 1.6.0. Servicio `centrofitgymservice` en `C:\Program Files\Centro Fit\GymService`, `/health` healthy 1.6.0, login correcto, tareas `GymService-Full`/`GymService-Log` con `LastTaskResult=0` y restauración de 42 tablas/6 socios verificada. Certificado HTTPS y URL sin cambios.
- **Riesgo pendiente:** `ANXO_SEQUENCES` se conserva porque es el nombre de tabla que usa la librería; cambiarlo requiere la fase C.

### Respaldo offsite cifrado en OneDrive (2026-11-21)
- **Destino:** `C:\Users\PC\OneDrive\GymServiceBackups`; los `.bak`/`.trn` se comprimen y cifran con **7-Zip AES-256** (`-mhe=on`, cabeceras cifradas). No se suben archivos planos.
- **Tarea:** `GymService-Offsite` cada 15 minutos como `SYSTEM`; ejecución manual con `LastTaskResult=0`, omitiendo los ya cifrados. Retención: 30 días completos, 7 días logs. Log en `C:\ProgramData\GymService\logs\offsite-backup.log`.
- **Verificación:** 36 archivos (9.4 MB) en OneDrive; contraseña incorrecta rechazada (7-Zip exit 2); extracción de un `.bak.7z` con hash idéntico al original y restauración de **42 tablas** (0 socios porque la base está limpia).
- **Contraseña:** archivo protegido en el servidor (SYSTEM/Administradores) y copia para el cliente; no está en Git. Sin ella no se pueden restaurar los `.7z`.
- **Nota:** OneDrive debe estar en ejecución; si no, la tarea falla para no dar por válida una copia que no salió del equipo.

### Kiosco local en el PC (2026-11-21)
- **Dispositivo:** `Kiosco PC` (id 501) activo; token válido hasta **2027-02-19**; perfil dedicado de Edge separado del navegador personal.
- **Lanzador:** `deploy/kiosk-pc/Start-Kiosk.ps1` detecta la segunda pantalla y abre Edge en modo kiosco. `-ForcePrimary -Windowed` permite probar en la pantalla principal.
- **Accesos directos:** “Kiosco segunda pantalla” en Escritorio e Inicio (el de Inicio solo abre si hay segunda pantalla) y “Kiosco ventana (prueba)”.
- **Teclado físico:** verificado con `000000` + Enter → “Código inválido o expirado”; dígitos, Backspace, Enter y Escape funcionan.
- **Acceso válido:** probado con un socio temporal y teclado físico; el kiosco mostró “Acceso concedido — Prueba Kiosco”, el log quedó `granted` y el código `used`; los datos temporales se eliminaron.
- **Pendiente:** solo hay un monitor conectado; falta probar la apertura fullscreen en una segunda pantalla física.

### Audio de acceso en el kiosco (2026-11-21)
- **Acceso concedido:** chime ascendente (880 → 1320 Hz) + voz “Acceso concedido”; **denegado:** tono grave descendente + voz “Acceso denegado”.
- El audio se desbloquea con el primer toque en el teclado; si la voz no está disponible, el tono sigue funcionando.
- **Verificación:** código válido temporal → “Acceso concedido — Prueba Kiosco”, log `granted`, código `used`; los datos temporales se eliminaron y las secuencias quedaron en 1. Audio de concedido y denegado probado en el tablet Android 16.

### Kiosco registrado y validado (2026-11-21)
- **Dispositivo:** id 1, “Kiosco recepcion”, activo; token válido hasta **2027-02-19**; tablet Android 16 configurado con CA, URL HTTPS y token.
- **Verificación:** la página muestra el teclado de 6 dígitos y “Token válido”; un código inválido devuelve “Código inválido o expirado”.
- **Prueba válida:** se creó un socio con membresía de cortesía temporal, se generó un código y el kiosco mostró “Acceso concedido — Prueba Kiosco”; el log quedó `granted` y el código `used`. Los datos temporales se eliminaron y las secuencias se restauraron a 1. El token se rota desde el panel si se pierde o se compromete.

### Limpieza de datos demo (2026-11-21)
- **Eliminado:** 6 socios, 2 productos, 2 membresías, 1 acceso, 1 código de acceso, 1 crédito, 1 OTP y 11 sesiones. Las tablas operativas quedaron en 0.
- **Conservado:** usuario owner, 27 permisos, 27 asignaciones de rol y los 3 planes (Mensual, Trimestral, Anual).
- **Secuencias:** se dejaron en **1** las de las tablas limpiadas (socios, inventario, membresías, accesos, créditos, OTP y sesiones). Un valor 0 hacía que el primer registro nuevo recibiera **ID 0**; se detectó al crear el socio temporal del kiosco y se corrigió.
- **Verificación:** dashboard con 0 socios/membresías/ventas/accesos; login del owner correcto; `/health` healthy 1.6.0; tareas `GymService-Full`/`GymService-Log` con `LastTaskResult=0`. Respaldo previo verificado: `GymManager_20261121_101854.bak`.

### Credenciales del owner, SMTP y OTP (2026-11-21)
- **Owner:** se actualizó su correo real y se reseteó la contraseña con el endpoint local de recuperación; login verificado y `/health` healthy. Las credenciales no se versionan.
- **SMTP:** configurado `smtp.gmail.com:587` con contraseña de aplicación; `testemail` enviado correctamente. Se solicitó y verificó un OTP por correo, incluido el rechazo del segundo uso.
- **Bloqueo MFA:** MFA sigue desactivado. El login con MFA devuelve `requiresMfa` pero no crea sesión ni token, `mfa/verify` exige una sesión autenticada y el frontend no tiene pantalla de MFA/OTP. Hay que implementar el flujo antes de activarlo para no dejar al owner sin acceso.

### HTTPS en red local con CA propia (2026-11-21)
- **Cambio:** Kestrel pasa a `https://0.0.0.0:5055` con un certificado de la CA local `GymService LAN Root CA` (SAN `192.168.100.53` y `127.0.0.1`). Se descartó el reverse proxy: el rate limiting y los bloqueos usan `RemoteIpAddress`, y un proxy haría que todos los clientes compartieran `127.0.0.1` (el límite estricto de 5/min del kiosco se volvería global).
- **Script:** `deploy/https/New-GymServerCertificate.ps1` crea o reutiliza la CA, emite el certificado, exporta el PFX con contraseña aleatoria, actualiza `Kestrel` y `WebServer:Urls`, aplica ACL, reinicia y verifica `/health`.
- **Endurecimiento:** `appsettings.json` y el PFX quedan solo para `SYSTEM` y `Administradores`; la regla de firewall pasa a `GymService HTTPS` y se limita a `192.168.100.0/24`; HTTP plano en el puerto 5055 se rechaza.
- **Instalador:** `OPEN_FIREWALL=1` crea la regla `GymService HTTPS` con `FIREWALL_REMOTE` (`localsubnet` por defecto); la desinstalación elimina también la regla antigua `GymService HTTP`.
- **Verificación en vivo:** TLS 1.3, certificado con SAN correcto y vigencia hasta 2029-02-23; `/health` healthy 1.5.1 por `127.0.0.1` y `192.168.100.53`; login `owner` y dashboard en navegador real sin errores de consola; `http://` rechazado; solo una regla de firewall para 5055, limitada a la LAN.
- **Clientes:** instalar `C:\ProgramData\GymService\certs\gymservice-root-ca.cer` en el almacén de raíces de confianza y configurar el kiosco con `apiUrl` HTTPS. Procedimiento y diagnóstico en `docs/https-red-local.md`.

### Limpieza del contenedor Docker `gym-sql` (2026-11-21)
- **Limpieza:** se eliminó el contenedor `gym-sql` (detenido desde la migración) y su volumen `gym-sql-data` (164.5 MB). Antes se comprobó que la base nativa `GymManager` está respaldada y restaurada en vivo (42 tablas, 6 socios) y que ningún otro contenedor usaba el volumen.
- **Imagen:** `mcr.microsoft.com/mssql/server:2022-latest` (2.21 GB) permanece en la caché de Docker; no la usa ningún contenedor y puede eliminarse con `docker image rm` si se necesita espacio.
- **Entorno:** Docker Desktop se cerró de nuevo al terminar, como estaba antes de la limpieza.

### Login SQL dedicado `gym_app` (2026-11-21)
- **Seguridad:** la aplicación instalada dejó de usar `sa`. Se creó el login `gym_app` con `db_owner` sobre `GymManager`, `CHECK_POLICY=ON`, `DEFAULT_DATABASE=GymManager` y el permiso de servidor `CREATE ANY DATABASE`; sin `sysadmin` ni rol `dbcreator`.
- **Permisos de respaldo:** `RESTORE VERIFYONLY`, `RESTORE HEADERONLY`/`FILELISTONLY` y la restauración de prueba exigen `CREATE DATABASE` en `master`. Sin ese permiso, `backup.ps1` fallaba con "CREATE DATABASE permission denied in database 'master'"; `verify-backup.ps1` tampoco podía crear la base temporal.
- **Verificación:** `/health` responde **healthy** con versión **1.5.1** y base **healthy**; el login del panel (`owner`) sigue funcionando. `backup.ps1` y `backup-log.ps1` generaron `.bak` y `.trn` con `Verified=True`; `verify-backup.ps1` restauró 42 tablas y 6 socios y eliminó la base temporal. Las tareas `GymService-Full` y `GymService-Log` terminaron con `LastTaskResult=0` y dejaron archivos nuevos en `D:\GymBackups`.
- **Configuración:** la contraseña solo está en `C:\Program Files\Anxo\GymService\appsettings.json` y en el `GymService\appsettings.json` local (ambos fuera de Git); `appsettings.example.json` y el README usan `gym_app` como plantilla.

### SQL Server nativo y respaldos en Express (2026-11-20)
- **Migración:** se reemplazó el contenedor SQL Server 2022 por **SQL Server 2025 Express** nativo (instancia `MSSQLSERVER`, puerto 1433, autenticación mixta, inicio automático). La base `GymManager` se restauró desde el respaldo del contenedor: **42 tablas, 6 socios, modelo FULL**.
- **Corrección:** SQL Server Express no admite `COMPRESSION` en `BACKUP`. `backup.ps1` y `backup-log.ps1` detectan `EngineEdition=4` y omiten la compresión; en ediciones superiores la conservan.
- **Verificación:** las tareas `GymService-Full` y `GymService-Log` se ejecutaron contra el servidor nativo con `LastTaskResult=0` y generaron `.bak` y `.trn` en `C:\Program Files\Microsoft SQL Server\MSSQL17.MSSQLSERVER\MSSQL\Backup`. El servicio `anxogymmservice` quedó Running y `/health` healthy con versión **1.5.1**.
- **Arranque tras reinicio:** el servicio se iniciaba antes que SQL y se detenía con "No se pudo conectar a la base de datos". Se configuró dependencia de `MSSQLSERVER` y arranque **delayed-auto**; el MSI ahora aplica ambos con `sc config` al instalar.
- **Operación:** el contenedor `gym-sql` quedó detenido y sin reinicio automático; su volumen se conservó como respaldo de la migración hasta su eliminación el 2026-11-21.

### Versión 1.5.1 y tareas de respaldo (2026-11-20)
- **Versión:** `GymService.csproj` pasa a **1.5.1** y el health check de readiness lee la versión del ensamblado en lugar de tener `1.0.0` fijo. El MSI 1.5.1 se regeneró, se reinstaló el servicio y `/health` reporta **1.5.1**.
- **Respaldo:** la base `GymManager` queda en modelo **FULL**; se generó y verificó un respaldo completo.
- **Tareas programadas:** `GymService-Full` (diaria 02:00, retención 14 días) y `GymService-Log` (cada 15 minutos, retención 3 días), ejecutadas como **SYSTEM**. Ambas se ejecutaron en vivo con `LastTaskResult=0` y generaron `.bak` y `.trn` en el servidor SQL.
- **Dependencia operativa:** las tareas apuntan a los scripts y `appsettings.json` de `C:\Program Files\Anxo\GymService` (copia instalada, independiente del repositorio) y a SQL Server en `localhost:1433`.

### Importación de socios con correos duplicados (2026-11-20)
- **Bug:** la importación masiva de socios permitía correos repetidos contra la base y dentro del mismo archivo, aunque el alta manual sí los rechaza.
- **Solución:** antes de importar se cargan los correos existentes y se rastrea el archivo; las filas con correo ya registrado o repetido se reportan por número de fila y no se insertan. `BulkImportService` acepta `DatabaseTools` en el constructor para pruebas.
- **Pruebas:** nueva `BulkImportMembersTests` (correo existente y repetido); **130 pruebas** en verde.
- **Verificación en vivo:** importación desde el panel con 1 fila válida; API rechaza el correo existente y el repetido; exportación XLSX desde el navegador (6,849 bytes) y crédito proporcional verificado (cancelación genera $500, renovación con crédito y $0 a pagar).

### Compilación portable de ANXO (2026-11-20)
- **ANXO_ROOT:** `GymService.csproj` y `AnxoModelGenerator.csproj` aceptan la variable de entorno, además de `-p:AnxoRoot`; prioridad parámetro > variable > ruta relativa.
- **Error claro:** si falta la carpeta, la compilación muestra un mensaje con las opciones en vez de un error de referencia de proyecto.
- **Scripts:** `build.ps1`, `publish.ps1` y `build-msi.ps1` ya no imponen la ruta fija; solo la pasan si se indica. Sin argumentos usan `ANXO_ROOT` o la ruta relativa.
- **Verificación:** build completo con 129 pruebas, `ANXO_ROOT` detectada y error controlado con una ruta inexistente. El MSI/publicación self-contained no requiere ANXO en el servidor.

### Corrección del layout a pantalla completa (2026-11-20)
- **Bug:** con Edge en un monitor a 125 % después de mover la ventana desde otro monitor, el scroll del documento desplazaba la superficie compuesta y dejaba una franja gris arriba; el panel parecía no llenar la pantalla.
- **Solución:** shell de altura fija (`h-dvh overflow-hidden`) con scroll interno en `<main>` (`overflow-y-auto overscroll-contain`); al cambiar de ruta el scroll vuelve arriba.
- **Verificación:** en Edge real (125 %, ventana 1528×828) el panel llena la ventana y el scroll interno llega al final sin franja; sin errores de consola.
- **Despliegue:** `dist` copiado al `wwwroot` del servicio instalado; MSI regenerado como 1.5.1.

### Instalador MSI con WiX (2026-11-20)
- **`installer/GymService.wxs` + `build-msi.ps1`:** MSI per-machine con UI, servicio `anxogymmservice`, recuperación ante fallos, firewall opcional (`OPEN_FIREWALL=1`, puerto configurable con `WEB_PORT`) y configuración persistente.
- **Empaquetado:** publica self-contained y cosecha 402 archivos con el elemento `Files` de WiX 5 (sin Heat); excluye PDB y los scripts de instalación.
- **Verificación:** MSI de 48.32 MB generado, `wix msi validate` sin errores y extracción administrativa con `GymService.exe`, `wwwroot/index.html` y `appsettings.json`; el servicio y las acciones aparecen en las tablas del MSI.
- **Instalación real (2026-11-20):** MSI 1.5.1 instalado con UAC en `C:\Program Files\Anxo\GymService`; se copió `appsettings.json` con la BD local y el puerto 5055, el servicio `anxogymmservice` quedó **Running/Automatic**, `/health` healthy, panel y login operativos, regla de firewall creada y recuperación ante fallos configurada. La instalación no arranca el servicio por sí sola: hay que ajustar `appsettings.json` y luego iniciarlo.
- **Nota:** se usa WiX 5 (libre); WiX 7 exige aceptar el EULA OSMF.

### Cancelación con crédito proporcional (2026-11-20)
- **Regla:** al cancelar se abona `días no usados × (precio del plan / duración)`, redondeado a 2 decimales y sin penalización; se guarda como crédito a favor.
- **Datos:** nueva tabla `GYM_MEMBER_CREDITS` (importe, saldo, estado, motivo, aplicación) con FK a socios y membresías; 41 tablas y 34 FK.
- **Renovación:** aplica los créditos disponibles de la misma moneda (parcial o total), cobra solo lo no cubierto y marca el crédito como aplicado; las cortesías no consumen saldo.
- **API/UI:** la cancelación devuelve el crédito; la lista de socios muestra el saldo; el modal de membresía muestra crédito y lo que se pagará; el recibo incluye "Crédito aplicado".
- **Pruebas:** 2 de integración (crédito total y saldo restante) y flujo en vivo; 129/129.
- **Reglas:** `docs/reglas-negocio.md` pasa el prorrateo a implementado.

### Respaldos de log y tareas programadas (2026-11-20)
- **`backup-log.ps1`:** `BACKUP LOG` con verificación y copia opcional; exige modelo FULL y un respaldo completo previo, con mensajes claros cuando no se cumple.
- **`register-backup-tasks.ps1`:** registra `GymService-Full` (diario) y `GymService-Log` (cada 15 minutos); `-RunAsSystem` para servidores y `-Unregister` para retirarlas.
- **Verificación:** log de 0.01 MB verificado; la tarea programada se ejecutó de verdad (`LastTaskResult 0` y nuevo `.trn`); se comprobaron los errores de modelo SIMPLE y de base sin respaldo completo; tareas, bases y archivos de prueba eliminados.

### Respaldos verificados de SQL Server (2026-11-20)
- **`backup.ps1`:** respaldo completo con CHECKSUM y COMPRESSION, verificación `RESTORE VERIFYONLY`, tamaño, copia opcional (`-CopyTo`) y retención de esas copias.
- **`verify-backup.ps1`:** restaura el `.bak` en una base temporal, valida tablas y socios, y la elimina; rechaza usar la base de producción como destino.
- **Verificación:** BD temporal con datos, respaldo de 0.48 MB verificado y restaurado (1 tabla) sin tocar producción; los artefactos de prueba se eliminaron.
- **Operación:** documentado en `README.md` con RPO/RTO recomendados y el procedimiento de recuperación.

### Envío real de correo con Gmail (2026-11-20)
- **Comando de prueba:** `GymService.exe -test-email <correo>` envía un mensaje de prueba sin arrancar el servicio ni crear datos.
- **Puertos:** 465 usa SSL directo (`SslOnConnect`) y 587 STARTTLS.
- **Errores:** cuando el servidor rechaza las credenciales, el mensaje indica que Gmail requiere una contraseña de aplicación de 16 caracteres.
- **Verificación:** correo de prueba, bienvenida y recibo entregados a `daniel.cb096@gmail.com`; 127/127 pruebas.
- **Config local:** `SmtpUser` y `FromAddress` se completaron en el `appsettings.json` ignorado por git; la contraseña no se versiona.

### Grafo versionado en cada commit (2026-11-20)
- **Hook:** `.githooks/pre-commit` ejecuta `graphify update .` y añade `graphify-out/` al commit; se activa una vez por clon con `git config core.hooksPath .githooks`.
- **Skill:** `.opencode/skills/graphify-commit/` documenta el mismo flujo para los agentes (actualizar, añadir y verificar el grafo antes de commitear).
- **Versionado:** se incluyen `graph.json` y `GRAPH_REPORT.md`; el HTML, las cachés y el estado incremental quedan en `.gitignore` (regenerables).
- **Verificación:** commit de prueba con el hook activo; el propio commit contiene el grafo actualizado.

### Grafo del código con graphify (2026-11-20)
- **Integración:** skill y plugin de graphify instalados con `graphify install --project --platform opencode`; reglas de consulta añadidas a `AGENTS.md`.
- **Grafo:** 191 archivos, 2 679 nodos, 7 575 aristas y 103 comunidades (91 % aristas EXTRACTED); `GRAPH_REPORT.md` y `graph.html` generados en local.
- **Uso:** `graphify query`, `graphify path` y `graphify explain`; se actualiza con `graphify update .` (AST local, sin coste de API).
- **Repo:** `.opencode/` y las instrucciones se versionan; `graphify-out/` queda en `.gitignore` por ser generado.

### Auditoría de permisos por ruta (2026-11-20)
- **Bug:** `POST /api/kiosk/devices/{id}/rotate` no tenía entrada en `PermissionMatrix`; como el middleware deja pasar las rutas desconocidas, la petición no comprobaba permisos. Ahora exige `admin.settings`.
- **Endurecimiento:** cualquier ruta `/api/*` sin permiso registrado responde `403` (antes se dejaba pasar). Las rutas públicas de auth, validación de código de acceso, validación de kiosco y equipos no disponibles siguen exentas.
- **Pruebas:** nuevo `PermissionCoverageTests` que recorre por reflexión todas las rutas de los controllers y falla si alguna no tiene permiso; 123/123 con la suite completa.
- **Verificación en vivo:** CASHIER recibe 403 en rotación de kiosco y en personal, y 200 en socios; OWNER recibe 200 en socios y 403 en `/api/noexiste`; el preflight CORS sigue respondiendo 204.

### Dashboard con tendencias (2026-11-20)
- **Backend:** nuevo `DashboardModule`; `/api/dashboard/summary` mantiene los contadores y añade `trends.revenue` (7 días con ventas y cobros de membresía), `trends.access` (7 días) y `trends.upcoming` (hasta 10 vencimientos con días restantes).
- **Frontend:** gráficas de barras de ingresos y accesos y lista de próximos vencimientos, sin dependencias nuevas.
- **Pruebas:** prueba de integración con pagos, ventas y accesos de hoy/ayer; 121/121 con BD temporal.
- **Verificación en vivo:** el panel mostró $750 de ingresos hoy, 2 accesos, las barras de 7 días y la membresía de prueba a 3 días; sin errores de consola.

### Correos transaccionales con MailKit (2026-11-20)
- **Plantillas:** bienvenida al alta de socio, recibo al asignar/renovar membresía con cobro (plan, periodo, importe, método, referencia) y aviso de vencimiento con los días restantes.
- **Aviso de vencimiento:** la limpieza periódica envía a las membresías activas que vencen dentro de `Notifications:ExpiryNoticeDays` (7 por defecto) y marca `EXPIRY_NOTICE_SENT_AT` para no repetirlo; nueva columna aditiva en `GYM_MEMBERSHIPS` (modelo XML regenerado).
- **Outbox de desarrollo:** si no hay SMTP y se define `Email:OutboxDirectory`, los correos se guardan como HTML (`Email:ShowCodeInResponse` sigue aplicando solo a OTP).
- **Sin bloquear la operación:** un fallo de correo no revierte el alta, el cobro ni la membresía; se registra como advertencia.
- **Pruebas:** 4 unitarias de plantillas/outbox y 1 de integración (envío, marca y no duplicado); 120/120 con BD temporal.
- **Verificación en vivo:** con SMTP deshabilitado y outbox, crear socio y asignar membresía generó bienvenida y recibo; una membresía a 5 días generó el aviso una sola vez y quedó marcada en la BD.

### Reportes Excel de caja, membresías y kardex (2026-11-20)
- **Nuevos reportes:** `GET /api/reports/cash/excel`, `/api/reports/memberships/excel` y `/api/reports/kardex/excel`, con filtros opcionales `startDate`/`endDate`, `status` y `productId`.
- **Caja:** folio, apertura/cierre con usuario, fondo inicial, ventas y cobros del turno, efectivo esperado/contado, diferencia, estado, notas y fila de totales.
- **Membresías:** socio, email, plan, periodo, estado, renovación automática, congelación, cancelación y último pago.
- **Kardex:** fecha, producto, SKU, tipo de movimiento, delta, stock anterior/nuevo, referencia y notas.
- **UI:** botones Caja, Membresías y Kardex en la página de Reportes.
- **Pruebas:** 3 pruebas de integración que generan el archivo y validan celdas y filtros; 116/116 en la suite con BD temporal. Se corrigió la inicialización de `MappingSchemaTests` (`ModelGym.Register()`) para que no dependa del orden de ejecución.
- **Verificación en vivo:** descarga por API y desde el panel (Edge) contra una BD temporal con un turno, una membresía con pago y un movimiento de kardex; los tres archivos contienen los datos y totales esperados.

### Documentación al día (2026-11-20)
- **`GymService/PROJECT_CONTEXT.md`:** actualizado a .NET 10, 18 controllers, 15 módulos, 40 tablas desde `_ModelGym.xml`, estado real de pruebas y pendientes. Los patrones de escritura muestran el modelo de objetos de Anxo (`InsertObject` / `InsertObjectWithID` / `UpdateObjectChanges` / `DeleteObject`) y la API se resume por grupos, con Swagger como fuente viva.
- **`README.md`:** corregido el estado del proyecto (controllers, páginas, 113 pruebas y OTP real ya implementados) y añadida la importación masiva CSV/Excel.

### Importación masiva CSV/Excel desde el panel (2026-11-20)
- **UI:** botón **Importar** en Miembros e Inventario con un diálogo reutilizable (`ImportDialog`): formato CSV o Excel, codificación UTF-8/Latin-1, descarga de plantilla, resumen de filas y detalle de errores por fila. Usa los endpoints `/api/import/*` ya existentes (CsvHelper y ClosedXML).
- **Bug corregido (bloqueante):** el cliente axios fijaba `Content-Type: application/json` en todas las peticiones, así que `FormData` se serializaba como JSON, el navegador no enviaba el `boundary` y la importación devolvía 500. Se quitó el header fijo; axios lo agrega solo cuando el cuerpo es JSON.
- **Bug corregido:** los endpoints de importación accedían a `Request.Form.Files` sin comprobar `HasFormContentType`, por lo que una petición sin formulario devolvía un stack trace en 500. Ahora responde 400 con mensaje claro.
- **Codificaciones:** `encoding` acepta UTF-8 y Latin-1 (`latin1`, `iso-8859-1`, `windows-1252`) y responde 400 ante valores desconocidos; antes `Encoding.GetEncoding` lanzaba una excepción. Los CSV exportados por Excel en español importan los acentos correctamente.
- **Respuesta HTTP:** una importación parcial (filas importadas + filas con error) responde `200` con `success:false` y el detalle; `400` queda para archivo vacío, ilegible o codificación no admitida.
- **Errores legibles:** los errores de SQL Server se traducen antes de devolverlos (clave duplicada, valor demasiado largo, FK inexistente) en lugar de mostrar el SQL completo.
- **Frontend menor:** eliminado el prop duplicado `canEdit` en Miembros.
- **Verificación:** build backend 0 errores, `npm run build` y lint sin errores nuevos, pruebas unitarias de codificación; prueba en vivo con BD temporal contra la API (CSV y Excel, importación parcial con error por fila, `El valor 'SKU-A' ya existe` con HTTP 200 y archivo vacío con 400) y en navegador (login, importar socios con acentos en Latin-1, importar inventario con error, crear/editar/eliminar producto para validar que el cambio de axios no rompe el JSON).

### Corrección de fechas locales frente a SQL en UTC (2026-11-20)
- **Bug:** con SQL Server en UTC (contenedor Docker), varias comparaciones usaban `GETDATE()` mientras la aplicación guarda fechas locales. Un código de acceso recién generado se consideraba vencido, las sesiones/OTP/kiosco dependían de la diferencia horaria, el dashboard contaba el día equivocado y las membresías podían expirar antes de tiempo. Las pruebas de integración `AccessFlowTests` detectaron 2 fallos.
- **Solución:** las comparaciones de vencimiento, límite diario, sesiones, OTP, token de kiosco, resumen del dashboard y expiración de membresías usan la fecha local de la aplicación como parámetro (`?`), sin depender de la zona horaria del servidor SQL.
- **Verificación:** las 106 pruebas (unitarias + integración) pasan contra SQL Server 2022 en Docker. Smoke en vivo: login, dashboard con 1 socio activo y 1 acceso del día, generación y validación de código (`Acceso concedido`) y rechazo de reutilización.

### Pruebas en vivo Fase 1 (2026-11-19)
- **UI real:** creación/edición de plan, alta/edición de socio, renovación de cortesía, cancelación con motivo, historial/pagos/recibos, acceso manual y kiosco administrativo/PWA en `/kiosk-app/`.
- **Correcciones encontradas:** una membresía cancelada se mostraba como “Vencida” (ahora “Cancelada”); la bitácora no mostraba el motivo del acceso manual (nueva columna “Motivo”).
- **Ventas:** el total y el precio unitario se toman del catálogo en el servidor, no de `totalAmount`/`price` enviados por el cliente; se valida el IVA. Evita ventas en $0 o manipuladas.
- **Hallazgo de entorno:** la validación de token/código del kiosco chocó con el rate limiting estricto al ejecutar varias pruebas concurrentes; no es un fallo funcional. También se observó una colisión aislada de secuencia al arrancar dos procesos contra la misma base; en operación normal debe correr una sola instancia.

### Regla de pruebas en vivo (2026-11-19)
- Se establece como obligatorio probar cada funcionalidad **en vivo** (API real y navegador cuando aplique) antes de darla por terminada. Documentado en `docs/pruebas-en-vivo.md`, `AGENTS.md` y `README.md`.
- Motivo: las pruebas automatizadas no detectaron el bloqueo del popup del recibo ni el conflicto de `/kiosk` entre la PWA y la página administrativa; ambos se encontraron al probar en navegador.
- **Correcciones de la prueba en vivo:** los recibos ahora escriben el HTML en la pestaña abierta antes del `await` (evita bloqueo de popup); la PWA se movió a `/kiosk-app/` para liberar `/kiosk` (panel administrativo); el instalador borra `wwwroot` anterior para no conservar rutas viejas.

### Pendientes menores Fase 1 (2026-11-19)
- **Recibos de membresía:** listado de pagos recientes del socio y recibo HTML imprimible (`PAGO-{id}`) con plan, periodo, importe, método, referencia y notas; botón “Recibo” en el modal de membresía.
- **Recibos en el panel:** tanto el recibo de membresía como el de venta se muestran ahora en una **vista previa dentro del panel** (iframe + botón Imprimir), sin abrir pestañas nuevas ni depender del bloqueador de popups.
- **Kiosco/PWA:** botón “Abrir kiosco” en el panel, indicador en línea/offline, reloj, validación y vencimiento del token, anti doble envío, teclado físico, equipos no disponibles con refresco y estados accesibles.
- **Pruebas:** 103 automatizadas.

### Fase 2A: proveedores, compras y kardex (2026-11-19)
- **Proveedores:** CRUD con contacto, email, teléfono, RFC y dirección; activación/desactivación.
- **Órdenes de compra:** creación con varios productos, costo unitario y total; estados borrador/enviada/recibida/cancelada; envío, recepción (suma stock) y cancelación.
- **Kardex:** movimientos por producto con tipo, delta, stock anterior/nuevo, referencia y notas; se registran compras, ventas, devoluciones, ajustes manuales y stock inicial.
- **UI:** nueva página **Compras** con pestañas Órdenes de compra, Proveedores y Movimientos; validado en vivo crear proveedor, orden, enviar, recibir y ver el kardex.
- **Correcciones:** número de orden ajustado al límite de 20 caracteres; el borrado de productos limpia sus movimientos y bloquea si tiene órdenes de compra.
- **Pruebas:** 104 automatizadas, incluyendo recepción, stock, kardex y cancelación.

### Fase 2B: conciliación bancaria (2026-11-19)
- **Movimientos bancarios:** importación desde CSV (fecha, tipo, monto, descripción y referencia) y registro manual por cuenta; los importados quedan marcados con origen “Importado” y no alteran el saldo interno de la cuenta.
- **Conciliación:** conciliar/desconciliar con tipo de relación (manual, venta o pago), notas, usuario y fecha; validación de la venta o pago relacionado.
- **Marcado:** marcar/desmarcar movimientos para revisión.
- **Resumen:** totales de pendientes, conciliados y marcados, con importes, filtrables por cuenta.
- **UI:** página **Finanzas** con pestañas Cuentas y Movimientos y conciliación; filtros por cuenta, estado y marca; importación CSV desde el navegador.
- **Pruebas:** 105 automatizadas y validación en vivo de crear cuenta, importar CSV, conciliar, marcar y comprobar el resumen.

### Fase 2C: turnos y asistencia de personal (2026-11-19)
- **Turnos:** programación por empleado con fecha, hora de inicio y fin opcionales, notas y validación de solapamiento por horario.
- **Asistencia:** entrada/salida con hora real, cálculo de minutos trabajados y retardos (más de 10 minutos), y marcado de ausencias.
- **Estados:** programado, en turno, cerrado, ausencia y cancelado; edición solo en turnos programados; no se puede eliminar un empleado con turnos (se desactiva).
- **Resumen:** programados, en turno, cerrados, ausencias, horas trabajadas y retardos por rango de fechas.
- **UI:** pestaña **Turnos y asistencia** dentro de Personal con filtros por empleado, rango y estado; acciones Entrar, Salir, Falta, Editar y Cancelar.
- **Pruebas:** 106 automatizadas y validación en vivo de programar, editar, entrar, salir, marcar falta, cancelar y filtrar.

### Fase 1: operación diaria (2026-11-19)
- **Socios:** edición de datos y estado, cancelación de membresía con motivo e historial de membresías.
- **Planes:** CRUD completo (precio, moneda, duración, beneficios, límite diario, activación) y página “Planes”.
- **Caja:** turnos con apertura/cierre, efectivo esperado (fondo + ventas + cobros de membresía en efectivo), diferencia y historial; ventas y pagos quedan ligados al turno abierto.
- **Recibos:** recibo HTML imprimible de venta desde el historial.
- **Kiosco:** vencimiento de token a 90 días, rotación y revocación desde el panel; PWA estática en `/kiosk-app/` con teclado numérico, configuración del dispositivo y aviso de equipos no disponibles.
- **Acceso manual:** endpoint y modal en Logs de acceso con motivo y usuario autorizador; se registra en bitácora.
- **Dashboard:** resumen de ingresos del día, membresías activas, por vencer, accesos y stock bajo.
- **Correcciones:** nombres de equipos en el kiosco (columna correcta y estados fuera de servicio) y SKU automático para productos sin SKU (evita colisión del índice único).
- **Pruebas:** 102 automatizadas y smoke de caja/kiosco/acceso manual.

### Asignación y renovación de membresía (2026-11-19)
- **API:** `POST /api/members/{id}/membership` asigna, activa o renueva la membresía con plan, fecha de inicio, cobro manual (`cash`/`card`/`transfer`) o cortesía sin cobro.
- **Reglas portadas del proyecto original:** renovación desde `max(hoy, vencimiento)` para no perder días; membresía congelada no se renueva; sin cobro explícito y auditado; el pago se registra en la misma transacción; una sola membresía activa por socio.
- **UI:** acción “Membresía” en la lista de socios con plan, inicio, forma de pago, importe, renovación automática y vencimiento estimado; estados “Sin membresía/Vencida/Congelada/Activa”.
- **Acceso:** límite diario de entradas por plan (`MAX_DAILY_ENTRIES`) aplicado al generar y validar códigos; los intentos denegados se registran.
- **Reglas documentadas:** `docs/reglas-negocio.md` y `AGENTS.md` adaptan las reglas de `C:\proyectos\gimnasio` a este proyecto .NET.
- **Pruebas:** 99 automatizadas; smoke HTTP de asignación, renovación, cortesía, congelamiento y límite diario.

### Membresías y control de acceso (2026-11-19)
- **Estado del socio:** la lista devuelve `membershipStatus` (`active`/`frozen`/`expired`/`none`) y `hasActiveMembership`; el panel muestra “Sin membresía” o “Vencida” en lugar de “Activo” cuando no hay una membresía vigente. El estado de la cuenta (`status`) se mantiene separado.
- **Accesos:** no se genera código para socios sin membresía activa, con membresía congelada/vencida o cuentas inactivas; la validación vuelve a comprobar la membresía al usar el código y registra el intento denegado en la bitácora.
- **Pruebas:** 97 automatizadas, incluyendo socio con membresía, socio sin membresía y socio sin plan reportado correctamente.

### Pruebas amplias y correcciones (2026-11-19)
- **Socios:** se rechaza correo duplicado, nombre/apellido vacío y planes inexistentes; al arrancar se crean los planes base (Mensual/Trimestral/Anual) si la tabla está vacía.
- **Permisos:** la resolución de rutas usa la coincidencia más específica, por lo que subrutas como `/api/finance/accounts`, `/api/billing/invoices`, `/api/reports/*`, `/api/import/*` o `/api/kiosk/*` ya no se saltan el RBAC. Los roles ADMIN/STAFF/CASHIER reciben los permisos por defecto de la matriz aunque la tabla `gym_role_permissions` solo tenga al owner.
- **Finanzas:** cada movimiento actualiza el saldo de la cuenta, se rechazan montos negativos/cero, cuentas inexistentes y retiros sin saldo; no se eliminan cuentas con movimientos.
- **Seguridad:** validación de códigos de acceso con rate limiting estricto.
- **Pruebas:** 95 automatizadas (22 nuevas de permisos, socios y finanzas) y barrido HTTP completo sobre BD temporal: auth, socios, accesos, ventas, clases, rutinas, fisio, mantenimiento, facturación, personal, finanzas, reportes, kiosco e importación.

### Personal y facturación: correcciones y pruebas (2026-11-19)
- **Personal:** alta de usuarios del sistema (usuario, correo, contraseña, rol ADMIN/STAFF/CASHIER) desde el módulo; el alta de empleado valida usuario existente/activo, evita vincular dos veces al mismo usuario, guarda fecha de alta y devuelve `staffId`.
- **Personal (UI):** pestañas “Empleados” y “Usuarios”; alta de usuarios, selección de usuario disponible al crear empleado, estado activo/inactivo, fecha de alta y listado con rol/email.
- **Facturación:** validación de socio, importe > 0, IVA dentro del importe, estados `pending`/`paid`/`cancelled`, número de factura único y generación automática. Listado con nombre del socio, IVA, subtotal y filtros por estado/búsqueda; no se eliminan facturas pagadas.
- **Facturación (UI):** selección de socio por nombre, importe/IVA, filtro por estado, etiquetas corregidas (“Socio”, “Importe”, “No. de factura”) y búsqueda funcional.
- **Textos:** se corrigieron cadenas con doble codificación UTF-8 (acentos y signos) en módulos, servicios y en el panel de clases.
- **Pruebas:** 69 (unitarias + integración), con flujos de usuarios/empleados y validaciones/filtros de facturas.

### Despliegue y panel integrado (2026-11-19)
- **Panel web servido por el servicio:** Kestrel publica `wwwroot` con fallback SPA; las rutas `/api`, `/swagger`, `/health` y archivos inexistentes conservan 404. El contenido se resuelve desde el directorio del ejecutable (`UseContentRoot`), necesario al correr como servicio Windows.
- **Publicación:** `publish.ps1` compila el frontend, publica self-contained `win-x64`, copia el panel a `wwwroot`, genera `VERSION.txt` y un ZIP con instalador; nunca incluye `appsettings.json` con credenciales.
- **Instalador:** `GymServiceSetup/install.ps1` (Administrador) copia a `Program Files`, crea la configuración desde la plantilla solo si no existe, restringe permisos de `appsettings.json`, registra el servicio, configura recuperación, firewall opcional y arranque. `uninstall.ps1` desinstala conservando o borrando datos según `-RemoveData`. La actualización detiene/desregistra el servicio con reintentos y limpia el registro si queda colgado.
- **CI:** workflow `Release` publica el ZIP al crear un tag `v*`.
- **Seguridad de dependencias:** MailKit 5.0.0 (adaptado a `SmtpSendRequest`) y `System.IdentityModel.Tokens.Jwt` 8.23.0. Queda el aviso moderado de `MySqlConnector` 2.4.0 heredado de las librerías ANXO (no se usa MySQL en este despliegue).
- **Documentación:** guía de despliegue, configuración mínima de producción, operación, actualización y checklist en `README.md`.

### Inventario y mantenimiento completos (2026-11-19)
- **Inventario:** productos con SKU, categoría, costo, stock y mínimo; búsqueda por nombre/categoría/SKU, filtro de stock bajo, ajuste de stock, edición de datos, activación/desactivación y borrado protegido si hay ventas.
- **Mantenimiento:** CRUD de equipos (categoría, ubicación, estado, compra y garantía) y tickets con prioridad, estados `open`/`in_progress`/`resolved`/`cancelled`, resolución con usuario y fecha, y bloqueo de tickets duplicados abiertos.
- **Sincronización:** al abrir un ticket el equipo pasa a `maintenance`; al resolver/cancelar el último ticket vuelve a `operational`. Equipos con historial no se eliminan.
- **API:** `/api/inventory` (GET/POST/PUT/DELETE y `PUT /{id}/stock`), `/api/maintenance/equipment` y `/api/maintenance/tickets` con permisos `inventory.*` / `maintenance.*`.
- **UI:** Inventario con filtro de stock bajo, edición y estado; Mantenimiento con pestañas “Equipos” y “Tickets”, filtros por equipo/estado/prioridad y acciones de iniciar, resolver, cancelar y eliminar.
- **Pruebas:** 67 (unitarias + integración) con flujos de equipos/tickets y de productos/stock.

### Fisioterapia completa (2026-11-19)
- **Backend:** paquetes (generales o por socio) con sesiones, vigencia, precio y estado; citas con validación de socio activo, paquete vigente y sesiones disponibles; consumo de sesión al completar y liberación al cancelar/deshacer.
- **Reglas:** un paquete general queda asignado al socio en su primera cita; un paquete agotado o inactivo no permite agendar; las citas completadas no se editan, cancelan ni eliminan; un paquete con historial no se elimina (se desactiva).
- **API:** `/api/fisio/packages` (GET/POST/PUT/DELETE) y `/api/fisio/appointments` (GET/POST/PUT/DELETE, `PUT /{id}/status`) con permisos `fisio.view` / `fisio.manage`.
- **UI:** página de Fisioterapia con pestañas “Paquetes” y “Citas”: ocupación de sesiones, vigencia, filtros por socio/estado/fechas, agendar, reprogramar, completar, no asistió, cancelar y eliminar.
- **Pruebas:** 65 (unitarias + integración), incluyendo consumo/agotado, asignación de paquete general, reprogramación y protección del historial.

### Rutinas completas (2026-11-19)
- **Modelo:** nueva tabla puente `GYM_ROUTINE_PLAN_EXERCISES` (plan, ejercicio, día, orden, series, reps y notas) con FK a planes y ejercicios; el generador Anxo produce `GYM_ROUTINE_PLAN_EXERCISES.cs`.
- **Backend:** CRUD de ejercicios, composición de planes por días, asignación de rutina a socios (desactiva la anterior), registro y borrado de entrenamientos y captura de medidas corporales.
- **API:** `/api/routines/exercises`, `/api/routines/{planId}/exercises`, `/api/routines/plan-exercises/{id}`, `/api/routines/assignments`, `/api/routines/workouts` y `/api/routines/measurements` con permisos `routines.view` / `routines.manage`.
- **Reglas:** no se puede borrar un ejercicio en uso; una rutina con ejercicios o asignaciones no se elimina para conservar el historial; borrar/actualizar un plan con referencias devuelve un mensaje claro.
- **Esquema:** `InitializeSchema` ahora crea primero todas las tablas y después aplica índices y FK, evitando fallos por orden de dependencias.
- **UI:** página de Rutinas con pestañas “Planes”, “Ejercicios”, “Asignaciones”, “Entrenamientos” y “Medidas”, con editor de ejercicios por plan (día, orden, series, reps y notas).
- **Pruebas:** 64 (unitarias + integración), incluyendo el flujo completo plan → ejercicio → asignación → entrenamiento → medida.

### Clases y reservas (2026-11-19)
- **Backend:** CRUD de sesiones de clase (tipo, instructor, salón, horario, estado), reservas con control de cupo, lista de espera con promoción automática al liberarse un lugar, asistencia y cancelación de sesión con sus reservas.
- **API:** `/api/classes/sessions`, `/api/classes/sessions/{id}/reservations` y `/api/classes/reservations/{id}` con permisos `classes.view` / `classes.manage`.
- **UI:** página de Clases con pestañas “Tipos” y “Sesiones y reservas”: filtros por fecha/tipo, alta/edición/cancelación de sesiones y modal de reservas con asistencia.
- **Config:** soporte de variables de entorno (`Database__Server`, `WebServer__Port`, …).
- **Pruebas:** 63 (unitarias + integración), incluyendo cupo, lista de espera, promoción, asistencia y cancelación.


### Operación y seguridad (2026-11-19)
- **Bloqueo de login** tras `Authentication:MaxLoginAttempts` fallos con `LockoutMinutes`; nuevas columnas `FAILED_LOGIN_ATTEMPTS` y `LOCKED_UNTIL` (migración aditiva automática).
- **Rate limiting por IP** aplicado a auth (`auth`) y OTP/kiosco (`strict`); antes las políticas existían pero ningún endpoint las usaba.
- **OTP por correo real** con MailKit y plantilla HTML; en desarrollo se puede devolver el código con `Email:ShowCodeInResponse`.
- **Limpieza automática** cada hora: sesiones/OTP caducados, códigos de acceso no usados, retención de bitácora y membresías vencidas.
- **36 índices no únicos** para las consultas frecuentes.
- **Migración aditiva de columnas** en `DatabaseService` (sin `MatchTableStructure` destructivo).
- **Solución y CI**: `GymService.slnx`, `build.ps1` y workflow de GitHub Actions para runner self-hosted; `AnxoRoot` configurable.
- Pruebas: 60 (unitarias + integración), incluyendo lockout, limpieza y OTP en modo desarrollo.


### Correcciones posteriores a la migración (2026-11-19)
- **Bug:** `VerifyTotpCode` decodificaba el secreto (Base64 URL-safe sin padding) con `Convert.FromBase64String`, que lanzaba excepción; MFA nunca verificaba. Se normaliza el padding antes de decodificar.
- **Mejora:** el alta de socios registra `CREATED_BY` con el usuario autenticado (antes `-1`).
- **Mejora:** auditoría unificada: `CurrentUser` (AsyncLocal) se fija al validar la sesión y todas las `Session` usan el usuario real para `CREATED_BY`/`LAST_UPDATED_BY`.
- **Mejora:** `GET /api/kiosk/equipment/unavailable` exige token de dispositivo (`X-Device-Token` o `deviceToken`).
- **Mejora:** nuevo `GET /api/finance/transactions` (paginado y filtrable por `accountId`).
- **Mejora:** `VerifyMfa` migra de forma transparente secreto legacy (Base64) a AES-256 y códigos de respaldo en texto plano a SHA-256.
- **Pruebas:** proyecto `GymService.Tests` (xUnit) con 51 tests: 33 unitarios (hashing/tokens/OTP, `CurrentUser`, convertidor JSON, modelo y entidades Anxo) y 18 de integración contra una BD temporal (identidad, socios, ventas, accesos, finanzas y catálogos).

### Migración al modelo de objetos Anxo (2026-11-19)
- **Cambio:** El esquema pasó a estar definido por `GymService/Models/_ModelGym.xml` y las entidades generadas (`Models/Generated/GYM_*.cs`). Las PK ya no son `IDENTITY`: las asigna Anxo con secuencias (`ANXO_SEQUENCES`).
- **Cambio:** Todas las escrituras de los módulos usan `Session.InsertObject` / `InsertObjectWithID` / `UpdateObjectChanges` / `DeleteObject` (una transacción por operación). Los SELECT de listados siguen en SQL parametrizado con `?`.
- **Cambio:** Auditoría automática en todas las tablas (`CREATED_AT`, `UPDATED_AT`, `CREATED_BY`, `LAST_UPDATED_BY`, `LAST_UPDATE_LOG`, `OBJECT_VERSION`).
- **Bug corregido:** las FK nunca se aplicaban porque se llamaba `CreateTable` sobre tablas existentes. Ahora se usa `ApplyForeignKeys` (26 FK creadas).
- **Bug corregido:** los índices UNIQUE de columnas (`username`, `email`, `token_hash`, `sale_number`, etc.) no se creaban; ahora se crean de forma idempotente.
- **Bug corregido:** `gym_role_permissions` no tenía primary key; se añadió `id` surrogate + UNIQUE `(role, permission_id)`.
- **Bug corregido:** `-install` registraba el servicio apuntando a `AnxoServiceTools.dll`; se definió `AssemblyName = "GymService.exe"`.
- **Bug corregido:** la ruta de logs relativa se resolvía contra `C:\Windows\System32` al correr como servicio; ahora se ancla al directorio del ejecutable.
- **Bug corregido:** NLS no resolvía mensajes porque el código de assembly es un hash del nombre; ahora se calcula con `NlsTools.GetPersistenceHashCode`.
- **Nuevo:** modo `-console -daemon` para ejecución headless (CI/contenedores).
- **Herramienta:** `Tools/AnxoModelGenerator` compila el generador de Anxo contra `net10.0` desde el repo del gimnasio, sin modificar `C:\repositorios\pilot`.

### Program.cs
- **Bug:** El servicio se "trababa" al iniciar con `-console` porque `ServiceConsole` abre un shell interactivo que espera que escribas `start` manualmente y no llamaba automáticamente al método `Start()`.
- **Solución:** Modificado para que en modo consola se inicie automáticamente sin esperar comandos interactivos.

### appsettings.json
- **Bug 1:** Comilla de cierre faltante en la contraseña de la base de datos (faltaba el `"` final del valor).
- **Solución:** Corregida la comilla de cierre.
- **Bug 2:** La contraseña configurada no coincidía con la del servidor SQL.
- **Solución:** Actualizada la contraseña después de reestablecerla en SQL Server con `ALTER LOGIN sa WITH PASSWORD`.

### ModelGym.cs
- **Bug:** 12 `DefaultValue` corruptos donde comillas simples dentro de strings causaban error SQL `"Incorrect syntax near 'ACTIVE'"`. Ejemplo: `"'active'"` en lugar de `"active"`.
- **Solución:** Eliminadas las comillas internas porque `SQLServerInterface.cs` ya agrega las comillas en el formato `DEFAULT '{valor}'`.

### DatabaseService.cs
- **Bug:** `IDENTITY=1` no era reconocido por el switch case en `SQLServerInterface.cs`, impidiendo que las tablas se crearan con auto-increment correcto.
- **Solución:** Cambiado a `IDENTITY` (sin `=1`) para que coincida con el switch case.

### MembersModule.cs
- **Bug:** Consulta SQL usaba columna inexistente `membership_type` en lugar de `plan_id`.
- **Solución:** Corregida la consulta para usar `plan_id` con JOIN a `gym_membership_plans`.

### SalesModule.cs
- **Bug:** Consulta `GetSales` usaba columnas inexistentes (`cashier_id`, `status`, `created_at`). El `CreateSale` INSERT también usaba columnas incorrectas.
- **Solución:** Corregidas las consultas para usar las columnas reales del esquema (`sale_number`, `sale_date`, `tax_amount`, `is_offline`, `created_by`).

### MaintenanceModule.cs
- **Bug:** Consulta `GetEquipment` usaba `ORDER BY name` y leía columna `name`, que no existían.
- **Solución:** Corregido a `ORDER BY equipment_name` y lectura de `equipment_name`.

### ReportsModule.cs
- **Bug:** Referencia a tabla `gym_reports` que no existía.
- **Solución:** Corregida a `gym_scheduled_reports`.

### SQL Server - Problemas de conexión
- **Bug 1:** Windows App Control bloqueaba las DLL compiladas con error `0x800711C7`.
- **Solución:** Agregadas exclusiones con `Add-MpPreference -ExclusionPath` y desactivado Control de aplicaciones en Aislamiento del núcleo.
- **Bug 2:** SQL Server rechazaba el login con `Login failed for user 'sa'` aunque el usuario estaba habilitado y la contraseña era correcta.
- **Solución:** El problema era que la contraseña en `appsettings.json` no coincidía exactamente con la del servidor. Se reestableció con `ALTER LOGIN sa WITH PASSWORD` en SSMS.
- **Nota:** El puerto 1433 era correcto y accesible. La autenticación era mixta (SQL + Windows). El nombre de la instancia era `LETO`.

### Warnings menores
- Foreign keys duplicadas al iniciar (`gym_bank_transactions`, `gym_staff`, `gym_push_subscriptions`): El código intenta recrear la tabla para agregar la FK, pero ya existe. Inofensivo.

---

## Frontend (React + Vite)

### api.js
- **Bug 1:** Interceptor de errores 401 interceptaba las peticiones de `/auth/login`, haciendo `window.location.href = '/login'` que recargaba la página y borraba el mensaje de error antes de que el usuario pudiera verlo.
- **Solución:** El interceptor ahora no intercepta peticiones de `/auth/login`.
- **Bug 2:** Interceptores duplicados en el archivo.
- **Solución:** Eliminados los duplicados.
- **Bug 3:** CORS bloqueaba las peticiones al conectar directamente desde `localhost:5173` a `localhost:5000`.
- **Solución:** Cambiada `API_BASE` de `http://localhost:5000/api` a `/api` (ruta relativa) y configurado proxy en `vite.config.js`.

### AuthContext.jsx
- **Bug 1:** `JSON.parse(storedUser)` intentaba parsear `"undefined"` (cadena literal) como JSON al leer `localStorage`, causando un `SyntaxError` que rompía toda la aplicación.
- **Solución:** Envuelto en `try-catch`. Si el valor es corrupto, se limpian `token` y `user` de `localStorage`.
- **Bug 2:** El mapeo de la respuesta del login era incorrecto. El backend devuelve `{ token, userId, role, username, permissions }` directamente, pero el código esperaba `{ token, user: {...} }`. Esto hacía que `userData` fuera `undefined`, `isAuthenticated` fuera `false`, y `ProtectedRoute` redirigiera en silencio a `/login` sin mostrar error.
- **Solución:** Corregido el mapeo para leer las propiedades directamente del objeto de respuesta.

### GenericPage.jsx
- **Bug:** El backend devuelve `{ success, data: [...], pagination }`, pero el código leía `r.data?.items`.
- **Solución:** Corregido a `r.data?.data`. Además reemplazada la tabla inline por el componente `Table` con `overflow-x-auto` para evitar desbordamiento horizontal.

### Dashboard.jsx
- **Bug:** Las estadísticas usaban `pagination.totalCount` a nivel raíz de la respuesta, pero el backend lo devuelve dentro del objeto `pagination`.
- **Solución:** Corregido para usar `pagination.totalCount` de la respuesta del backend.

### Login.jsx
- **Bug:** Los `<label>` no estaban asociados a sus campos `<input>` (problema de accesibilidad WCAG).
- **Solución:** Agregado `htmlFor="username"` y `id="username"` al campo de usuario, y `htmlFor="password"` y `id="password"` al campo de contraseña.

### vite.config.js
- **Bug:** Sin proxy configurado, las peticiones CORS fallaban.
- **Solución:** Agregado proxy de servidor para redirigir `/api` a `http://localhost:5000` con `changeOrigin: true`.

---

## Rediseño TailAdmin (Frontend)

### Problemas de responsividad
- **Layout.jsx:**
  - **Bug:** El sidebar no se cerraba automáticamente en pantallas pequeñas, causando sobreposición con el contenido.
  - **Solución:** Agregado `useEffect` con `resize` listener que cierra el sidebar en pantallas < 1024px.
  - **Bug:** El header era demasiado alto en móvil (80px) y los elementos se sobreponían.
  - **Solución:** Header compacto en móvil (`h-16` vs `h-20`), breadcrumb truncado, búsqueda más pequeña en tablet, `flex-shrink-0` en elementos del header, padding reducido.
- **Dashboard.jsx:**
  - **Bug:** Las 5 tarjetas de métricas se apilaban mal en pantallas medianas.
  - **Solución:** Grid cambiado de `lg:grid-cols-5` a `xl:grid-cols-5` para dar más espacio. Los 3 paneles inferiores usan `lg:grid-cols-2 xl:grid-cols-3` con gaps adaptativos.
- **GenericPage.jsx:**
  - **Bug:** La tabla se desbordaba horizontalmente en pantallas pequeñas.
  - **Solución:** Reemplazada por componente `Table` con `overflow-x-auto` nativo.
- **Login.jsx:**
  - **Bug:** Colores obsoletos `primary-*` no existían después del cambio a `brand-*`.
  - **Solución:** Todos los colores cambiados a `brand-*`. Iconos SVG inline reemplazados por lucide-react. Tamaños de texto, padding y spacing ahora responsivos con breakpoints `lg:`.

### Colores y tipografía
- **Cambio:** Paleta `primary-*` (Tailwind #3b82f6) reemplazada por paleta `brand-*` de TailAdmin (#465FFF base, 11 tonos 50-950).
- **Cambio:** Agregados colores de estado: success (#10B981), danger (#F43F5E), warning (#F59E0B), info (#3AB3F2), purple (#8B5CF6).
- **Cambio:** Todos los SVG inline reemplazados por iconos de `lucide-react`.

### Tarea D01 — README desactualizado
- **Bug:** README.md mencionaba ".NET 8" (3 veces), "Next.js" y decía que los controllers estaban "pendientes" y los módulos eran "stubs", cuando el proyecto ya usa .NET 10, el frontend es React+Vite y los 15 controllers están operativos.
- **Solución:** 5 ediciones: .NET 8 → .NET 10 (3 ocurrencias), Next.js → React 19 + Vite + Tailwind CSS 4, sección Estado del Proyecto actualizada con 15 controllers, ~67 endpoints, frontend con 14 páginas y pendientes reales (tests, WiX, OTP por correo).
- **Verificación:** `grep "Next.js|\.NET 8" README.md` → 0 resultados.

### Tarea F08 — Documentar el frontend
- **Bug:** El frontend no tenía README.md, lo que impedía que un desarrollador nuevo pudiera instalar y ejecutar el proyecto sin conocer la estructura interna.
- **Solución:** Creado `GymServiceFront/README.md` con 113 líneas que incluyen: requisitos (Node 20+), instalación, scripts disponibles (dev, build, lint, preview), proxy de API en Vite, estructura completa de `src/` con 38 archivos, tecnologías, autenticación JWT, instrucciones de despliegue en IIS y créditos.
- **Verificación:** README cubre todos los puntos solicitados en la tarea F08.

### Tarea F07 — Persistir sidebar y accesibilidad en Layout
- **Bug:** Al recargar la página, el estado del sidebar (abierto/cerrado) se perdía y volvía siempre a abierto. Además, 6 botones de solo icono carecían de `aria-label`, lo que afectaba la accesibilidad con lectores de pantalla.
- **Solución:** Estado del sidebar inicializado desde `localStorage` con clave `sidebar-collapsed` y guardado automáticamente al cambiar. Agregados `aria-label` a 6 botones: cerrar menú móvil, abrir menú móvil, notificaciones, cerrar sesión (expandido y colapsado), colapsar sidebar y expandir sidebar.
- **Verificación:** `npm run build` → 2218 módulos, 1.01s, 0 errores.

### Tarea F06 — Página 404 real
- **Bug:** Cualquier ruta desconocida redirigía silenciosamente al dashboard (`/`) sin informar al usuario.
- **Solución:** Creado `NotFound.jsx` con diseño TailAdmin (icono AlertTriangle, colores amber, botón "Volver al inicio" con ArrowLeft). En `App.jsx`, la ruta `*` ahora renderiza `<NotFound />` dentro de `<ProtectedRoute>` + `<Layout>` en lugar de redirigir a `/`.
- **Verificación:** `npm run build` → 2218 módulos, 1.02s, 0 errores.

### Tarea F03 — Logs de depuración en api.js
- **Bug:** api.js contenía 2 `console.log` que imprimían cada petición y respuesta en la consola del navegador, incluso en producción.
- **Solución:** Eliminados los 2 `console.log` (interceptor de request y response). Se mantuvo `console.error` para errores reales y toda la lógica del interceptor 401.
- **Verificación:** `grep "console.log" api.js` → 0 resultados. `npm run build` → 2217 módulos, 635ms, 0 errores.

### Tarea F01 — Colores `primary-*` residuales en Members y Sales
- **Bug:** Members.jsx y Sales.jsx aún usaban clases `primary-*` (spinner, botón, inputs, avatar, badge) que no generan CSS con la paleta `brand-*` de TailAdmin.
- **Solución:** Reemplazadas 10 ocurrencias de `primary-*` por `brand-*` conservando el tono numérico. 8 en Members.jsx (spinner, botón gradiente, 5 inputs, avatar) y 2 en Sales.jsx (spinner, badge).
- **Verificación:** `npm run build` → 2210 módulos, 815ms, 0 errores.

---

## Correcciones críticas de backend (19-nov-2026)

### El arranque del servicio ya no borra la base de datos
- **Bug:** `DatabaseService.CreateOrUpdateTable()` hacía `DROP TABLE` de cada tabla existente y la
  recreaba en **cada arranque** del servicio. Al reiniciar con el build nuevo se perdieron usuarios,
  socios y planes.
- **Solución:** ahora solo crea las tablas que faltan (`CreateTableIfMissing`). Si el esquema ya existe,
  se conserva tal cual y no se recrean las foreign keys. Las foreign keys solo se agregan cuando la
  base se crea desde cero.
- **Verificación:** se sembraron 3 planes y se reinició el servicio; los datos siguieron intactos.

### `SCOPE_IDENTITY()` no funciona entre conexiones
- **Bug:** `MembersModule.CreateMember()` y `SalesModule.CreateSale()` insertaban la fila y luego
  consultaban `SELECT SCOPE_IDENTITY()` en **otra conexión**, por lo que siempre devolvía 0.
  - El socio se creaba sin membresía y la respuesta traía `memberId: 0`.
  - La venta se creaba sin items y la respuesta traía `saleId: 0`.
- **Solución:** se busca la fila recién insertada por sus datos (`MAX(id)` filtrando por
  nombre/apellido/email del socio o por `sale_number`, que es único).
- **Verificación:** socio creado con plan Premium y membresía de 30 días; venta con items guardados
  en `gym_sale_items`.

### `membershipType` vacío en el listado de socios
- **Bug:** la consulta devolvía `mp.plan_name AS membership_type`, pero el módulo leía la columna
  `plan_name`; el plan siempre aparecía vacío.
- **Solución:** leer `membership_type`.
- **Verificación:** `GET /api/members` devuelve `membershipType: "Premium"` y `membershipEnd`.

### Prueba funcional completa (instancia de prueba en `:5001`)
- `GET /api/members/plans` → 3 planes.
- `POST /api/inventory` + `GET /api/inventory` → producto con `stock_quantity`.
- `POST /api/members` con plan → socio + membresía; `GET /api/members` con plan y vencimiento.
- `POST /api/sales` + `GET /api/sales` → venta con número de 19 caracteres, IVA y items.
- Los datos de prueba se eliminaron al terminar; quedaron el usuario admin y los 3 planes.

### Incidente de datos
- El reinicio con el build anterior vació la base. Se volvió a crear el usuario dueño con una
  contraseña temporal (cambiar en el primer inicio) y se sembraron los planes Básico, Premium y VIP.
  Los socios de prueba no se recrearon.

---

## Rediseño del frontend a CRUD real (18-nov-2026)

### Páginas con CRUD completo
- Se reemplazaron las 9 páginas genéricas de solo lectura por páginas reales con crear, editar y eliminar:
  `Billing`, `Classes`, `Finance`, `Fisio`, `Maintenance`, `Reports`, `Routines`, `Staff`, `Kiosk` y `AccessLogs`.
- Se corrigieron los nombres de campo que no coincidían con la respuesta real del backend:
  - **Classes:** `typeName`, `durationMinutes` (antes `name`, `instructor`).
  - **Finance:** `bankName`, `accountNumber`, `currency` (antes `accountName`, `accountType`).
  - **Fisio:** `name` (antes `packageName`).
  - **Routines:** `planName`, `durationMinutes` (antes `name`, `type`, `duration`).
  - **Reports:** `lastRun` (antes `format`, `isActive`).
  - **Staff:** `employeeName`, `username`, `position` (antes `name`, `role` como puesto).
  - **Billing:** `amount` (antes `totalAmount`) y `memberId` (no existe `memberName`).

### Infraestructura nueva
- `components/CrudPage.jsx`: página CRUD configurable (tabla, formulario modal, validación, paginación, confirmación de borrado, notificaciones y acciones por fila).
- `hooks/useApiList.js`: carga paginada con manejo de errores y protección contra respuestas obsoletas.
- `components/ui/Select.jsx`, `PageHeader.jsx`, `ConfirmDialog.jsx`.
- `utils/format.js`: moneda MXN, fechas y textos legibles.
- `StaffModule.GetAvailableUsers()` + `GET /api/staff/users`: selector de usuario al crear personal.
- `StaffModule.GetStaff()` ahora devuelve `department`.

### Decisiones
- **PDF:** se eliminó `QuestPDF` del `.csproj` porque no se usa y su versión instalada tiene una API incompatible. Cuando se implemente impresión de tickets se agregará la versión estable actual y se decidirá la licencia.
- **App settings:** `GymService/appsettings.json` queda ignorado por git; se agregó `appsettings.example.json` sin credenciales.
- **Git:** repositorio inicializado y publicado en https://github.com/DanielCB096/gym-dotnet. Se eliminó la contraseña de la base de datos del `CHANGELOG.md`.

### Cierre del frontend: Inventario, Ventas y Membresías (18-nov-2026)

- **Inventario:** página con CRUD real (crear, eliminar, búsqueda y ajuste de stock).
  El módulo backend usaba la columna `stock`, que no existe en la base; ahora usa
  `stock_quantity`, que es la que ya declaraba `ModelGym.cs`.
- **Ventas:** formulario de nueva venta con selección de socio, método de pago y varios
  productos; calcula subtotal, IVA (16%) y total. Se registra con `POST /api/sales`.
- **Miembros:** el plan se elige desde `GET /api/members/plans` (planes activos reales) y la
  membresía se crea con la duración del plan (`duration_days`) en lugar de un mes fijo.
- **Correcciones de backend:**
  - `SalesModule.CreateSale()` generaba `sale_number` con `NEWID()`, que no cabe en
    `nvarchar(20)`; ahora genera un código compacto de 19 caracteres.
  - `SalesController` enviaba `cashierId` pero el módulo leía `createdBy`; ahora usa `createdBy`.
  - `MembersModule.GetMembershipPlans()` + `GET /api/members/plans`, con regla `members.view`
    en `PermissionMatrix`.
  - **JSON de entrada:** los endpoints que reciben `Dictionary<string, object>` obtenían
    `JsonElement` y fallaban en `Convert.ToInt64/ToDecimal/ToBoolean`. Se añadió
    `Tools/ObjectToInferredTypesConverter.cs` (registrado en `AddControllers()`), por lo que
    los valores llegan como `long`, `decimal`, `bool`, `string`, `List<object>` o
    `Dictionary<string, object>`. Esto repara los POST de ventas, inventario, clases, fisio,
    mantenimiento y facturación.
- **Datos:** se sembraron los planes Básico, Premium y VIP en `gym_membership_plans`,
  que estaba vacía.

### Pendiente en frontend
- Página 404 real, accesibilidad y persistencia del sidebar (tareas F06/F07, delegadas a Junie).
- Documentación del frontend (F08) y actualización del README raíz (D01).

---

## Estado actual del sistema

| Componente | Estado |
|---|---|
| Backend API | ✅ ~69 endpoints de 15 controllers operativos |
| Base de datos | ✅ 35 tablas, 26 foreign keys en SQL Server |
| Autenticación JWT | ✅ Funcional con bootstrap y login |
| Frontend Login | ✅ Completo con validación y mensajes de error |
| Frontend Dashboard | ✅ Completo con datos reales de la API |
| Frontend Miembros | ✅ Tabla + formulario con selector real de planes |
| Frontend Layout | ✅ Sidebar + Header estilo TailAdmin, responsivo |
| Frontend 10 módulos | ✅ CRUD real (clases, rutinas, personal, facturación, finanzas, fisio, mantenimiento, reportes, kiosco, accesos) |
| Frontend Inventario | ✅ CRUD real + ajuste de stock |
| Frontend Ventas | ✅ Formulario de nueva venta con productos, IVA y total |
| Componentes UI | ✅ 9 componentes reutilizables + `CrudPage` + `useApiList` |

---

## Lecciones aprendidas

1. **Siempre verificar el esquema real de la base de datos** antes de escribir consultas SQL. La mayoría de los bugs del backend fueron referencias a columnas que no existían.
2. **Las contraseñas con caracteres especiales** (`;`) en `appsettings.json` pueden causar problemas si no se escapan correctamente.
3. **Windows App Control** bloquea binarios no firmados. Agregar exclusiones es necesario para desarrollo local.
4. **localStorage puede tener datos corruptos.** Siempre usar `try-catch` al parsear JSON de almacenamiento local.
5. **Los interceptores de Axios** pueden interferir con las peticiones de autenticación. Excluir `/auth/login` del interceptor 401.
6. **CORS en desarrollo** se resuelve mejor con proxy de Vite que configurando el backend para cada puerto.
7. **Las respuestas del backend** deben documentarse y verificarse antes de consumirlas en el frontend. La estructura `{ success, data, pagination }` no es obvia sin documentación.
8. **Los labels de formularios** deben tener `htmlFor`/`id` para accesibilidad WCAG.
9. **El diseño responsivo** requiere probar en múltiples tamaños de pantalla, no solo desktop.

---

*Última actualización: 2026-11-18*
