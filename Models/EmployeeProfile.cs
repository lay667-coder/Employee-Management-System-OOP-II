using System.ComponentModel.DataAnnotations;
namespace Employee_Management_System.Models;

public sealed class EmployeeProfile
{
    public int EmployeeId { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string EmployeeCode { get; set; } = "";
    public string Username { get; set; } = "";
    public string Company { get; set; } = "";
    public string About { get; set; } = "";
    public byte[]? Photo { get; set; }
    public string? PhotoType { get; set; }
}

public sealed class EmployeeOnboardingInput
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? EmployeeCode { get; set; }
    public string? Username { get; set; }
    public string? Password { get; set; }
    public string? ConfirmPassword { get; set; }
    public string? Company { get; set; }
    public string? About { get; set; }
    public Microsoft.AspNetCore.Http.IFormFile? Photo { get; set; }
    public Dictionary<string, string> Permissions { get; set; } = new();
}
