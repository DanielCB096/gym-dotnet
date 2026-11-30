using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using GymService.Tools;

namespace GymService.Controllers
{
    [ApiController]
    public class LicenseController : ControllerBase
    {
        [HttpGet]
        [Route("api/license")]
        public ActionResult<Dictionary<string, object>> GetLicense()
        {
            if (!SecurityValidation.ValidateAuthentication(Request, Response, out var userData, out var errorMessage))
                return Unauthorized(new { success = false, message = errorMessage });

            if (DataCenter.LicenseService == null)
                return BadRequest(new { success = false, message = "Servicio no disponible" });

            var info = DataCenter.LicenseService.GetInfo();
            return Ok(new
            {
                success = true,
                status = info.Status,
                licenseFileExists = info.LicenseFileExists,
                licensePath = info.LicensePath,
                publicKeyConfigured = info.PublicKeyConfigured
            });
        }

        [HttpPost]
        [Route("api/license")]
        public ActionResult<Dictionary<string, object>> ImportLicense([FromBody] Dictionary<string, object> data)
        {
            if (!SecurityValidation.ValidateAuthentication(Request, Response, out var userData, out var errorMessage))
                return Unauthorized(new { success = false, message = errorMessage });

            if (!SecurityValidation.HasPermission(userData!, "admin.settings"))
                return StatusCode(403, new { success = false, message = "No tienes permiso para importar licencias." });

            if (DataCenter.LicenseService == null)
                return BadRequest(new { success = false, message = "Servicio no disponible" });

            var content = data != null && data.TryGetValue("content", out var value)
                ? Convert.ToString(value)
                : null;
            if (string.IsNullOrWhiteSpace(content))
                return BadRequest(new { success = false, message = "Pega el contenido de la licencia." });

            try
            {
                var info = DataCenter.LicenseService.Import(content!);
                return Ok(new
                {
                    success = true,
                    message = $"Licencia importada para {info.Status.Customer}",
                    status = info.Status,
                    licenseFileExists = info.LicenseFileExists,
                    licensePath = info.LicensePath,
                    publicKeyConfigured = info.PublicKeyConfigured
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = $"No se pudo importar la licencia: {ex.Message}" });
            }
        }
    }
}
