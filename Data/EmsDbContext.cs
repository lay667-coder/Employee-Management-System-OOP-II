using Employee_Management_System.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Employee_Management_System.Data;

public sealed class EmsDbContext(DbContextOptions<EmsDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<EmployeeProfile> EmployeeProfiles => Set<EmployeeProfile>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<Attendance> AttendanceRecords => Set<Attendance>();
    public DbSet<Payroll> PayrollRecords => Set<Payroll>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<PerformanceReview> PerformanceReviews => Set<PerformanceReview>();
    public DbSet<NotificationItem> Notifications => Set<NotificationItem>();
    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();

    public DbSet<JobRole> JobRoles => Set<JobRole>();
    public DbSet<Position> Positions => Set<Position>();
    public DbSet<SalaryChange> SalaryHistory => Set<SalaryChange>();
    public DbSet<AccessChange> AccessChanges => Set<AccessChange>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SalaryChange>().Property(x => x.OldAmount).HasPrecision(12, 2);
        modelBuilder.Entity<SalaryChange>().Property(x => x.NewAmount).HasPrecision(12, 2);
        var dateOnly = new ValueConverter<DateOnly, DateTime>(
            value => value.ToDateTime(TimeOnly.MinValue),
            value => DateOnly.FromDateTime(value));
        var nullableTimeOnly = new ValueConverter<TimeOnly?, TimeSpan?>(
            value => value.HasValue ? value.Value.ToTimeSpan() : null,
            value => value.HasValue ? TimeOnly.FromTimeSpan(value.Value) : null);

        modelBuilder.Entity<Employee>().HasKey(x => x.Id);
        modelBuilder.Entity<EmployeeProfile>().ToTable("EmployeeProfiles").HasKey(x => x.EmployeeId);
        modelBuilder.Entity<LeaveRequest>().HasKey(x => x.Id);
        modelBuilder.Entity<Attendance>().HasKey(x => new { x.EmployeeId, x.Date });
        modelBuilder.Entity<Payroll>().HasKey(x => x.Id);
        modelBuilder.Entity<Department>().HasKey(x => x.Id);
        modelBuilder.Entity<PerformanceReview>().HasKey(x => x.Id);
        modelBuilder.Entity<NotificationItem>().HasKey(x => x.Id);
        modelBuilder.Entity<UserAccount>().HasKey(x => x.Id);

        modelBuilder.Entity<Employee>().Ignore(x => x.Initials);
        modelBuilder.Entity<Payroll>().Ignore(x => x.Net);
        modelBuilder.Entity<Employee>().Property(x => x.Name).HasMaxLength(80).IsRequired();
        modelBuilder.Entity<Employee>().Property(x => x.Email).HasMaxLength(254).IsRequired();
        modelBuilder.Entity<Employee>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<Employee>().Property(x => x.Salary).HasPrecision(12, 2);
        modelBuilder.Entity<Employee>().Property(x => x.HireDate).HasConversion(dateOnly).HasColumnType("date");
        modelBuilder.Entity<LeaveRequest>().Property(x => x.From).HasConversion(dateOnly).HasColumnType("date");
        modelBuilder.Entity<LeaveRequest>().Property(x => x.To).HasConversion(dateOnly).HasColumnType("date");
        modelBuilder.Entity<Attendance>().Property(x => x.Date).HasConversion(dateOnly).HasColumnType("date");
        modelBuilder.Entity<Attendance>().Property(x => x.CheckIn).IsConcurrencyToken().HasConversion(nullableTimeOnly)
            .HasColumnType("time(6)");
        modelBuilder.Entity<Attendance>().Property(x => x.CheckOut).IsConcurrencyToken().HasConversion(nullableTimeOnly)
            .HasColumnType("time(6)");
        modelBuilder.Entity<PerformanceReview>().Property(x => x.ReviewDate).HasConversion(dateOnly)
            .HasColumnType("date");
        modelBuilder.Entity<Payroll>().Property(x => x.Basic).HasPrecision(12, 2);
        modelBuilder.Entity<Payroll>().Property(x => x.Allowance).HasPrecision(12, 2);
        modelBuilder.Entity<Payroll>().Property(x => x.Deduction).HasPrecision(12, 2);
        modelBuilder.Entity<UserAccount>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<UserAccount>().Property(x => x.Email).HasMaxLength(254);
        modelBuilder.Entity<UserAccount>().Property(x => x.PasswordSalt).HasMaxLength(32);
        modelBuilder.Entity<UserAccount>().Property(x => x.PasswordHash).HasMaxLength(32);
    }
}
