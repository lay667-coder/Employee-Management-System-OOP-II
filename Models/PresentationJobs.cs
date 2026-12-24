using System.ComponentModel.DataAnnotations;

namespace Employee_Management_System.Models;

public sealed record PresentationJob(int Id, string Title, string Department, string Location, string Type,
    int Openings, string Status, string Description, string Responsibilities, string Qualifications);

public sealed class NewJob
{
    [Required, StringLength(120), Display(Name = "Job title")]
    public string Title { get; set; } = "";
    [Required, StringLength(100)] public string Department { get; set; } = "";
    [Required, StringLength(100)] public string Location { get; set; } = "";
    [Required, AllowedValues("Full-time", "Part-time", "Contract", "Internship", "Temporary")]
    [Display(Name = "Employment type")]
    public string Type { get; set; } = "Full-time";
    [Range(1, 9999)] public int Openings { get; set; } = 1;
    [Required, AllowedValues("Open", "Reviewing", "Closed")] public string Status { get; set; } = "Open";
    [Required, StringLength(4000)] public string Description { get; set; } = "";
    [Required, StringLength(4000)] public string Responsibilities { get; set; } = "";
    [Required, StringLength(4000)] public string Qualifications { get; set; } = "";
}
public sealed record PresentationJobsPage(IReadOnlyList<PresentationJob> Jobs, PresentationJob? Selected, string Query, string Status);
