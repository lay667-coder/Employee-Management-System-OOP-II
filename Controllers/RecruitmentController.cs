using System.Text.Json;
using Employee_Management_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Management_System.Controllers;

[Authorize(Roles = "Admin")]
public sealed class RecruitmentController(IWebHostEnvironment environment) : Controller
{
    private static readonly object JobLock = new();
    private static readonly string SavedJobs = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Employee_System_Sample", "created-jobs.json");

    private static List<PresentationJob> ReadJobs(string file) =>
        JsonSerializer.Deserialize<List<PresentationJob>>(System.IO.File.ReadAllText(file))
        ?? throw new InvalidDataException("Invalid job list.");

    private string SampleJobs => Path.Combine(environment.ContentRootPath, "Presentation", "Jobs.json");

    [HttpGet]
    public IActionResult Create()
    {
        if (!environment.IsEnvironment("Presentation")) return NotFound();
        return View(new NewJob());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(NewJob input)
    {
        if (!environment.IsEnvironment("Presentation")) return NotFound();
        if (!ModelState.IsValid) return View(input);
        try
        {
            lock (JobLock)
            {
                List<PresentationJob> saved = System.IO.File.Exists(SavedJobs) ? ReadJobs(SavedJobs) : [];
                var id = ReadJobs(SampleJobs).Concat(saved).Select(j => j.Id).DefaultIfEmpty().Max() + 1;
                saved.Insert(0, new PresentationJob(id, input.Title.Trim(), input.Department.Trim(),
                    input.Location.Trim(), input.Type, input.Openings, input.Status, input.Description.Trim(),
                    input.Responsibilities.Trim(), input.Qualifications.Trim()));
                Directory.CreateDirectory(Path.GetDirectoryName(SavedJobs)!);
                var temp = SavedJobs + ".tmp";
                System.IO.File.WriteAllText(temp, JsonSerializer.Serialize(saved));
                System.IO.File.Move(temp, SavedJobs, true);
                TempData["Message"] = "Job added.";
                return RedirectToAction(nameof(Jobs), new { id });
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
        {
            ModelState.AddModelError("", "Could not save the job. Check the local job files and try again.");
            return View(input);
        }
    }

    public IActionResult Jobs(string? q, string? status, int? id)
    {
        if (!environment.IsEnvironment("Presentation")) return NotFound();
        if (!System.IO.File.Exists(SampleJobs)) return NotFound();
        var jobs = ReadJobs(SampleJobs);
        lock (JobLock)
        {
            if (System.IO.File.Exists(SavedJobs)) jobs.InsertRange(0, ReadJobs(SavedJobs));
        }
        var selected = id.HasValue ? jobs.SingleOrDefault(x => x.Id == id.Value) : null;
        if (id.HasValue && selected is null) return NotFound();
        var query = q?.Trim() ?? "";
        var filter = status is "Open" or "Reviewing" or "Closed" ? status : "";
        var filtered = jobs.Where(x => (filter=="" || x.Status==filter) &&
            (query=="" || x.Title.Contains(query,StringComparison.OrdinalIgnoreCase) ||
            x.Department.Contains(query,StringComparison.OrdinalIgnoreCase) ||
            x.Location.Contains(query,StringComparison.OrdinalIgnoreCase))).ToList();
        return View(new PresentationJobsPage(filtered,selected,query,filter));
    }
}
