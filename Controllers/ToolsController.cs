using Employee_Management_System.Data;
using Microsoft.EntityFrameworkCore;
using System.Text;
using Employee_Management_System.Models;
using Employee_Management_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Management_System.Controllers;

[Authorize]
public class ToolsController(PeopleStore store, EmsDbContext db, StaffAccess access) : Controller
{
    [Authorize(Roles = "Admin")]
    public IActionResult Departments(string? q)
    {
        ViewBag.Query = q;
        ViewBag.Roles = db.JobRoles.OrderBy(r => r.Name).ToList();
        ViewBag.Positions = db.Positions.OrderBy(p => p.Name).ToList();
        ViewBag.People = db.Employees.Select(e => new Employee
        {
            Id = e.Id,
            Name = e.Name,
            Department = e.Department,
            Position = e.Position,
            DepartmentId = e.DepartmentId,
            JobRoleId = e.JobRoleId
        }).ToList();
        return View(db.Departments.Where(d => q == null || d.Name.Contains(q)).OrderBy(d => d.Name).ToList());
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Department(int? id) =>
        id == null ? View(new Department()) : db.Departments.Find(id) is { } d ? View(d) : NotFound();

    [Authorize(Roles = "Admin"), HttpPost, ValidateAntiForgeryToken]
    public IActionResult SaveDepartment(int id, string? name, string? manager, string? description) =>
        Catalog("Department", name, id, manager: manager ?? "", description: description ?? "");

    [Authorize(Roles = "Admin"), HttpPost, ValidateAntiForgeryToken]
    public IActionResult Catalog(string kind, string? name, int id = 0, int parent = 0, bool archive = false,
        bool quick = false, string? manager = null, string? description = null)
    {
        IActionResult Error(string error)
        {
            if (quick) return BadRequest(new { error });
            TempData["Error"] = error;
            return RedirectToAction(nameof(Departments));
        }
        using var transaction = db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);
        name = name?.Trim() ?? "";
        if (!archive && (name.Length < 1 || name.Length > 80)) return Error("Enter a name of 1 to 80 characters.");
        if (archive && id == 0) return BadRequest();
        var active = db.Employees.Where(e => e.Status != "Inactive");
        const string used = "Reassign active employees before archiving this entry.";
        const string duplicate = "That name is already in use here.";
        object result;
        switch (kind)
        {
            case "Department":
                var d = id == 0 ? new Department() : db.Departments.Find(id);
                if (d == null || d.Archived) return NotFound();
                if (archive)
                {
                    if (active.Any(e => e.DepartmentId == id || (e.DepartmentId == null && e.Department.Trim() == d.Name.Trim())))
                        return Error(used);
                    d.Archived = true;
                }
                else
                {
                    if (db.Departments.Any(x => x.Id != id && x.Name.Trim() == name)) return Error(duplicate);
                    if (id == 0) db.Departments.Add(d);
                    else foreach (var e in db.Employees.Where(e => e.DepartmentId == id)) e.Department = name;
                    d.Name = name;
                    d.Manager = manager ?? d.Manager;
                    d.Description = description ?? d.Description;
                }
                result = d;
                break;
            case "JobRole":
                var r = id == 0 ? new JobRole { DepartmentId = parent } : db.JobRoles.Find(id);
                if (r == null || r.Archived || !db.Departments.Any(x => x.Id == r.DepartmentId && !x.Archived))
                    return Error("Choose an active department.");
                if (archive)
                {
                    if (active.Any(e => e.JobRoleId == id)) return Error(used);
                    r.Archived = true;
                }
                else
                {
                    if (db.JobRoles.Any(x => x.DepartmentId == r.DepartmentId && x.Id != id && x.Name == name)) return Error(duplicate);
                    if (id == 0) db.JobRoles.Add(r);
                    r.Name = name;
                }
                result = r;
                break;
            case "Position":
                var p = id == 0 ? new Position { JobRoleId = parent } : db.Positions.Find(id);
                if (p == null || p.Archived || p.JobRoleId == null ||
                    db.JobRoles.Find(p.JobRoleId) is not { Archived: false } role ||
                    db.Departments.Find(role.DepartmentId) is not { Archived: false })
                    return Error("Choose an active job role.");
                if (archive)
                {
                    if (active.Any(e => e.PositionId == id)) return Error(used);
                    p.Archived = true;
                }
                else
                {
                    if (db.Positions.Any(x => x.JobRoleId == p.JobRoleId && x.Id != id && x.Name == name)) return Error(duplicate);
                    if (id == 0) db.Positions.Add(p);
                    else foreach (var e in db.Employees.Where(e => e.PositionId == id)) e.Position = name;
                    p.Name = name;
                    p.DepartmentId = role.DepartmentId;
                }
                result = p;
                break;
            default: return BadRequest();
        }
        db.SaveChanges();
        transaction.Commit();
        if (quick) return Json(result);
        TempData["Message"] = archive ? "Entry archived." : "Catalog saved.";
        return RedirectToAction(nameof(Departments));
    }

