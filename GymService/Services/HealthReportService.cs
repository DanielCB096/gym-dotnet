using SistemaMaestro.Core.Health;

namespace GymService.Services
{
    /// <summary>
    /// Escribe health.json con versión, licencia y estado del respaldo. Centro Fit
    /// usa SQL Server y todavía no tiene respaldo integrado; el reporte lo declara.
    /// </summary>
    public sealed class HealthReportService
    {
        private readonly LicenseService _license;
        private readonly string _path;

        public HealthReportService(LicenseService license, string? path = null)
        {
            _license = license;
            _path = string.IsNullOrWhiteSpace(path)
                ? System.IO.Path.Combine(AppContext.BaseDirectory, "health.json")
                : path;
        }

        public string Path => _path;

        public HealthReport Write()
        {
            var license = _license.GetInfo();
            var warnings = new List<string> { "Sin respaldo de SQL Server configurado." };
            if (license.Status.ShowWarning) warnings.Add(license.Status.Detail);
            if (!license.PublicKeyConfigured) warnings.Add("No se encontró la llave pública de Centro Fit.");

            var report = new HealthReport
            {
                Product = "centrofit",
                AppVersion = typeof(HealthReportService).Assembly.GetName().Version?.ToString(3) ?? "0.0.0",
                SchemaVersion = 0,
                GeneratedAt = DateTimeOffset.Now,
                License = LicenseSummary.FromStatus(license.Status),
                LastBackup = null,
                Warnings = warnings,
                Notes = "SQL Server; esquema sin versión pública."
            };

            var directory = System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(_path));
            if (!string.IsNullOrWhiteSpace(directory)) Directory.CreateDirectory(directory);
            File.WriteAllText(_path, HealthCodec.Create(report));
            return report;
        }
    }
}
