namespace Employee_Management_System.Models;

public sealed record WorkspaceRow(string[] Values, int? EmployeeId = null);
public sealed record WorkspacePage(string Title, string Description, string[] Columns, IReadOnlyList<WorkspaceRow> Rows,
    string? Export = null, string? ReportKey = null, DateOnly? Date = null, bool Planned = false);
