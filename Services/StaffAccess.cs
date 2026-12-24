using Employee_Management_System.Data;
using Employee_Management_System.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Employee_Management_System.Services;

public class StaffAccess(EmsDbContext db, IHttpContextAccessor http, IWebHostEnvironment environment)
{
    public static readonly Dictionary<string, string> Features = new()
    {
        ["Profile"] = "My Profile",
        ["Attendance"] = "My Attendance",
        ["Leave"] = "My Leave",
        ["Payslips"] = "My Payslips",
        ["Announcements"] = "Announcements"
    };

    public int AccountId => int.Parse(http.HttpContext!.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    public bool Admin => http.HttpContext!.User.IsInRole("Admin");
    public int? EmployeeId => db.UserAccounts.Find(AccountId)?.EmployeeId;
    private HashSet<int>? photoIds;
    public bool HasPhoto(int employeeId)
    {
        if (employeeId <= 0 || !Admin && (employeeId != EmployeeId || !Can("Profile"))) return false;
        photoIds ??= db.EmployeeProfiles
            .Where(p => (Admin || p.EmployeeId == employeeId) && p.Photo != null &&
                (p.PhotoType == "image/jpeg" || p.PhotoType == "image/png"))
            .Select(p => p.EmployeeId).ToHashSet();
        return photoIds.Contains(employeeId);
    }
    private Dictionary<(int, string), bool?>? rules;
    public bool? Rule(int employee, string feature)
    {
        if (rules == null)
        {
            var own = EmployeeId;
            rules = db.AccessChanges.AsNoTracking().Where(x => Admin || x.EmployeeId == 0 || x.EmployeeId == own)
            .Where(x => !db.AccessChanges.Any(next => next.EmployeeId == x.EmployeeId && next.Feature == x.Feature && next.Id > x.Id))
            .Select(x => new { x.EmployeeId, x.Feature, x.Enabled }).AsEnumerable()
            .ToDictionary(x => (x.EmployeeId, x.Feature), x => x.Enabled);
        }
        return rules.GetValueOrDefault((employee, feature));
    }

    public bool Enabled(int id, string feature) =>
        Rule(id, feature) ?? Rule(0, feature) ??
        (feature == "Announcements" && environment.IsEnvironment("Presentation"));
    public bool Can(string feature) => Admin || EmployeeId is int id && Enabled(id, feature);
    public string VisibleFeatures() => string.Join(",", Features.Keys.Where(Can));

    public IQueryable<NotificationItem> Inbox()
    {
        var query = db.Notifications.Where(n => n.AccountId == AccountId);
        if (!Can("Announcements")) query = query.Where(n => n.Kind != "Announcements");
        if (!Can("Payslips")) query = query.Where(n => n.Kind != "Payslips");
        if (!Can("Leave")) query = query.Where(n => n.Kind != "Leave");
        return query;
    }

    public static void Notify(EmsDbContext db, int? employee, string kind, string title, string message)
    {
        var accounts = employee == null ? db.UserAccounts.Where(a => a.Role == "Admin")
            : db.UserAccounts.Where(a => a.EmployeeId == employee && a.Role == "Staff");
        foreach (var account in accounts)
            db.Notifications.Add(new NotificationItem
            {
                AccountId = account.Id,
                UserEmail = account.Email,
                Kind = kind,
                Title = title,
                Message = message
            });
    }
}
