using System.Globalization;
using Employee_Management_System.Data;
using Employee_Management_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management_System.Controllers;

[Authorize(Roles = "Admin")]
public sealed class WorkspaceController(EmsDbContext db) : Controller
{
    private static readonly IReadOnlyDictionary<string, (string Title, string Note)> PlannedPages =
        new Dictionary<string, (string, string)>(StringComparer.Ordinal)
        {
            ["tickets"]=("Tickets","Employee help-desk requests and their status."),
            ["holidays"]=("Holidays","Company holiday calendars and office closure dates."),
            ["training"]=("Training","Employee training sessions, enrollment, and completion."),
            ["jobs"]=("Jobs","Job openings and their publishing status."),
            ["candidates"]=("Candidates","Candidate profiles and hiring stages."),
            ["referrals"]=("Referrals","Employee referrals and their progress."),
            ["resume-parsing"]=("Resume Parsing","Import candidate information from resumes."),
            ["campus-hiring"]=("Campus Hiring","Campus events and university hiring pipelines."),
            ["sales"]=("Sales","Sales transactions, customers, and orders."),
            ["accounting"]=("Accounting","Expenses, invoices, and accounting entries."),
            ["assets"]=("Assets","Company equipment records and employee assignments."),
            ["asset-categories"]=("Asset Categories","Categories for equipment and company property."),
            ["expense-report"]=("Expense Report","Requires recorded expenses."),
            ["invoice-report"]=("Invoice Report","Requires recorded invoices."),
            ["payment-report"]=("Payment Report","Requires recorded payments."),
            ["project-report"]=("Project Report","Requires project records."),
            ["task-report"]=("Task Report","Requires task records.")
        };

    public IActionResult Planned(string? key) => key != null && PlannedPages.TryGetValue(key,out var page)
        ? View("Data", new WorkspacePage(page.Title,page.Note,[],[],Planned:true)) : NotFound();

    public IActionResult Salary(string? q)
    {
        q=q?.Trim();
        var people=db.Employees.AsNoTracking().Where(e=>q==null || q=="" || e.Name.Contains(q) || e.Department.Contains(q));
        var rows=people.OrderBy(e=>e.Name).ThenBy(e=>e.Id).Select(e=>new {e.Id,e.Name,e.Department,e.Position,e.Salary,e.Status}).AsEnumerable()
            .Select(e=>new WorkspaceRow([e.Name,e.Department,e.Position,Money(e.Salary),e.Status],e.Id)).ToList();
        ViewBag.SalaryQuery=q;
        return View("Data",new WorkspacePage("Employee Salary","Current monthly base salary. Edit it on the employee record; issued payslips are unchanged.",
            ["Employee","Department","Designation","Monthly salary (USD)","Status"],rows));
    }

    public IActionResult PayrollItems() => View("Data",new WorkspacePage("Payroll Items",
        "These are the line items used by the existing monthly payroll calculations. This page is a reference, not a payroll configuration editor.",
        ["Item","How it works"],[
            Row("Basic pay","The base pay stored on the pay statement."),
            Row("Allowance","Additional pay included in gross pay."),
            Row("Deduction","An amount subtracted from gross pay."),
            Row("Net pay","Basic pay + allowance − deduction.")
        ]));

