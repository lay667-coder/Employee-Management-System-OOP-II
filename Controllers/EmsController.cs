using Employee_Management_System.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Employee_Management_System.Models;
using Employee_Management_System.Services;

namespace Employee_Management_System.Controllers;

public class AccountController(PeopleStore store, PasswordRecovery recovery, StaffRegistration registration) : Controller
{
    [HttpGet]
    public IActionResult Login() => User.Identity?.IsAuthenticated == true
        ? RedirectToAction("Index", "Home")
        : View(new LoginInput());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginInput input, [FromQuery] string? returnUrl)
    {
        if (!ModelState.IsValid) return View(input);
        var account = store.Authenticate(input.AccountType, input.Username, input.Password);
        if (account is null || (account.Role == "Staff" && !PeopleStore.IsTestStaff(account) && !store.HasActiveEmployee(account.EmployeeId)))
        {
            ModelState.AddModelError("", "Check your account type, sign-in details and password.");
            return View(input);
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, account.Id.ToString()),
            new Claim(ClaimTypes.Name, account.DisplayName), new Claim(ClaimTypes.Email, account.Email),
            new Claim(ClaimTypes.Role, account.Role),
            new Claim(PeopleStore.PasswordVersionClaim, PeopleStore.PasswordVersion(account))
        };
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)),
            new AuthenticationProperties { IsPersistent = input.RememberMe });
        if (Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet, ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult ForgotStaffPassword() => View(new StaffPasswordHelpInput());

    [HttpPost, ValidateAntiForgeryToken, EnableRateLimiting("password-recovery")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult ForgotStaffPassword(StaffPasswordHelpInput input)
    {
        if (!ModelState.IsValid) return View(input);
        store.RequestStaffPasswordHelp(input.Username);
        TempData["StaffRecoveryRequested"] = true;
        return RedirectToAction(nameof(ForgotStaffPassword));
    }

    [HttpGet, ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult ForgotPassword()
    {
        ViewData["RecoveryAvailable"] = recovery.IsConfigured;
        return View(new ForgotPasswordInput());
    }

    [HttpPost, ValidateAntiForgeryToken, EnableRateLimiting("password-recovery")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordInput input, CancellationToken cancellationToken)
    {
        var available = recovery.IsConfigured;
        ViewData["RecoveryAvailable"] = available;
        if (!available || !ModelState.IsValid) return View(input);

        await recovery.SendLinkAsync(input.Email, Url.Action(nameof(RecoverPassword))!, cancellationToken);
        TempData["RecoveryRequested"] = true;
        return RedirectToAction(nameof(ForgotPassword));
    }

    [HttpGet, ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult RecoverPassword() => View(new RecoveryPasswordInput());

    [HttpPost, ValidateAntiForgeryToken, EnableRateLimiting("password-recovery")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> RecoverPassword(RecoveryPasswordInput input)
    {
        if (!ModelState.IsValid) return View(input);
        if (!recovery.TryReset(input.Token, input.NewPassword))
        {
            ModelState.AddModelError("", "This link is invalid, expired, or already used. Request a new link.");
            return View(input);
        }

        await HttpContext.SignOutAsync();
        TempData["PasswordResetComplete"] = "Password updated. Sign in with your new password.";
        return RedirectToAction(nameof(Login));
    }

    [HttpGet, ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult RegisterStaff() => View(new RecoveryPasswordInput());

    [HttpPost, ValidateAntiForgeryToken, EnableRateLimiting("password-recovery")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult RegisterStaff(RecoveryPasswordInput input)
    {
        if (!ModelState.IsValid) return View(input);
        if (!registration.Complete(input.Token, input.NewPassword))
        {
            ModelState.AddModelError("", "This invitation is invalid, expired, or already used. Ask your administrator for a new one.");
            return View(new RecoveryPasswordInput());
        }
        TempData["PasswordResetComplete"] = "Staff password set. Sign in as Staff with your work email or username.";
        return RedirectToAction(nameof(Login));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction("Login");
    }

    public IActionResult Denied() => Content("Access denied.");
}

[Microsoft.AspNetCore.Authorization.Authorize]
public class HomeController(PeopleStore store, EmsDbContext db, StaffAccess access) : Controller
{
    [HttpGet, Microsoft.AspNetCore.Authorization.Authorize(Roles = "Staff")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult MyFeatures() => Json(access.VisibleFeatures());

    public IActionResult Index()
    {
        if (!access.Admin)
        {
            var updates = access.Inbox().OrderByDescending(n => n.CreatedAt).Take(4).ToList();
            return View("Staff", updates);
        }
        ViewBag.ReviewCount = db.Employees.Count(e => e.Status != "Inactive" && e.JobRoleId == null);
        var employees = store.Employees;
        var team = employees.OrderBy(e => e.Name).ThenBy(e => e.Id).Take(5).ToList();
        var teamIds = team.Select(e => e.Id).ToArray();
        ViewBag.Employees = employees;
        ViewBag.Team = team;
        ViewBag.TeamPhotoIds = db.EmployeeProfiles.AsNoTracking()
            .Where(p => teamIds.Contains(p.EmployeeId) && p.Photo != null &&
                (p.PhotoType == "image/png" || p.PhotoType == "image/jpeg"))
            .Select(p => p.EmployeeId).ToHashSet();
        ViewBag.Leaves = store.Leaves;
        ViewBag.Attendance = store.Attendance;
        var month = DateTime.Today.ToString("MMMM yyyy");
        ViewBag.Payroll = db.PayrollRecords.AsNoTracking().Where(p => p.Month == month).ToList();
        return View();
    }

    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public IActionResult Departments() => RedirectToAction("Departments", "Tools");

    public IActionResult Attendance()
    {
        if (!access.Can("Attendance")) return Forbid();
        ViewBag.Today = DateOnly.FromDateTime(DateTime.Today);
        var id = access.EmployeeId;
        return View(access.Admin ? store.Attendance : db.AttendanceRecords.Where(a => a.EmployeeId == id).ToList());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult CheckIn(DateOnly day) => RecordAttendance(day, false);

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult CheckOut(DateOnly day) => RecordAttendance(day, true);

    private IActionResult RecordAttendance(DateOnly day, bool checkOut)
    {
        if (!User.IsInRole("Staff") || !access.Can("Attendance")) return Forbid();
        var emp = CurrentEmployee();
        if (emp is null) return Forbid();
        var now = DateTime.Now;
        if (day != DateOnly.FromDateTime(now))
            TempData["Message"] = "The attendance date changed. Please check today's record and try again.";
        else
        {
            var time = new TimeOnly(now.Hour, now.Minute, now.Second);
            var saved = store.RecordAttendance(emp.Id, emp.Name, day, time, checkOut);
            TempData["Message"] = saved
                ? $"{(checkOut ? "Checked out" : "Checked in")} at {time:h:mm:ss tt}."
                : "No changes made. Only one check-in followed by one check-out is allowed each day.";
        }
        return RedirectToAction("Attendance");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult RequestLeave([Bind("From,To,Type,Reason")] LeaveRequest item)
    {
        if (!access.Can("Leave")) return Forbid();
        item.Reason ??= "";
        var emp = CurrentEmployee();
        if (emp is null || item.To < item.From || item.From == default || item.To == default || string.IsNullOrWhiteSpace(item.Type) || item.Type.Length > 60 || item.Reason.Length > 500)
        {
            TempData["Message"] = "Select valid leave dates.";
            return RedirectToAction("Leaves");
        }

        item.EmployeeId = emp.Id;
        item.EmployeeName = emp.Name;
        item.Status = "Pending";
        store.AddLeave(item);
        TempData["Message"] = "Leave request submitted.";
        return RedirectToAction("Leaves");
    }

    private Employee? CurrentEmployee()
    {
        var id = access.EmployeeId;
        return db.Employees.Where(e => e.Id == id).Select(e => new Employee { Id = e.Id, Name = e.Name }).SingleOrDefault();
    }

    public IActionResult Leaves()
    {
        if (!access.Can("Leave")) return Forbid();
        var id = access.EmployeeId;
        return View(access.Admin ? store.Leaves : db.LeaveRequests.Where(l => l.EmployeeId == id).ToList());
    }

    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult DecideLeave(int id, string decision)
    {
        store.DecideLeave(id, decision);
        return RedirectToAction("Leaves");
    }

    public IActionResult Payroll()
    {
        if (!access.Can("Payslips")) return Forbid();
        var id = access.EmployeeId;
        return View(access.Admin ? store.Payroll : db.PayrollRecords.Where(p => p.EmployeeId == id).ToList());
    }

    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public IActionResult Reports()
    {
        ViewBag.Employees = store.Employees;
        ViewBag.Payroll = store.Payroll;
        ViewBag.Leaves = store.Leaves;
        return View();
    }

    [Microsoft.AspNetCore.Authorization.AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View("Error",
        new Employee_Management_System.Models.ErrorViewModel
        { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });

    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ProcessPayroll()
    {
        var month = DateTime.Today.ToString("MMMM yyyy");
        var before = store.Payroll.Count(p => p.Month == month);
        store.ProcessPayroll(month, access);
        var added = store.Payroll.Count(p => p.Month == month) - before;
        TempData["Message"] = $"Processed payroll for {added} employees.";
        return RedirectToAction("Payroll");
    }
}

[Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
public class EmployeesController(PeopleStore store, EmsDbContext db, StaffAccess access, StaffRegistration registration) : Controller
{
    public IActionResult Index(string? q, string? department, string? status, string? sort, int page = 1, string? view = null)
    {
        ViewBag.DirectoryView = view is "grid" or "details" ? view : "list";
        const int pageSize = 12;
        var query = db.Employees.AsNoTracking();
        ViewBag.Departments = query.Select(e => e.Department).Distinct().OrderBy(name => name).ToList();
        if (!string.IsNullOrWhiteSpace(department)) query = query.Where(e => e.Department == department);
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(e => e.Status == status);
        q = q?.Trim();
        if (!string.IsNullOrEmpty(q))
            query = query.Where(e => e.Name.Contains(q) || e.Email.Contains(q) ||
                e.Department.Contains(q) || e.Position.Contains(q) ||
                db.JobRoles.Any(r => r.Id == e.JobRoleId && r.Name.Contains(q)));

        var count = query.Count();
        var pages = Math.Max(1, (int)Math.Ceiling(count / (double)pageSize));
        page = Math.Clamp(page, 1, pages);
        ViewBag.Total = count;
        ViewBag.PageNumber = page;
        ViewBag.Pages = pages;
        ViewBag.Query = q;
        ViewBag.Department = department;
        ViewBag.Status = status;
        ViewBag.Sort = sort;
        ViewBag.Roles = db.JobRoles.ToDictionary(r => r.Id, r => r.Name);
        var ordered = sort switch
        {
            "new" => query.OrderByDescending(e => e.HireDate),
            "department" => query.OrderBy(e => e.Department).ThenBy(e => e.Name),
            _ => query.OrderBy(e => e.Name)
        };
        var employees = ordered.ThenBy(e => e.Id).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(e => new Employee
            {
                Id = e.Id, Name = e.Name, Email = e.Email, Department = e.Department,
                JobRoleId = e.JobRoleId, Position = e.Position, HireDate = e.HireDate, Status = e.Status
            }).ToList();
        var employeeIds = employees.Select(e => e.Id).ToArray();
        ViewBag.PhotoIds = db.EmployeeProfiles.AsNoTracking()
            .Where(x => employeeIds.Contains(x.EmployeeId) && x.Photo != null)
            .Select(x => x.EmployeeId).ToHashSet();
        return View(employees);
    }

    public IActionResult Create() => Form(new Employee(), null);

    public IActionResult Designations()
    {
        ViewBag.PositionDepartments = db.Departments.ToDictionary(x => x.Id, x => x.Name);
        ViewBag.PositionRoles = db.JobRoles.ToDictionary(x => x.Id, x => x.Name);
        return View(db.Positions.AsNoTracking().OrderBy(p => p.Archived).ThenBy(p => p.Name).ToList());
    }

    public IActionResult Policies() => View();

    public IActionResult ProfileImage(int id)
    {
        var image = db.EmployeeProfiles.AsNoTracking().Where(x => x.EmployeeId == id && x.Photo != null)
            .Select(x => new { x.Photo, x.PhotoType }).SingleOrDefault();
        if (image?.Photo is not { } bytes || image.PhotoType is not ("image/jpeg" or "image/png")) return NotFound();
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        Response.Headers.CacheControl = "private, no-store";
        return File(bytes, image.PhotoType);
    }

    public IActionResult Edit(int id) => db.Employees.AsNoTracking().SingleOrDefault(e => e.Id == id) is { } e
        ? Form(e, e) : NotFound();

    private IActionResult Form(Employee input, Employee? original)
    {
        var departments = db.Departments.Where(d => !d.Archived).OrderBy(d => d.Name).ToList();
        var roles = db.JobRoles.Where(r => !r.Archived).OrderBy(r => r.Name).ToList()
            .Where(r => departments.Any(d => d.Id == r.DepartmentId)).ToList();
        var positions = db.Positions.Where(p => !p.Archived && p.JobRoleId != null).OrderBy(p => p.Name).ToList()
            .Where(p => roles.Any(r => r.Id == p.JobRoleId && r.DepartmentId == p.DepartmentId)).ToList();
        if (original != null && !positions.Any(p => p.Id == original.PositionId && p.JobRoleId == original.JobRoleId
            && p.DepartmentId == original.DepartmentId))
        {
            var role = original.JobRoleId is int id ? db.JobRoles.Find(id)?.Name : "No role assigned";
            ViewBag.Legacy = $"{original.Department} / {role} / {original.Position}";
        }
        ViewBag.Catalog = new { departments, roles, positions, input.DepartmentId, input.JobRoleId, input.PositionId };
        return View(input.Id == 0 ? "Create" : "Edit", input);
    }

    public IActionResult Details(int id)
    {
        var e = db.Employees.Find(id);
        if (e is null) return NotFound();
        ViewBag.Profile = db.EmployeeProfiles.AsNoTracking().Where(x => x.EmployeeId == id)
            .Select(x => new { x.EmployeeCode, x.Username, x.Company, x.About, HasPhoto = x.Photo != null }).SingleOrDefault();
        ViewBag.History = db.SalaryHistory.Where(h => h.EmployeeId == id).OrderByDescending(h => h.Id).ToList();
        ViewBag.Role = e?.JobRoleId is int role ? db.JobRoles.Find(role)?.Name : "Legacy · unassigned";
        return e is null ? NotFound() : View(e);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult StaffInvitation(int id)
    {
        var employee = db.Employees.Find(id);
        if (employee is null) return NotFound();
        var token = registration.CreateInvitation(id);
        if (token is null)
        {
            TempData["Error"] = "This employee needs an active Staff account before you can create an invitation.";
            return RedirectToAction(nameof(Details), new { id });
        }
        ViewData["InvitationPath"] = Url.Action(nameof(AccountController.RegisterStaff), "Account") + "#" + token;
        return View(employee);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Save([Bind("Id,Name,Email,Phone,DepartmentId,JobRoleId,PositionId,HireDate,Status,Salary")] Employee employee, string? reason, EmployeeOnboardingInput onboarding)
    {
        using var transaction = db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);
        var created = employee.Id == 0;
        var profile = created ? ReadOnboarding(employee, onboarding) : null;
        var old = created ? null : db.Employees.AsNoTracking().SingleOrDefault(e => e.Id == employee.Id);
        if (!created && old == null) return NotFound();
        employee.Phone ??= "";
        ViewBag.Reason = reason;
        var loginEmail = employee.Email?.Trim().ToLowerInvariant();
        if (db.Employees.Any(e => e.Email == employee.Email && e.Id != employee.Id) ||
            db.UserAccounts.Any(a => a.Email == loginEmail && (created || a.EmployeeId == null || a.EmployeeId != employee.Id)))
            ModelState.AddModelError("Email", "That work email is already in use.");
        if (employee.Status is not ("Active" or "Inactive" or "On leave"))
            ModelState.AddModelError("Status", "Choose a listed status.");
        if (employee.Salary < 0 || !Request.Form.ContainsKey("Salary") || decimal.Round(employee.Salary, 2) != employee.Salary
            || Request.Form["Salary"].ToString().Contains(','))
            ModelState.AddModelError("Salary", "Enter a nonnegative USD amount with up to two decimal places.");
        var changed = old?.Salary != employee.Salary;
        if (changed && (string.IsNullOrWhiteSpace(reason) || reason.Length > 500))
            ModelState.AddModelError("reason", "Enter a salary reason of up to 500 characters.");

        var department = db.Departments.SingleOrDefault(d => d.Id == employee.DepartmentId && !d.Archived);
        var role = db.JobRoles.SingleOrDefault(r => r.Id == employee.JobRoleId && !r.Archived && r.DepartmentId == employee.DepartmentId);
        var position = db.Positions.SingleOrDefault(p => p.Id == employee.PositionId && !p.Archived
            && p.JobRoleId == employee.JobRoleId && p.DepartmentId == employee.DepartmentId);
        if (department != null && role != null && position != null)
        {
            employee.Department = department.Name;
            employee.Position = position.Name;
        }
        else if (old != null && KeepsExistingAssignment(old, employee))
        {
            employee.DepartmentId = old.DepartmentId;
            employee.JobRoleId = old.JobRoleId;
            employee.PositionId = old.PositionId;
            employee.Department = old.Department;
            employee.Position = old.Position;
        }
        else ModelState.AddModelError(department == null ? "DepartmentId" : role == null ? "JobRoleId" : "PositionId",
            "Choose an active department, job role and matching position.");
        if (!ModelState.IsValid) return Form(employee, old);
        if (created) db.Employees.Add(employee);
        else db.Employees.Update(employee);
        db.SaveChanges();
        if (changed) db.SalaryHistory.Add(new SalaryChange
        {
            EmployeeId = employee.Id,
            OldAmount = old?.Salary,
            NewAmount = employee.Salary,
            Reason = reason!.Trim(),
            AdminId = access.AccountId
        });
        if (created)
        {
            profile!.EmployeeId = employee.Id;
            if (profile.EmployeeCode.Length == 0) profile.EmployeeCode = $"EMP-{employee.Id:D4}";
            db.EmployeeProfiles.Add(profile);
            foreach (var (feature, choice) in onboarding.Permissions.Where(x => x.Value is "on" or "off"))
                db.AccessChanges.Add(new AccessChange
                {
                    EmployeeId = employee.Id, Feature = feature, Enabled = choice == "on", AdminId = access.AccountId
                });
            store.AddStaffAccount(employee, db, onboarding.Password!);
        }
        else store.SyncStaffAccount(employee, db);
        db.SaveChanges();
        transaction.Commit();
        TempData["Message"] = !created ? "Employee saved." : employee.Status == "Inactive"
            ? "Employee and Staff account saved. Set the employee to Active to allow sign-in."
            : "Employee saved. They can now sign in as Staff with their username and password.";
        return created ? RedirectToAction(nameof(Details), new { id = employee.Id }) : RedirectToAction(nameof(Index));
    }

    private EmployeeProfile ReadOnboarding(Employee employee, EmployeeOnboardingInput input)
    {
        string Clean(string? value) => value?.Trim() ?? "";
        void Invalid(string field, string error) => ModelState.AddModelError("onboarding." + field, error);
        var first = Clean(input.FirstName);
        var last = Clean(input.LastName);
        employee.Name = string.Join(" ", new[] { first, last }.Where(x => x.Length > 0));
        ModelState.Remove(nameof(Employee.Name));
        ModelState.Remove("employee.Name");
        if (first.Length == 0 || employee.Name.Length > 80)
            Invalid(nameof(input.FirstName), "Enter a first name and keep the full name to 80 characters or fewer.");
        var code = Clean(input.EmployeeCode).ToUpperInvariant();
        if (code.Length > 0 && (!System.Text.RegularExpressions.Regex.IsMatch(code, @"^[A-Z0-9][A-Z0-9_-]{0,23}$")
            || System.Text.RegularExpressions.Regex.IsMatch(code, @"^EMP-\d{4,}$")
            || db.EmployeeProfiles.Any(p => p.EmployeeCode == code)))
            Invalid(nameof(input.EmployeeCode), "Choose an unused custom ID without spaces, or leave it blank for an automatic EMP ID.");
        var username = Clean(input.Username).ToLowerInvariant();
        if (!System.Text.RegularExpressions.Regex.IsMatch(username, @"^[a-z0-9][a-z0-9._-]{2,39}$")
            || username is "staff" or "admin" || db.EmployeeProfiles.Any(p => p.Username == username))
            Invalid(nameof(input.Username), "Choose an unused username of 3–40 letters, numbers, dots, dashes, or underscores.");
        if (string.IsNullOrWhiteSpace(input.Password) || input.Password.Length is < 12 or > 128)
            Invalid(nameof(input.Password), "Use a password between 12 and 128 characters.");
        if (!string.Equals(input.Password, input.ConfirmPassword, StringComparison.Ordinal))
            Invalid(nameof(input.ConfirmPassword), "Passwords do not match.");
        if (string.IsNullOrWhiteSpace(employee.Phone)) ModelState.AddModelError("Phone", "Enter a phone number.");
        var company = Clean(input.Company);
        var about = Clean(input.About);
        if (company.Length is 0 or > 120) Invalid(nameof(input.Company), "Enter a company name up to 120 characters.");
        if (about.Length is 0 or > 1500) Invalid(nameof(input.About), "Enter an About description up to 1,500 characters.");
        if (input.Permissions.Any(x => !StaffAccess.Features.ContainsKey(x.Key) || x.Value is not ("on" or "off" or "inherit")))
            Invalid(nameof(input.Permissions), "Choose one of the available Staff permission options.");
        var profile = new EmployeeProfile { FirstName = first, LastName = last, Username = username, EmployeeCode = code, Company = company, About = about };
        if (input.Photo is { Length: > 0 } photo)
        {
            if (photo.Length <= 4 * 1024 * 1024)
            {
                using var file = new MemoryStream();
                photo.CopyTo(file);
                var bytes = file.ToArray();
                if (bytes.Length >= 12 && bytes.AsSpan().StartsWith(new byte[] {137,80,78,71,13,10,26,10})) profile.PhotoType = "image/png";
                else if (bytes.Length >= 4 && bytes[0] == 255 && bytes[1] == 216 && bytes[2] == 255) profile.PhotoType = "image/jpeg";
                if (profile.PhotoType is not null) profile.Photo = bytes;
            }
            if (profile.Photo is null) Invalid(nameof(input.Photo), "Upload a PNG or JPEG that is no larger than 4 MB.");
        }
        ViewBag.Onboarding = new EmployeeOnboardingInput
        {
            FirstName = first, LastName = last, EmployeeCode = code, Username = username, Company = company, About = about,
            Permissions = input.Permissions
        };
        return profile;
    }

    // Disabled choices are absent from a browser POST. Compare the exact visible prefix
    // against the stored path before restoring any hidden legacy IDs or names.
    private bool KeepsExistingAssignment(Employee old, Employee input)
    {
        if (old.Status == "Inactive" && input.Status != "Inactive") return false;
        var department = db.Departments.Any(d => d.Id == old.DepartmentId && !d.Archived) ? old.DepartmentId : null;
        var role = department != null && db.JobRoles.Any(r => r.Id == old.JobRoleId && !r.Archived
            && r.DepartmentId == department) ? old.JobRoleId : null;
        if (role != null && db.Positions.Any(p => p.Id == old.PositionId && !p.Archived
            && p.JobRoleId == role && p.DepartmentId == department)) return false;
        return input.DepartmentId == department && input.JobRoleId == role && input.PositionId == null;
    }

    [HttpGet, ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult SetStaffPassword(int id) => StaffPasswordForm(id);

    [HttpPost, ValidateAntiForgeryToken, ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult SetStaffPassword(int id, StaffPasswordResetInput input)
    {
        if (!ModelState.IsValid) return StaffPasswordForm(id);
        if (!store.SetStaffPassword(id, input.NewPassword)) return NotFound();
        TempData["Message"] = "Staff password changed. Share the new password privately. The previous password no longer works.";
        return RedirectToAction(nameof(Details), new { id });
    }

    private IActionResult StaffPasswordForm(int id)
    {
        var employee = db.Employees.AsNoTracking().Where(e => e.Id == id)
            .Select(e => new { e.Name, e.Email }).SingleOrDefault();
        if (employee is null || !db.UserAccounts.Any(a => a.Role == "Staff" && a.EmployeeId == id)) return NotFound();
        ViewData["EmployeeId"] = id;
        ViewData["EmployeeName"] = employee.Name;
        ViewData["EmployeeEmail"] = employee.Email;
        return View(nameof(SetStaffPassword), new StaffPasswordResetInput());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        if (db.Employees.Find(id) is { } employee)
        {
            employee.Status = "Inactive";
            db.SaveChanges();
            TempData["Message"] = "Employee marked inactive. Historical records retained.";
        }
        return RedirectToAction("Index");
    }
}
