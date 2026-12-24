using System.ComponentModel.DataAnnotations;

namespace Employee_Management_System.Models;

public class Employee
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string Name { get; set; } = "";

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = "";

    [StringLength(50)] public string? Phone { get; set; } = "";
    public int? DepartmentId { get; set; }
    public int? JobRoleId { get; set; }
    public int? PositionId { get; set; }
    public string Department { get; set; } = "People";
    public string Position { get; set; } = "";
    [Range(0, 10000000)] public decimal Salary { get; set; }
    public DateOnly HireDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string Status { get; set; } = "Active";

    public string Initials => string.Join("",
        Name.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(x => x[..1].ToUpper()));
}

public class LeaveRequest
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = "";
    public string Type { get; set; } = "Annual";
    public DateOnly From { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly To { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string Reason { get; set; } = "";
    public string Status { get; set; } = "Pending";
}

public class Attendance
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = "";
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public TimeOnly? CheckIn { get; set; }
    public TimeOnly? CheckOut { get; set; }
}

public class Payroll
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = "";
    public string Month { get; set; } = "";
    public decimal Basic { get; set; }
    public decimal Allowance { get; set; }
    public decimal Deduction { get; set; }
    public decimal Net => Basic + Allowance - Deduction;
}

public class Department
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string Name { get; set; } = "";
    public bool Archived { get; set; }
    public string Manager { get; set; } = "";
    public string Description { get; set; } = "";
}

public class PerformanceReview
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = "";
    public string Reviewer { get; set; } = "";
    public DateOnly ReviewDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [Range(1, 5)] public int Score { get; set; } = 3;
    public string Goals { get; set; } = "";
    public string Feedback { get; set; } = "";
}

public class NotificationItem
{
    public int Id { get; set; }
    public int? AccountId { get; set; }
    public string Kind { get; set; } = "General";
    public string UserEmail { get; set; } = "";
    public string Title { get; set; } = "";
    public string Message { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public bool IsRead { get; set; }
}

public class UserAccount
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string Role { get; set; } = "Staff";
    public int? EmployeeId { get; set; }
    public byte[] PasswordSalt { get; set; } = [];
    public byte[] PasswordHash { get; set; } = [];
}

public class LoginInput
{
    public bool RememberMe { get; set; }
    [Required, RegularExpression("^(Admin|Staff)$")]
    public string AccountType { get; set; } = "Admin";
    [Required, StringLength(254)]
    public string Username { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}

public class ChangePasswordInput
{
    [Required] public string CurrentPassword { get; set; } = "";
    [Required, MinLength(12)] public string NewPassword { get; set; } = "";
    [Compare(nameof(NewPassword))] public string ConfirmPassword { get; set; } = "";
}

public sealed class StaffPasswordHelpInput
{
    [Required, StringLength(254)]
    public string Username { get; set; } = "";
}

public sealed class StaffPasswordResetInput
{
    [Required, StringLength(128, MinimumLength = 12), DataType(DataType.Password)]
    public string NewPassword { get; set; } = "";

    [Required, StringLength(128), Compare(nameof(NewPassword)), DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = "";
}

public class ForgotPasswordInput
{
    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = "";
}

public class RecoveryPasswordInput
{
    [Required, StringLength(2048)]
    public string Token { get; set; } = "";

    [Required, StringLength(128, MinimumLength = 12), DataType(DataType.Password)]
    public string NewPassword { get; set; } = "";

    [Required, Compare(nameof(NewPassword)), DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = "";
}

public class JobRole
{
    public int Id { get; set; }
    public int DepartmentId { get; set; }
    public string Name { get; set; } = "";
    public bool Archived { get; set; }
}

public class Position
{
    public int Id { get; set; }
    public int DepartmentId { get; set; }
    public int? JobRoleId { get; set; }
    public string Name { get; set; } = "";
    public bool Archived { get; set; }
}

public class SalaryChange
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public decimal? OldAmount { get; set; }
    public decimal NewAmount { get; set; }
    public string Reason { get; set; } = "";
    public int AdminId { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}

public class AccessChange
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string Feature { get; set; } = "";
    public bool? Enabled { get; set; }
    public int AdminId { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}
