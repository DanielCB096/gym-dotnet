using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using GymService.Tools;

namespace GymService.Controllers
{
    [ApiController]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        [Route("api/health/report")]
        public ActionResult<Dictionary<string, object>> GetHealthReport()
        {
            if (!SecurityValidation.ValidateAuthentication(Request, Response, out var userData, out var errorMessage))
                return Unauthorized(new { success = false, message = errorMessage });

            if (DataCenter.HealthReportService == null)
                return BadRequest(new { success = false, message = "Servicio no disponible" });

            var report = DataCenter.HealthReportService.Write();
            return Ok(new
            {
                success = true,
                report,
                path = DataCenter.HealthReportService.Path
            });
        }
    }
}
