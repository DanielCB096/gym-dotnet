using System.Security.Cryptography;
using Xunit;
using Microsoft.Extensions.Configuration;
using SistemaMaestro.Core.Health;
using GymService.Services;

namespace GymService.Tests;

public sealed class HealthReportServiceTests : IDisposable
{
    private readonly string _directory;
    private readonly RSA _rsa;
    private readonly LicenseService _license;

    public HealthReportServiceTests()
    {
        _directory = Path.Combine(Path.GetTempPath(), "gym-health-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_directory);
        _rsa = RSA.Create(3072);
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Licensing:Directory"] = _directory
            })
            .Build();
        _license = new LicenseService(configuration, () => new DateTime(2026, 11, 30, 10, 0, 0),
            _rsa.ExportSubjectPublicKeyInfoPem());
    }

    public void Dispose() => _rsa.Dispose();

    [Fact]
    public void EscribeReporteConLicenciaSinRespaldo()
    {
        var path = Path.Combine(_directory, "health.json");
        var published = Path.Combine(_directory, "publicado");
        var service = new HealthReportService(_license, path, published);

        var report = service.Write();
        var read = HealthCodec.ReadFile(path);

        Assert.True(read.IsValid, read.Error);
        Assert.Equal("centrofit", report.Product);
        Assert.Equal("Trial", report.License!.Level);
        Assert.Null(report.LastBackup);
        Assert.Contains(report.Warnings, w => w.Contains("respaldo", StringComparison.OrdinalIgnoreCase));
        Assert.True(File.Exists(Path.Combine(published, "centrofit.json")));
    }
}
