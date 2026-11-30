using System.Security.Cryptography;
using Xunit;
using Microsoft.Extensions.Configuration;
using SistemaMaestro.Core.Licensing;
using GymService.Services;

namespace GymService.Tests;

public sealed class LicenseServiceTests : IDisposable
{
    private readonly string _directory;
    private readonly RSA _rsa;
    private readonly string _publicKey;
    private static readonly DateOnly Hoy = new(2026, 11, 30);

    public LicenseServiceTests()
    {
        _directory = Path.Combine(Path.GetTempPath(), "gym-license-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_directory);
        _rsa = RSA.Create(3072);
        _publicKey = _rsa.ExportSubjectPublicKeyInfoPem();
    }

    public void Dispose() => _rsa.Dispose();

    private LicenseService Servicio(DateOnly? hoy = null, string? publicKey = null)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Licensing:Directory"] = _directory
            })
            .Build();
        return new LicenseService(configuration,
            () => (hoy ?? Hoy).ToDateTime(TimeOnly.MinValue),
            publicKey ?? _publicKey);
    }

    private string Licencia(string product = "centrofit", DateOnly? supportUntil = null)
    {
        var payload = new LicensePayload
        {
            Product = product,
            Customer = "Centro Fit",
            LicenseId = "CF-001",
            Issued = new DateOnly(2026, 11, 30),
            Seats = 2,
            SupportUntil = supportUntil ?? new DateOnly(2027, 11, 30),
            Features = ["centrofit"],
        };
        return LicenseCodec.Create(payload, _rsa.ExportRSAPrivateKeyPem());
    }

    [Fact]
    public void SinLicencia_IniciaPrueba()
    {
        var info = Servicio().GetInfo();

        Assert.Equal(LicenseLevel.Trial, info.Status.Level);
        Assert.Equal(30, info.Status.TrialDaysRemaining);
        Assert.True(File.Exists(Path.Combine(_directory, "licencia-estado.json")));
    }

    [Fact]
    public void ImportarLicenciaValida_LaActiva()
    {
        var info = Servicio().Import(Licencia());

        Assert.Equal(LicenseLevel.Licensed, info.Status.Level);
        Assert.Equal("Centro Fit", info.Status.Customer);
        Assert.False(info.Status.ShowWarning);
        Assert.True(File.Exists(Path.Combine(_directory, "licencia.sml")));
    }

    [Fact]
    public void ImportarOtroProducto_Falla()
    {
        Assert.Throws<InvalidOperationException>(() => Servicio().Import(Licencia("taller")));
    }

    [Fact]
    public void SoporteVencido_AvisaSinBloquear()
    {
        var info = Servicio().Import(Licencia(supportUntil: Hoy.AddDays(-1)));

        Assert.Equal(LicenseLevel.SupportExpired, info.Status.Level);
        Assert.True(info.Status.ShowWarning);
        Assert.True(info.Status.HasLicense);
    }

    [Fact]
    public void SinLlavePublica_NoActiva()
    {
        File.WriteAllText(Path.Combine(_directory, "licencia.sml"), Licencia());

        var info = Servicio(publicKey: string.Empty).GetInfo();

        Assert.False(info.PublicKeyConfigured);
        Assert.Equal(LicenseLevel.Invalid, info.Status.Level);
    }

    [Fact]
    public void PruebaPersisteEntreDias()
    {
        Servicio(Hoy).GetInfo();
        var info = Servicio(Hoy.AddDays(10)).GetInfo();

        Assert.Equal(20, info.Status.TrialDaysRemaining);
    }
}