    public IActionResult Performance()
    {
        var id = access.EmployeeId;
        var reviews = db.PerformanceReviews.AsNoTracking().Where(r => access.Admin || r.EmployeeId == id)
            .OrderByDescending(r => r.ReviewDate).ToList();
        return View(reviews);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Review(int? id)
    {
        ViewBag.Employees = store.Employees;
        return View((id.HasValue ? store.Reviews.FirstOrDefault(x => x.Id == id) : null) ?? new PerformanceReview());
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult SaveReview(PerformanceReview r)
    {
        var emp = store.Employees.FirstOrDefault(e => e.Id == r.EmployeeId);
        if (emp == null) ModelState.AddModelError("EmployeeId", "Choose an employee.");
        if (!ModelState.IsValid)
        {
            ViewBag.Employees = store.Employees;
            return View("Review", r);
        }

        r.EmployeeName = emp!.Name;
        r.Reviewer = User.Identity!.Name!;
        store.SaveReview(r, emp.Email);
        return RedirectToAction(nameof(Performance));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult DeleteReview(int id)
    {
        store.DeleteReview(id);
        return RedirectToAction(nameof(Performance));
    }

    [Authorize(Roles = "Admin")]
    public IActionResult StaffAccessSettings(int employee = 0)
    {
        ViewBag.EmployeeId = employee;
        return View(db.Employees.OrderBy(e => e.Name).Select(e => new Employee { Id = e.Id, Name = e.Name, Email = e.Email }).ToList());
    }

    [Authorize(Roles = "Admin"), HttpPost, ValidateAntiForgeryToken]
    public IActionResult SetAccess(int employee, string feature, string value)
    {
        if (!ModelState.IsValid || !StaffAccess.Features.ContainsKey(feature) ||
            (employee != 0 && !db.Employees.Any(e => e.Id == employee)) ||
            (value != "on" && value != "off" && (employee == 0 || value != "inherit"))) return BadRequest();
        db.AccessChanges.Add(new AccessChange
        {
            EmployeeId = employee,
            Feature = feature,
            Enabled = value == "inherit" ? null : value == "on",
            AdminId = access.AccountId
        });
        db.SaveChanges();
        TempData["Message"] = "Staff access updated.";
        return RedirectToAction(nameof(StaffAccessSettings), new { employee });
    }

    private IQueryable<Employee> Audience() => db.Employees.Where(e => e.Status != "Inactive" &&
        db.UserAccounts.Any(a => a.EmployeeId == e.Id && a.Role == "Staff"));

    [HttpGet, Authorize(Roles = "Staff")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult StaffAlerts()
    {
        var unread = access.Inbox().Where(n => !n.IsRead);
        var latest = unread
            .OrderByDescending(n => n.Id)
            .Select(n => new { n.Id, n.Title, n.Message, n.Kind }).FirstOrDefault();
        return Json(new { account = access.AccountId, unread = unread.Count(), latest,
            announcementsEnabled = access.Can("Announcements") });
    }

    [HttpGet, Authorize(Roles = "Staff")]
    public IResult AnnouncementStream([FromServices] AnnouncementFeed feed, CancellationToken cancellationToken)
    {
        if (access.EmployeeId is not int id) return Results.NoContent();
        return Results.ServerSentEvents(feed.Listen(id, cancellationToken));
    }

    [Authorize(Roles = "Staff")]
    public IActionResult Announcements()
    {
        if (!access.Can("Announcements")) return Forbid();
        ViewBag.AnnouncementsOnly = true;
        return View("Notifications", access.Inbox().Where(n => n.Kind == "Announcements")
            .OrderByDescending(n => n.CreatedAt).ToList());
    }

    public IActionResult Notifications()
    {
        if (access.Admin)
        {
            ViewBag.Employees = Audience().OrderBy(e => e.Name).Select(e => new Employee { Id = e.Id, Name = e.Name, Email = e.Email }).ToList();
            ViewBag.Departments = db.Departments.Where(d => !d.Archived).OrderBy(d => d.Name).ToList();
        }
        else ViewBag.AnnouncementsDisabled = !access.Can("Announcements");
        return View(access.Inbox().OrderByDescending(n => n.CreatedAt).ThenByDescending(n => n.Id).ToList());
    }

    [Authorize(Roles = "Admin"), HttpPost, ValidateAntiForgeryToken]
    public IActionResult Announce(string audience, string message, [FromServices] AnnouncementFeed feed)
    {
        if (!ModelState.IsValid || message.Length > 2000) return BadRequest();
        var recipients = Audience();
        var parts = audience.Split('-');
        if (audience != "all")
        {
            if (parts.Length != 2 || !int.TryParse(parts[1], out var target)) return BadRequest();
            if (parts[0] == "employee") recipients = recipients.Where(e => e.Id == target);
            else if (parts[0] == "department" && db.Departments.Any(d => d.Id == target && !d.Archived))
                recipients = recipients.Where(e => e.DepartmentId == target);
            else return BadRequest();
        }
        var audienceIds = recipients.Select(e => e.Id).ToList();
        var ids = audienceIds.Where(i => access.Enabled(i, "Announcements")).ToList();
        foreach (var id in ids) StaffAccess.Notify(db, id, "Announcements", "Announcement", message.Trim());
        db.SaveChanges();
        feed.Publish(ids);
        TempData["Message"] = audienceIds.Count == 0
            ? "No announcement sent. This audience has no active employees with staff accounts."
            : $"Announcement delivered to {ids.Count} of {audienceIds.Count} employees." +
              (ids.Count < audienceIds.Count
                  ? $" {audienceIds.Count - ids.Count} skipped. Check Announcements in Staff Access."
                  : "");
        return RedirectToAction(nameof(Notifications));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult MarkRead(int id) => Read(id);

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult MarkAllRead() => Read(null);

    private IActionResult Read(int? id)
    {
        foreach (var item in access.Inbox().Where(n => !n.IsRead && (id == null || n.Id == id))) item.IsRead = true;
        db.SaveChanges();
        return RedirectToAction(nameof(Notifications));
    }

    private Employee? ProfileEmployee()
    {
        var id = access.EmployeeId;
        ViewBag.HasProfilePhoto = db.EmployeeProfiles.AsNoTracking().Any(p => p.EmployeeId == id && p.Photo != null);
        return db.Employees.Where(e => e.Id == id).Select(e => new Employee { Department = e.Department, Position = e.Position }).SingleOrDefault();
    }

    [HttpGet]
    public IActionResult MyProfileImage()
    {
        if (!access.Can("Profile")) return Forbid();
        var id = access.EmployeeId;
        if (id is null or <= 0) return NotFound();
        var photo = db.EmployeeProfiles.AsNoTracking()
            .Where(p => p.EmployeeId == id && p.Photo != null)
            .Select(p => new { p.Photo, p.PhotoType }).SingleOrDefault();
        if (photo?.Photo is not { } bytes || photo.PhotoType is not ("image/jpeg" or "image/png")) return NotFound();
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        Response.Headers.CacheControl = "private, no-store";
        return File(bytes, photo.PhotoType);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Staff")]
    [RequestSizeLimit(5 * 1024 * 1024), RequestFormLimits(MultipartBodyLengthLimit = 4 * 1024 * 1024)]
    public async Task<IActionResult> UpdateProfilePhoto(IFormFile? photo, CancellationToken cancellationToken)
    {
        if (!access.Can("Profile") || access.EmployeeId is not int id) return Forbid();
        if (photo is null || photo.Length is <= 0 or > 4 * 1024 * 1024)
            return PhotoError("Choose a PNG or JPEG photo up to 4 MB.");

        using var buffer = new MemoryStream((int)photo.Length);
        await photo.CopyToAsync(buffer, cancellationToken);
        var bytes = buffer.ToArray();
        var type = PhotoType(bytes);
        if (type is null) return PhotoError("Choose a valid PNG or JPEG photo.");

        var row = await db.EmployeeProfiles.FindAsync([id], cancellationToken);
        if (row is null)
        {
            var employee = await db.Employees.AsNoTracking()
                .SingleOrDefaultAsync(e => e.Id == id && e.Status != "Inactive", cancellationToken);
            if (employee is null) return Forbid();
            row = new EmployeeProfile
            {
                EmployeeId = id, EmployeeCode = $"EMP-{id:D4}",
                Username = $"profile+{id}", FirstName = employee.Name
            };
            db.EmployeeProfiles.Add(row);
        }
        row.Photo = bytes;
        row.PhotoType = type;
        await db.SaveChangesAsync(cancellationToken);
        TempData["Message"] = "Profile photo updated.";
        return RedirectToAction(nameof(Profile));
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Staff")]
    public async Task<IActionResult> RemoveProfilePhoto(CancellationToken cancellationToken)
    {
        if (!access.Can("Profile") || access.EmployeeId is not int id) return Forbid();
        var row = await db.EmployeeProfiles.FindAsync([id], cancellationToken);
        if (row is not null && row.Photo is not null)
        {
            row.Photo = null;
            row.PhotoType = null;
            await db.SaveChangesAsync(cancellationToken);
        }
        TempData["Message"] = "Profile photo removed.";
        return RedirectToAction(nameof(Profile));
    }

    private IActionResult PhotoError(string message)
    {
        TempData["Error"] = message;
        return RedirectToAction(nameof(Profile));
    }

    private static string? PhotoType(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length >= 33 && bytes.StartsWith(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 })
            && bytes.Slice(12, 4).SequenceEqual("IHDR"u8)
            && bytes.Slice(bytes.Length - 8, 4).SequenceEqual("IEND"u8))
            return "image/png";
        if (bytes.Length >= 32 && bytes[0] == 255 && bytes[1] == 216 && bytes[2] == 255
            && bytes[^2] == 255 && bytes[^1] == 217)
            return "image/jpeg";
        return null;
    }

    private IQueryable<AdminProfile> AdminProfiles() => db.UserAccounts
        .Where(a => a.Role == "Admin")
        .Select(a => new AdminProfile { Id = a.Id, Name = a.DisplayName, Email = a.Email });

    [Authorize(Roles = "Admin")]
    public IActionResult Administrator(int id, bool edit = false)
    {
        var profile = AdminProfiles().SingleOrDefault(a => a.Id == id);
        if (profile == null) return NotFound();
        ViewBag.Edit = edit;
        return View(profile);
    }

    [Authorize(Roles = "Admin"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveAdministrator(AdminProfile input)
    {
        var account = db.UserAccounts.SingleOrDefault(a => a.Id == input.Id && a.Role == "Admin");
        if (account == null) return NotFound();
        ViewBag.Edit = true;
        if (!ModelState.IsValid) return View("Administrator", input);
        var email = input.Email.Trim().ToLowerInvariant();
        if (db.UserAccounts.Any(a => a.Id != input.Id && a.Email == email) ||
            db.Employees.Any(e => e.Email == email))
        {
            ModelState.AddModelError(nameof(input.Email), "That email is already in use.");
            return View("Administrator", input);
        }

        account.DisplayName = input.Name.Trim();
        account.Email = email;
        try { db.SaveChanges(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Unable to save the profile. Check the email and try again.");
            return View("Administrator", input);
        }
        if (User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value == input.Id.ToString())
        {
            await HttpContext.SignOutAsync();
            TempData["PasswordResetComplete"] = "Profile saved. Sign in again with your updated details.";
            return RedirectToAction("Login", "Account");
        }
        TempData["Message"] = "Administrator profile updated.";
        return RedirectToAction(nameof(Profile));
    }

    [Authorize(Roles = "Admin"), HttpPost, ValidateAntiForgeryToken]
    public IActionResult DeleteAdministrator(int id)
    {
        if (!int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var current)
            || current == id) return Forbid();

        using var transaction = db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);
        var admins = db.UserAccounts.Where(a => a.Role == "Admin").OrderBy(a => a.Id).ToList();
        if (!admins.Any(a => a.Id == current)) return Forbid();
        var account = admins.SingleOrDefault(a => a.Id == id);
        if (account == null) return NotFound();
        db.UserAccounts.Remove(account);
        try
        {
            db.SaveChanges();
            transaction.Commit();
            TempData["Message"] = "Administrator account deleted.";
        }
        catch (DbUpdateException)
        {
            transaction.Rollback();
            TempData["Message"] = "Unable to delete this administrator. Linked records may require the account.";
        }
        return RedirectToAction(nameof(Profile));
    }

    [Authorize(Roles = "Admin"), HttpPost, ValidateAntiForgeryToken]
    public IActionResult DeleteStaffProfile(int id)
    {
        var employee = db.Employees.Find(id);
        if (employee == null) return NotFound();
        var profile = db.EmployeeProfiles.Find(id);
        if (profile != null) db.EmployeeProfiles.Remove(profile);
        db.UserAccounts.RemoveRange(db.UserAccounts.Where(a => a.EmployeeId == id && a.Role == "Staff"));
        employee.Status = "Inactive";
        try
        {
            db.SaveChanges();
            TempData["Message"] = "Staff profile and login removed. Employment history retained.";
        }
        catch (DbUpdateException)
        {
            TempData["Message"] = "Unable to delete this profile. Linked records may require the account.";
        }
        return RedirectToAction(nameof(Profile));
    }

    public IActionResult Profile()
    {
        if (!access.Can("Profile")) return Forbid();
        if (User.IsInRole("Admin"))
        {
            ViewBag.Admins = AdminProfiles().OrderBy(a => a.Name).ToList();
            ViewBag.StaffLoginIds = db.UserAccounts
                .Where(a => a.Role == "Staff" && a.EmployeeId.HasValue)
                .Select(a => a.EmployeeId!.Value).ToHashSet();
            ViewBag.Directory = db.Employees.AsNoTracking()
                .Where(e => e.Status != "Inactive" || db.EmployeeProfiles.Any(p => p.EmployeeId == e.Id)
                    || db.UserAccounts.Any(a => a.EmployeeId == e.Id && a.Role == "Staff"))
                .OrderBy(e => e.Name).ThenBy(e => e.Id)
                .Select(e => new Employee
                {
                    Id = e.Id, Name = e.Name, Email = e.Email, Phone = e.Phone,
                    Department = e.Department, Position = e.Position,
                    HireDate = e.HireDate, Status = e.Status
                }).ToList();
        }
        ViewBag.Employee = ProfileEmployee();
        return View(new ChangePasswordInput());
    }

    [Authorize(Roles = "Staff")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordInput input)
    {
        if (!access.Can("Profile")) return Forbid();
        if (!ModelState.IsValid)
        {
            ViewBag.Employee = ProfileEmployee();
            return View("Profile", input);
        }

        if (!store.ChangePassword(User.FindFirst(System.Security.Claims.ClaimTypes.Email)!.Value, input.CurrentPassword,
                input.NewPassword))
        {
            ModelState.AddModelError("CurrentPassword", "Current password is incorrect.");
            ViewBag.Employee = ProfileEmployee();
            return View("Profile", input);
        }

        await HttpContext.SignOutAsync();
        TempData["PasswordResetComplete"] = "Password updated. Select Staff and sign in with your new password.";
        return RedirectToAction("Login", "Account");
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Export(string kind)
    {
        var rows = kind switch
        {
            "employees" => new[] { "id,name,email,department,position,status" }.Concat(
                store.Employees.Select(e =>
                    $"{e.Id},{Q(e.Name)},{Q(e.Email)},{Q(e.Department)},{Q(e.Position)},{e.Status}")),
            "attendance" => new[] { "employee,date,check_in,check_out" }.Concat(
                store.Attendance.Select(a => $"{Q(a.EmployeeName)},{a.Date},{a.CheckIn},{a.CheckOut}")),
            "leaves" => new[] { "employee,type,from,to,reason,status" }.Concat(store.Leaves.Select(l =>
                $"{Q(l.EmployeeName)},{Q(l.Type)},{l.From},{l.To},{Q(l.Reason)},{Q(l.Status)}")),
            "reviews" => new[] { "employee,reviewer,date,score,goals,feedback" }.Concat(store.Reviews.Select(r =>
                $"{Q(r.EmployeeName)},{Q(r.Reviewer)},{r.ReviewDate},{r.Score},{Q(r.Goals)},{Q(r.Feedback)}")),
            _ => Array.Empty<string>()
        };
        if (!rows.Any()) return BadRequest("Unknown export type");
        return File(Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(string.Join("\r\n", rows))).ToArray(),
            "text/csv", $"ems-{kind}-{DateTime.Today:yyyyMMdd}.csv");
    }

    static string Q(string s)
    {
        // Spreadsheet programs may ignore leading whitespace before formula markers.
        var firstMeaningfulCharacter = s.AsSpan().TrimStart();
        if (firstMeaningfulCharacter.Length > 0 && "=+-@".Contains(firstMeaningfulCharacter[0]))
            s = "'" + s;

        return "\"" + s.Replace("\"", "\"\"") + "\"";
    }
}