    public IActionResult Report(string? kind, DateOnly? date)
    {
        var day=date??DateOnly.FromDateTime(DateTime.Today);
        WorkspacePage page;
        switch(kind)
        {
            case "employee":
                var employees=db.Employees.AsNoTracking().OrderBy(x=>x.Name)
                    .Select(x=>new {x.Id,x.Name,x.Department,x.Position,x.Status,x.HireDate}).AsEnumerable()
                    .Select(x=>new WorkspaceRow([x.Name,x.Department,x.Position,x.Status,Day(x.HireDate)],x.Id)).ToList();
                page=new("Employee Report","Current employee assignments and status.",
                    ["Employee","Department","Designation","Status","Joining date"],employees,"employees");
                break;
            case "user":
                var accounts=db.UserAccounts.AsNoTracking().GroupBy(x=>x.Role).Select(g=>new {Role=g.Key,Count=g.Count()})
                    .ToList().OrderBy(x=>x.Role).Select(x=>Row(x.Role,x.Count.ToString(CultureInfo.InvariantCulture))).ToList();
                page=new("User Report","Account totals by role. Passwords and individual account details are not shown.",["Role","Accounts"],accounts);
                break;
            case "payslip":
                var slips=db.PayrollRecords.AsNoTracking().OrderByDescending(x=>x.Id)
                    .Select(x=>new {x.EmployeeId,x.EmployeeName,x.Month,x.Basic,x.Allowance,x.Deduction}).AsEnumerable()
                    .Select(x=>new WorkspaceRow([x.EmployeeName,x.Month,Money(x.Basic),Money(x.Allowance),Money(x.Deduction),Money(x.Basic+x.Allowance-x.Deduction)],x.EmployeeId)).ToList();
                page=new("Payslip Report","Amounts from existing pay statements, most recent first.",
                    ["Employee","Pay period","Basic","Allowance","Deduction","Net pay"],slips);
                break;
            case "attendance":
                var attendance=db.AttendanceRecords.AsNoTracking().Where(x=>x.Date==day).OrderBy(x=>x.EmployeeName)
                    .Select(x=>new {x.EmployeeId,x.EmployeeName,x.CheckIn,x.CheckOut}).AsEnumerable()
                    .Select(x=>new WorkspaceRow([x.EmployeeName,Clock(x.CheckIn),Clock(x.CheckOut)],x.EmployeeId)).ToList();
                page=new("Attendance Report","Check-in and check-out records for the selected date.",
                    ["Employee","Check in","Check out"],attendance,ReportKey:kind,Date:day);
                break;
            case "leave":
                var leave=db.LeaveRequests.AsNoTracking().Where(x=>x.From<=day && x.To>=day).OrderBy(x=>x.EmployeeName)
                    .Select(x=>new {x.EmployeeId,x.EmployeeName,x.Type,x.From,x.To,x.Status}).AsEnumerable()
                    .Select(x=>new WorkspaceRow([x.EmployeeName,x.Type,Day(x.From),Day(x.To),x.Status],x.EmployeeId)).ToList();
                page=new("Leave Report","Requests covering the selected date, including pending decisions.",
                    ["Employee","Type","Starts","Ends","Status"],leave,ReportKey:kind,Date:day);
                break;
            case "daily":
                var checkedIn=db.AttendanceRecords.AsNoTracking().Count(x=>x.Date==day && x.CheckIn!=null);
                var checkedOut=db.AttendanceRecords.AsNoTracking().Count(x=>x.Date==day && x.CheckOut!=null);
                var approvedLeave=db.LeaveRequests.AsNoTracking().Where(x=>x.From<=day && x.To>=day && x.Status=="Approved")
                    .Select(x=>x.EmployeeId).Distinct().Count();
                page=new("Daily Report","Attendance and approved leave totals for the selected date.",["Measure","Count"],
                    [Row("Checked in",checkedIn.ToString()),Row("Checked out",checkedOut.ToString()),Row("Employees on approved leave",approvedLeave.ToString())],
                    ReportKey:kind,Date:day);
                break;
            default: return NotFound();
        }
        return View("Data",page);
    }

    private static WorkspaceRow Row(params string[] values)=>new(values);
    private static string Money(decimal value)=>"$"+value.ToString("N2",CultureInfo.GetCultureInfo("en-US"));
    private static string Day(DateOnly value)=>value.ToString("dd MMM yyyy",CultureInfo.InvariantCulture);
    private static string Clock(TimeOnly? value)=>value?.ToString("HH:mm",CultureInfo.InvariantCulture)??"Not recorded";
}
