using System.Security.Cryptography;
using System.Text.Json;
using Employee_Management_System.Data;
using Employee_Management_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management_System.Services;

// Stateless repository: each operation uses a fresh context and persists only its own rows.
public sealed class PeopleStore(IDbContextFactory<EmsDbContext> factory)
{
    private EmsDbContext Open() => factory.CreateDbContext();

    public List<Employee> Employees
    {
        get
        {
            using var db = Open();
            return db.Employees.AsNoTracking().ToList();
        }
    }

    public List<LeaveRequest> Leaves
    {
        get
        {
            using var db = Open();
            return db.LeaveRequests.AsNoTracking().ToList();
        }
    }

    public List<Attendance> Attendance
    {
        get
        {
            using var db = Open();
            return db.AttendanceRecords.AsNoTracking().ToList();
        }
    }

    public List<Payroll> Payroll
    {
        get
        {
            using var db = Open();
            return db.PayrollRecords.AsNoTracking().ToList();
        }
    }

    public List<Department> Departments
    {
        get
        {
            using var db = Open();
            return db.Departments.AsNoTracking().ToList();
        }
    }

    public List<PerformanceReview> Reviews
    {
        get
        {
            using var db = Open();
            return db.PerformanceReviews.AsNoTracking().ToList();
        }
    }

    public static void SetupDatabase(IDbContextFactory<EmsDbContext> factory, IHostEnvironment environment)
    {
        using var db = factory.CreateDbContext();
        db.Database.EnsureCreated();
        db.Database.ExecuteSqlRaw(
            "CREATE TABLE IF NOT EXISTS Departments (Id int NOT NULL AUTO_INCREMENT, Name varchar(80) NOT NULL, Manager longtext NOT NULL, Description longtext NOT NULL, PRIMARY KEY (Id)) CHARACTER SET=utf8mb4");
        db.Database.ExecuteSqlRaw(
            "CREATE TABLE IF NOT EXISTS PerformanceReviews (Id int NOT NULL AUTO_INCREMENT, EmployeeId int NOT NULL, EmployeeName longtext NOT NULL, Reviewer longtext NOT NULL, ReviewDate date NOT NULL, Score int NOT NULL, Goals longtext NOT NULL, Feedback longtext NOT NULL, PRIMARY KEY (Id)) CHARACTER SET=utf8mb4");
        db.Database.ExecuteSqlRaw(
            "CREATE TABLE IF NOT EXISTS Notifications (Id int NOT NULL AUTO_INCREMENT, UserEmail longtext NOT NULL, Title longtext NOT NULL, Message longtext NOT NULL, CreatedAt datetime(6) NOT NULL, IsRead tinyint(1) NOT NULL, PRIMARY KEY (Id)) CHARACTER SET=utf8mb4");
        db.Database.ExecuteSqlRaw(
            "CREATE TABLE IF NOT EXISTS UserAccounts (Id int NOT NULL AUTO_INCREMENT, Email varchar(254) NOT NULL, DisplayName longtext NOT NULL, Role longtext NOT NULL, EmployeeId int NULL, PasswordSalt varbinary(32) NOT NULL, PasswordHash varbinary(32) NOT NULL, PRIMARY KEY (Id), UNIQUE KEY IX_UserAccounts_Email (Email)) CHARACTER SET=utf8mb4");
        // Import legacy JSON only when every application table is empty. Never replace existing rows.
        if (db.Employees.Any() || db.LeaveRequests.Any() || db.AttendanceRecords.Any() || db.PayrollRecords.Any() ||
            db.Departments.Any() || db.PerformanceReviews.Any() || db.Notifications.Any() ||
            db.UserAccounts.Any()) return;
        var path = Path.Combine(environment.ContentRootPath, "App_Data", "ems.json");
        if (!File.Exists(path)) return;
        SeedData? seed;
        try
        {
            seed = JsonSerializer.Deserialize<SeedData>(File.ReadAllText(path));
        }
        catch (JsonException)
        {
            return;
        }

        if (seed?.Employees is null || seed.Leaves is null || seed.Attendance is null || seed.Payroll is null) return;
        db.Employees.AddRange(seed.Employees);
        db.LeaveRequests.AddRange(seed.Leaves);
        db.AttendanceRecords.AddRange(seed.Attendance);
        db.PayrollRecords.AddRange(seed.Payroll);
        db.Departments.AddRange(seed.Employees.Select(x => x.Department).Where(name => !string.IsNullOrWhiteSpace(name))
            .Distinct(StringComparer.OrdinalIgnoreCase).Select(x => new Department { Name = x }));
        AddDevelopmentAccounts(db, seed.Employees);
        db.SaveChanges();
    }

