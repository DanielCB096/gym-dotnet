using System;

namespace GymService.Modules.Access
{
    /// <summary>
    /// Reglas para el acceso manual: solo una membresía activa y vigente permite
    /// la entrada normal. Cualquier otro caso requiere una confirmación explícita
    /// de excepción (override) por parte de un usuario autorizado.
    /// </summary>
    internal static class ManualAccessPolicy
    {
        public static bool AllowsEntry(string memberStatus, string membershipStatus, DateTime? membershipEnd, DateTime today)
        {
            if (!string.Equals(memberStatus, "active", StringComparison.OrdinalIgnoreCase))
                return false;

            if (!string.Equals(membershipStatus, "active", StringComparison.OrdinalIgnoreCase))
                return false;

            if (!membershipEnd.HasValue)
                return false;

            return membershipEnd.Value.Date >= today.Date;
        }
    }
}
