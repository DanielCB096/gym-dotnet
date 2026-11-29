using System;

namespace GymService.Services
{
    /// <summary>
    /// Permiso necesario para exportar o programar cada tipo de reporte.
    /// </summary>
    public static class ReportPermissions
    {
        public static string ForType(string? reportType)
        {
            return (reportType ?? string.Empty).Trim().ToLowerInvariant() switch
            {
                "cash" => "finance.view",
                "sales" => "sales.view",
                "members" => "members.view",
                "memberships" => "members.view",
                "attendance" => "access.view",
                "inventory" => "inventory.view",
                "kardex" => "inventory.view",
                _ => "reports.view",
            };
        }
    }
}