    private static void AddDevelopmentAccounts(EmsDbContext db, IReadOnlyCollection<Employee> employees)
    {
        AddAccount("admin@northstar.test", "Northstar People Admin", "Admin", null, "Northstar2027!");

        var sampleStaff = employees.FirstOrDefault(employee =>
            string.Equals(NormalizeEmail(employee.Email), "ava.chen@northstar.test", StringComparison.Ordinal));
        if (sampleStaff is not null)
            AddAccount(sampleStaff.Email, sampleStaff.Name, "Staff", sampleStaff.Id, "Welcome2027!");

        void AddAccount(string email, string displayName, string role, int? employeeId, string password)
        {
            var passwordHash = HashPassword(password);
            db.UserAccounts.Add(new UserAccount
            {
                Email = NormalizeEmail(email),
                DisplayName = displayName,
                Role = role,
                EmployeeId = employeeId,
                PasswordSalt = passwordHash.Salt,
                PasswordHash = passwordHash.Hash
            });
        }
    }

    public bool RecordAttendance(int employeeId, string employeeName, DateOnly date, TimeOnly time, bool checkOut)
    {
        using var db = Open();
        var row = db.AttendanceRecords.Find(employeeId, date);
        if (checkOut)
        {
            if (row?.CheckIn is not TimeOnly start || row.CheckOut != null || time < start) return false;
            row.CheckOut = time;
        }
        else if (row is null)
        {
            row = new() { EmployeeId = employeeId, EmployeeName = employeeName, Date = date, CheckIn = time };
            db.AttendanceRecords.Add(row);
        }
        else if (row.CheckIn is null && row.CheckOut is null) row.CheckIn = time;
        else return false;

        try
        {
            db.SaveChanges();
            return true;
        }
        catch (DbUpdateConcurrencyException) { return false; }
        catch (DbUpdateException ex) when (ex.InnerException is MySql.Data.MySqlClient.MySqlException { Number: 1062 })
        {
            // A simultaneous check-in already inserted this employee's daily record.
            return false;
        }
    }

    public void AddLeave(LeaveRequest item)
    {
        using var db = Open();
        db.LeaveRequests.Add(item);
        StaffAccess.Notify(db, null, "General", "New leave request", $"{item.EmployeeName} requested leave.");
        db.SaveChanges();
    }

    public void DecideLeave(int id, string decision)
    {
        using var db = Open();
        var l = db.LeaveRequests.Find(id);
        if (l is null || l.Status != "Pending" || decision is not ("Approve" or "Reject")) return;
        l.Status = decision == "Approve" ? "Approved" : "Rejected";
        StaffAccess.Notify(db, l.EmployeeId, "Leave", "Leave request updated",
            $"Your request was {l.Status.ToLowerInvariant()}.");
        db.SaveChanges();
    }

    public void ProcessPayroll(string month, StaffAccess access)
    {
        using var db = Open();
        var emps = db.Employees.Where(e => e.Status == "Active").ToList();
        var existing = db.PayrollRecords.Where(p => p.Month == month).Select(p => p.EmployeeId).ToHashSet();
        foreach (var e in emps.Where(e => !existing.Contains(e.Id)))
        {
            db.PayrollRecords.Add(new()
            {
                EmployeeId = e.Id,
                EmployeeName = e.Name,
                Month = month,
                Basic = e.Salary,
                Allowance = 400,
                Deduction = 125
            });
            if (access.Enabled(e.Id, "Payslips"))
                StaffAccess.Notify(db, e.Id, "Payslips", "Payslip available", $"Your {month} payslip is ready.");
        }

        db.SaveChanges();
    }

