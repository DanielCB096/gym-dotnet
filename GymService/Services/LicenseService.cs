using System.Text.Json;
using Microsoft.Extensions.Configuration;
using SistemaMaestro.Core.Licensing;

namespace GymService.Services
{
    public sealed record LicenseInfo(
        LicenseStatus Status,
        bool LicenseFileExists,
        string LicensePath,
        bool PublicKeyConfigured);

    /// <summary>
    /// Licencia offline de Centro Fit basada en SistemaMaestro.Core. Solo avisa:
    /// nunca bloquea el acceso ni la operación del gimnasio.
    /// </summary>
    public sealed class LicenseService
    {
        public const string Producto = "centrofit";

        private readonly string _licensePath;
        private readonly string _statePath;
        private readonly string _publicKeyPem;
        private readonly Func<DateTime> _now;

        public LicenseService(IConfiguration configuration, Func<DateTime>? now = null, string? publicKeyPem = null)
        {
            var baseDirectory = AppContext.BaseDirectory;
            var configured = configuration["Licensing:Directory"];
            var directory = string.IsNullOrWhiteSpace(configured)
                ? Path.Combine(baseDirectory, "licensing")
                : Path.IsPathRooted(configured)
                    ? configured
                    : Path.Combine(baseDirectory, configured);

            _licensePath = Path.Combine(directory, "licencia.sml");
            _statePath = Path.Combine(directory, "licencia-estado.json");
            var publicKeyPath = Path.Combine(baseDirectory, "licencia-publica.pem");
            _publicKeyPem = !string.IsNullOrWhiteSpace(publicKeyPem)
                ? publicKeyPem
                : File.Exists(publicKeyPath) ? File.ReadAllText(publicKeyPath) : string.Empty;
            _now = now ?? (() => DateTime.Now);
        }

        public LicenseInfo GetInfo()
        {
            var exists = File.Exists(_licensePath);
            var verification = new LicenseVerification(false, null, "No hay licencia.");
            if (exists)
            {
                try
                {
                    verification = LicenseCodec.Verify(
                        File.ReadAllText(_licensePath), _publicKeyPem, Producto);
                }
                catch (IOException)
                {
                    verification = new LicenseVerification(false, null, "No se pudo leer la licencia.");
                }
            }

            var today = DateOnly.FromDateTime(_now());
            var firstRun = ReadOrCreateFirstRun(today);
            var evaluado = verification.License ?? (exists ? new LicensePayload() : null);
            var status = LicenseEvaluator.Evaluate(
                evaluado, verification.IsValid, firstRun, today);

            return new LicenseInfo(
                status,
                exists,
                _licensePath,
                !string.IsNullOrWhiteSpace(_publicKeyPem));
        }

        public LicenseInfo Import(string content)
        {
            var verification = LicenseCodec.Verify(content, _publicKeyPem, Producto);
            if (!verification.IsValid)
            {
                throw new InvalidOperationException(verification.Error);
            }

            var directory = Path.GetDirectoryName(Path.GetFullPath(_licensePath));
            if (!string.IsNullOrWhiteSpace(directory)) Directory.CreateDirectory(directory);

            var temporary = _licensePath + ".tmp";
            File.WriteAllText(temporary, content);
            File.Move(temporary, _licensePath, overwrite: true);

            return GetInfo();
        }

        private DateOnly ReadOrCreateFirstRun(DateOnly today)
        {
            try
            {
                if (File.Exists(_statePath))
                {
                    using var document = JsonDocument.Parse(File.ReadAllText(_statePath));
                    if (document.RootElement.TryGetProperty("firstRun", out var value) &&
                        DateOnly.TryParse(value.GetString(), out var firstRun))
                    {
                        return firstRun;
                    }
                }
            }
            catch (JsonException)
            {
                // Estado corrupto: se reinicia la prueba.
            }

            var directory = Path.GetDirectoryName(Path.GetFullPath(_statePath));
            if (!string.IsNullOrWhiteSpace(directory)) Directory.CreateDirectory(directory);
            File.WriteAllText(_statePath,
                JsonSerializer.Serialize(new { firstRun = today.ToString("yyyy-MM-dd") }));
            return today;
        }
    }
}
