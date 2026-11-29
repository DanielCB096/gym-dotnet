using System;

namespace GymService.Modules.Members
{
    /// <summary>
    /// Reglas del congelamiento de membresía: duración permitida y extensión del
    /// vencimiento. El cálculo se hace sobre fechas, sin prorratear dinero.
    /// </summary>
    internal static class MembershipFreezePolicy
    {
        public const int MinDays = 7;
        public const int MaxDays = 30;

        public static bool TryGetDays(DateTime start, DateTime end, out int days, out string error)
        {
            days = 0;
            error = string.Empty;

            if (end.Date < start.Date)
            {
                error = "La fecha de fin no puede ser anterior a la fecha de inicio.";
                return false;
            }

            days = (end.Date - start.Date).Days;

            if (days < MinDays)
            {
                error = $"El congelamiento debe durar al menos {MinDays} días.";
                return false;
            }

            if (days > MaxDays)
            {
                error = $"El congelamiento no puede exceder {MaxDays} días.";
                return false;
            }

            return true;
        }

        public static DateTime Extend(DateTime endDate, int days)
        {
            return endDate.AddDays(days);
        }

        /// <summary>
        /// Días realmente congelados: desde el inicio hasta la reanudación, sin
        /// pasarse del fin planeado. Si se reanuda antes, se abonan solo los días
        /// que estuvo pausada.
        /// </summary>
        public static int GetActualDays(DateTime start, DateTime plannedEnd, DateTime resumedAt)
        {
            var effectiveEnd = resumedAt.Date < plannedEnd.Date ? resumedAt.Date : plannedEnd.Date;
            var days = (effectiveEnd - start.Date).Days;
            return days < 0 ? 0 : days;
        }
    }
}