    public void SaveReview(PerformanceReview r, string email)
    {
        using var db = Open();
        if (r.Id == 0) db.PerformanceReviews.Add(r);
        else
        {
            var row = db.PerformanceReviews.Find(r.Id);
            if (row is null) return;
            row.EmployeeId = r.EmployeeId;
            row.EmployeeName = r.EmployeeName;
            row.ReviewDate = r.ReviewDate;
            row.Score = r.Score;
            row.Goals = r.Goals;
            row.Feedback = r.Feedback;
        }

        StaffAccess.Notify(db, r.EmployeeId, "General", "Performance review added", "A review is available in Performance.");
        db.SaveChanges();
    }

    public void DeleteReview(int id)
    {
        using var db = Open();
        db.PerformanceReviews.RemoveRange(db.PerformanceReviews.Where(x => x.Id == id));
        db.SaveChanges();
    }

    private static (byte[] Salt, byte[] Hash) HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(32);
        return (salt, Rfc2898DeriveBytes.Pbkdf2(password, salt, 210000, HashAlgorithmName.SHA256, 32));
    }

    public void AddStaffAccount(Employee employee, EmsDbContext db, string password)
    {
        var email = NormalizeEmail(employee.Email);
        var h = HashPassword(password);
        db.UserAccounts.Add(new()
        {
            Email = email,
            DisplayName = employee.Name,
            Role = "Staff",
            EmployeeId = employee.Id,
            PasswordSalt = h.Salt,
            PasswordHash = h.Hash
        });
    }

    public const string PasswordVersionClaim = "ems-password-version";
    public static string PasswordVersion(UserAccount account) => Convert.ToHexString(SHA256.HashData(account.PasswordSalt));

    public void RequestStaffPasswordHelp(string identifier)
    {
        using var db = Open();
        var login = NormalizeEmail(identifier);
        var employee = (from account in db.UserAccounts.AsNoTracking()
                        join person in db.Employees.AsNoTracking() on account.EmployeeId equals (int?)person.Id
                        where account.Role == "Staff" && person.Status != "Inactive" &&
                              (account.Email == login || db.EmployeeProfiles.Any(p => p.EmployeeId == person.Id && p.Username == login))
                        select new { person.Id, person.Name, person.Email }).FirstOrDefault();
        if (employee is null) return;
        var category = $"StaffPasswordReset:{employee.Id}";
        var cutoff = DateTime.Now.AddMinutes(-10);
        if (db.Notifications.Any(n => n.Kind == category && n.CreatedAt >= cutoff)) return;
        StaffAccess.Notify(db, null, category, "Staff password reset requested",
            $"{employee.Name} ({employee.Email}) requested help signing in. Verify their identity before resetting the password.");
        db.SaveChanges();
    }

    public bool SetStaffPassword(int employeeId, string password)
    {
        using var db = Open();
        var account = db.UserAccounts.FirstOrDefault(a => a.Role == "Staff" && a.EmployeeId == employeeId &&
            db.Employees.Any(e => e.Id == employeeId));
        if (account is null) return false;
        var hash = HashPassword(password);
        account.PasswordSalt = hash.Salt;
        account.PasswordHash = hash.Hash;
        var category = $"StaffPasswordReset:{employeeId}";
        foreach (var item in db.Notifications.Where(n => n.Kind == category))
        {
            item.Kind = $"StaffPasswordHandled:{employeeId}";
            item.IsRead = true;
        }
        db.SaveChanges();
        return true;
    }

    public void SyncStaffAccount(Employee employee, EmsDbContext db)
    {
        var account = db.UserAccounts.FirstOrDefault(u => u.EmployeeId == employee.Id && u.Role == "Staff");
        if (account is not null)
        {
            account.Email = NormalizeEmail(employee.Email);
            account.DisplayName = employee.Name;
            db.SaveChanges();
        }
    }

    public void RemoveStaffAccount(int id)
    {
        using var db = Open();
        db.UserAccounts.RemoveRange(db.UserAccounts.Where(u => u.EmployeeId == id));
        db.SaveChanges();
    }

    private const string TestStaffEmail = "staff-test@northstar.invalid";

    public static bool IsTestStaff(UserAccount account) =>
        account.Role == "Staff" && account.EmployeeId == null && account.Email == TestStaffEmail;

    public bool HasActiveEmployee(int? id)
    {
        using var db = Open();
        return db.Employees.Any(e => e.Id == id && e.Status != "Inactive");
    }

    public UserAccount? Authenticate(string accountType, string username, string password)
    {
        using var db = Open();
        var accounts = db.UserAccounts.AsNoTracking();
        UserAccount? user;
        if (accountType == "Admin" && username.Trim().Equals("admin", StringComparison.OrdinalIgnoreCase))
        {
            // The shared alias must never pick an arbitrary administrator.
            var admins = accounts.Where(a => a.Role == "Admin").Take(2).ToList();
            user = admins.Count == 1 ? admins[0] : null;
        }
        else if (accountType == "Staff" && username.Trim().Equals("staff", StringComparison.OrdinalIgnoreCase))
        {
            user = accounts.SingleOrDefault(a => a.Email == TestStaffEmail && a.Role == "Staff" && a.EmployeeId == null);
        }
        else if (accountType == "Staff" && new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(username))
        {
            var email = NormalizeEmail(username);
            user = accounts.SingleOrDefault(a => a.Role == "Staff" && a.Email == email);
        }
        else if (accountType == "Staff")
        {
            var alias = username.Trim().ToLowerInvariant();
            user = accounts.SingleOrDefault(a => a.Role == "Staff" && a.EmployeeId != null
                && db.EmployeeProfiles.Any(p => p.EmployeeId == a.EmployeeId && p.Username == alias));
        }
        else return null;
        if (user?.Role != accountType) return null;
        if (user is null) return null;
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, user.PasswordSalt, 210000, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(hash, user.PasswordHash) ? user : null;
    }

    public UserAccount? FindStaffForInvitation(int employeeId)
    {
        using var db = Open();
        return db.UserAccounts.AsNoTracking().FirstOrDefault(a => a.Role == "Staff" &&
            a.EmployeeId == employeeId && db.Employees.Any(e => e.Id == employeeId && e.Status != "Inactive"));
    }

    public bool CompleteStaffRegistration(int accountId, int employeeId, string email, byte[] previousSalt, string password)
    {
        using var db = Open();
        var fresh = HashPassword(password);
        return db.Database.ExecuteSqlInterpolated($"""
            UPDATE UserAccounts
            SET PasswordSalt = {fresh.Salt}, PasswordHash = {fresh.Hash}
            WHERE Id = {accountId} AND Role = 'Staff' AND EmployeeId = {employeeId}
              AND Email = {email} AND PasswordSalt = {previousSalt}
              AND EXISTS (SELECT 1 FROM Employees WHERE Id = {employeeId} AND Status <> 'Inactive')
            """) == 1;
    }

    public UserAccount? FindRecoveryAccount(string email)
    {
        using var db = Open();
        var normalizedEmail = NormalizeEmail(email);
        return db.UserAccounts.AsNoTracking().FirstOrDefault(user => user.Email == normalizedEmail);
    }

    public bool CompletePasswordRecovery(int accountId, string email, byte[] previousSalt, string password)
    {
        using var db = Open();
        var fresh = HashPassword(password);
        return db.Database.ExecuteSqlInterpolated($"""
            UPDATE UserAccounts
            SET PasswordSalt = {fresh.Salt}, PasswordHash = {fresh.Hash}
            WHERE Id = {accountId} AND Role = 'Admin' AND Email = {email} AND PasswordSalt = {previousSalt}
            """) == 1;
    }

    public bool ChangePassword(string email, string current, string next)
    {
        using var db = Open();
        var normalizedEmail = NormalizeEmail(email);
        var user = db.UserAccounts.FirstOrDefault(u => u.Email == normalizedEmail && u.Role == "Staff");
        if (user is null) return false;
        var hash = Rfc2898DeriveBytes.Pbkdf2(current, user.PasswordSalt, 210000, HashAlgorithmName.SHA256, 32);
        if (!CryptographicOperations.FixedTimeEquals(hash, user.PasswordHash)) return false;
        var fresh = HashPassword(next);
        user.PasswordSalt = fresh.Salt;
        user.PasswordHash = fresh.Hash;
        db.SaveChanges();
        return true;
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private sealed record SeedData(
        List<Employee> Employees,
        List<LeaveRequest> Leaves,
        List<Attendance> Attendance,
        List<Payroll> Payroll);
}
