using System.ComponentModel.DataAnnotations;

namespace Employee_Management_System.Models;

public sealed class AdminProfile
{
    public int Id { get; set; }
    [Required, StringLength(80)]
    public string Name { get; set; } = "";
    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = "";
}
