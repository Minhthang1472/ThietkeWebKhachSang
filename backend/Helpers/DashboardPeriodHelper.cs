using System;

namespace HotelManagementApi.Helpers;

public class DashboardPeriodInfo
{
    public string PeriodType { get; set; } = null!;
    public string PeriodKey { get; set; } = null!;
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
    public DateTime PreviousPeriodStart { get; set; }
    public DateTime PreviousPeriodEnd { get; set; }
    public bool IsCurrent { get; set; }
}

public static class DashboardPeriodHelper
{
    public static readonly string[] DefaultEventPeriods = { "MONTHLY", "WEEKLY", "DAILY" };

    public static string NormalizePeriodType(string periodType)
    {
        return periodType?.Trim().ToUpperInvariant() switch
        {
            "DAILY" => "DAILY",
            "WEEKLY" => "WEEKLY",
            "MONTHLY" => "MONTHLY",
            "QUARTERLY" => "QUARTERLY",
            "YEARLY" => "YEARLY",
            _ => "MONTHLY"
        };
    }

    public static string GetDashboardCode(string roleName)
    {
        if (string.IsNullOrWhiteSpace(roleName)) return "UNKNOWN_DASHBOARD";
        
        return roleName switch
        {
            "Admin" => "ADMIN_DASHBOARD",
            "Manager" => "MANAGER_DASHBOARD",
            "Receptionist" => "RECEPTION_DASHBOARD",
            "Accountant" => "ACCOUNTANT_DASHBOARD",
            "Housekeeping" => "HOUSEKEEPING_DASHBOARD",
            "WarehouseStaff" => "WAREHOUSE_DASHBOARD",
            "Security" => "SECURITY_DASHBOARD",
            "Chef" => "CHEF_DASHBOARD",
            "Waiter" => "WAITER_DASHBOARD",
            "IT Support" => "IT_SUPPORT_DASHBOARD",
            "Guest" => "GUEST_DASHBOARD",
            _ => roleName.Trim().ToUpperInvariant().Replace(" ", "_") + "_DASHBOARD"
        };
    }

    public static DashboardPeriodInfo Resolve(string periodType, DateTime occurredAtUtc)
    {
        var normalizedType = NormalizePeriodType(periodType);
        var date = occurredAtUtc.Date;
        var now = DateTime.UtcNow.Date;

        DateTime start, end, prevStart, prevEnd;
        string key;
        bool isCurrent;

        switch (normalizedType)
        {
            case "DAILY":
                start = date;
                end = start.AddDays(1).AddTicks(-1);
                prevStart = start.AddDays(-1);
                prevEnd = prevStart.AddDays(1).AddTicks(-1);
                key = start.ToString("yyyy-MM-dd");
                isCurrent = start == now;
                break;
            case "WEEKLY":
                int diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
                start = date.AddDays(-1 * diff);
                end = start.AddDays(7).AddTicks(-1);
                prevStart = start.AddDays(-7);
                prevEnd = prevStart.AddDays(7).AddTicks(-1);
                key = $"{start.Year}-W{GetIso8601WeekOfYear(start):D2}";
                isCurrent = start <= now && now <= end;
                break;
            case "MONTHLY":
            default:
                start = new DateTime(date.Year, date.Month, 1);
                end = start.AddMonths(1).AddTicks(-1);
                prevStart = start.AddMonths(-1);
                prevEnd = prevStart.AddMonths(1).AddTicks(-1);
                key = start.ToString("yyyy-MM");
                isCurrent = start.Year == now.Year && start.Month == now.Month;
                break;
        }

        return new DashboardPeriodInfo
        {
            PeriodType = normalizedType,
            PeriodKey = key,
            PeriodStart = start,
            PeriodEnd = end,
            PreviousPeriodStart = prevStart,
            PreviousPeriodEnd = prevEnd,
            IsCurrent = isCurrent
        };
    }

    public static decimal CalculateGrowthRate(decimal current, decimal previous)
    {
        if (previous == 0) return current > 0 ? 100m : 0m;
        return Math.Round((current - previous) / previous * 100m, 2);
    }

    public static string ResolveTrend(decimal current, decimal previous)
    {
        if (current > previous) return "up";
        if (current < previous) return "down";
        return "flat";
    }

    private static int GetIso8601WeekOfYear(DateTime time)
    {
        DayOfWeek day = System.Globalization.CultureInfo.InvariantCulture.Calendar.GetDayOfWeek(time);
        if (day >= DayOfWeek.Monday && day <= DayOfWeek.Wednesday)
        {
            time = time.AddDays(3);
        }
        return System.Globalization.CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(time, System.Globalization.CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
    }
}
