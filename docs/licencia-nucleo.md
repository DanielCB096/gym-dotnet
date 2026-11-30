# Licencia offline — Centro Fit

**Estado:** integrada desde `SistemaMaestro.Core` 0.2.3.
**Producto en la licencia:** `centrofit`.
**Política:** solo avisa; nunca bloquea accesos, ventas ni la operación.

## Cómo funciona

- Prueba de **30 días** desde el primer arranque.
- La licencia es perpetua; el soporte tiene fecha y solo genera aviso.
- El archivo `.sml` se pega en **Licencia** dentro del panel, con permiso
  `admin.settings`.
- La llave pública vive en `GymService/licencia-publica.pem`.
- La llave privada vive fuera del repositorio:
  `%USERPROFILE%\.sistema-maestro\gym-private.pem`.

## Rutas

- Licencia: `licensing/licencia.sml` (relativa al ejecutable, configurable en
  `Licensing:Directory`).
- Estado de prueba: `licensing/licencia-estado.json`.
- El respaldo de la base no incluye la licencia; se puede volver a importar.

## Emitir

```powershell
cd C:\proyectos\sistema-maestro-core
dotnet run --project src/SistemaMaestro.Cli -- issue `
  --product centrofit --customer "Centro Fit" --license-id CF-001 `
  --seats 1 --support-until 2027-11-30 --features "centrofit" `
  --private "$env:USERPROFILE\.sistema-maestro\gym-private.pem" `
  --out licencia-centrofit.sml
```

## API

| Método | Ruta | Permiso |
|---|---|---|
| GET | `/api/license` | `admin.settings` |
| POST | `/api/license` | `admin.settings` |

El GET devuelve `status` (`level`, `title`, `detail`, `trialDaysRemaining`,
`supportUntil`, `showWarning`) y las rutas del archivo.

## Salud

- `health.json` se escribe al arrancar con producto `centrofit`, versión, licencia y avisos.
- `GET /api/health/report` lo regenera y devuelve; permiso `admin.settings`.
- Publica una copia en `%ProgramData%\SistemaMaestro\health\centrofit.json` para el panel del dueño.
- Centro Fit aún no tiene respaldo de SQL Server integrado; el reporte lo declara como aviso.

## Pruebas

- `LicenseServiceTests`: prueba, importación, producto equivocado, soporte
  vencido, falta de llave pública y persistencia entre días.
- `PermissionCoverageTests` valida que `/api/license` tenga permiso.
