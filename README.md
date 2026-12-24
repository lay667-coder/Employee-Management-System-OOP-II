
# Employee Management System (EMS)

<p align="center">
  <strong>A Modern Human Resource and Workforce Management System</strong>
</p>

<p align="center">
  An integrated web-based platform designed to simplify employee administration, workforce management, attendance tracking, payroll, recruitment, and organizational operations.
</p>

<p align="center">
  C# · ASP.NET Core MVC · Entity Framework Core · MySQL · JetBrains Rider
</p>

---

## Overview

The Employee Management System (EMS) is a full-stack web application developed to modernize traditional human resource management processes and improve organizational efficiency.

The platform provides administrators with centralized tools for managing employee records, departments, designations, attendance, leave requests, payroll, recruitment, performance evaluations, and organizational policies.

Staff members can access authorized system features, manage their personal profiles, receive notifications, and manage their account information.

The system combines ASP.NET Core MVC, C#, Entity Framework Core, and MySQL to provide an integrated and maintainable workforce management application.

## Project Information

| Item | Description |
|---|---|
| Project Name | Employee Management System |
| Abbreviation | EMS |
| Project Type | Full-Stack Human Resource Management Application |
| Architecture | Model–View–Controller (MVC) |
| Programming Language | C# |
| Frontend | HTML5, CSS3, JavaScript, Razor Views |
| Backend | ASP.NET Core MVC |
| ORM | Entity Framework Core |
| Database | MySQL |
| Database Administration | MySQL Workbench |
| Development Environment | JetBrains Rider |
| Dependency Management | NuGet |
| Version Control | Git and GitHub |
| Application Platform | Web Application |
| Academic Subject | Object-Oriented Programming II |
| Field of Study | Software Engineering |

## Project Objectives

The main objectives of the Employee Management System are:

- Digitalize traditional human resource management processes.
- Centralize employee and organizational information.
- Simplify employee administration and record management.
- Improve workforce attendance monitoring.
- Organize employee leave and payroll information.
- Support recruitment and employee performance management.
- Reduce manual administrative work.
- Improve communication between administrators and staff.
- Provide organized workforce reports and information.
- Demonstrate practical object-oriented programming principles.
- Develop a maintainable and extensible software architecture.

## Key Features

### Administrator Features

- Administrator authentication.
- Centralized management dashboard.
- Employee record management.
- Employee profile management.
- Department management.
- Designation management.
- Attendance monitoring.
- Leave management.
- Payroll management.
- Recruitment and job management.
- Employee performance management.
- Employee review management.
- Organizational policy management.
- Staff account administration.
- Staff access configuration.
- Staff password management.
- Notifications and announcements.
- Workforce reports.
- Administrator profile management.

### Staff Features

- Staff account registration.
- Staff authentication.
- Personal profile management.
- Access to authorized system features.
- Account password recovery.
- Staff notifications.
- Organizational announcements.
- Access to applicable company policies.

### System Features

- Centralized MySQL database.
- MVC application architecture.
- Entity Framework Core integration.
- Administrator and staff account separation.
- Database initialization scripts.
- Sample database records.
- Server-side application processing.
- Organized business services.
- Modern web-based user interface.
- Local development and presentation support.

## Feature Breakdown

### Authentication and Account Management

- Administrator login.
- Staff login and registration.
- Forgot password functionality.
- Password recovery workflows.
- Staff invitation management.
- Administrator-controlled staff password management.
- Staff access configuration.
- Personal account management.

### Dashboard and Workforce Overview

- Centralized administrative dashboard.
- Employee information overview.
- Department information.
- Workforce attendance overview.
- Leave and payroll information.
- Organizational reports.
- System announcements and notifications.

### Employee Management

- Create employee records.
- View employee information.
- Update employee records.
- Manage employee profiles.
- Organize employee contact information.
- Manage employee designations.
- Assign employees to departments.
- Maintain employment information.
- Manage employee-related policies.

### Department and Designation Management

- Organize company departments.
- Maintain department information.
- Manage organizational designations.
- Organize employee job positions.
- Maintain workforce organizational structure.

### Attendance Management

- View employee attendance records.
- Monitor workforce attendance.
- Organize employee attendance information.
- Support administrative attendance management.

### Leave Management

- Manage employee leave information.
- Maintain leave records.
- Monitor employee leave activities.
- Support administrative leave management.

### Payroll Management

- Manage employee payroll information.
- Maintain employee salary records.
- Organize payroll-related information.
- Provide centralized access to payroll records.

### Recruitment Management

- Create job openings.
- Manage recruitment information.
- View available job positions.
- Organize recruitment activities.
- Maintain job-related records.

### Performance Management

- Manage employee performance information.
- Review employee performance records.
- Maintain employee evaluation information.
- Support workforce performance monitoring.

### Notifications and Announcements

- System notifications.
- Organizational announcements.
- Staff-related alerts.
- Account-related notifications.
- Centralized announcement services.

### Reports and Administration

- Workforce reports.
- Employee information summaries.
- Department information.
- Attendance information.
- Payroll information.
- Administrator settings.
- Staff access management.

## System Modules

| No. | Module | Description |
|---|---|---|
| 01 | Dashboard | Centralized workforce overview |
| 02 | Employees | Employee record and profile management |
| 03 | Departments | Organizational department management |
| 04 | Designations | Employee positions and job titles |
| 05 | Attendance | Employee attendance monitoring |
| 06 | Leave | Employee leave management |
| 07 | Payroll | Employee salary and payroll information |
| 08 | Recruitment | Job openings and recruitment management |
| 09 | Performance | Employee performance monitoring |
| 10 | Reviews | Employee evaluation management |
| 11 | Policies | Organizational policy management |
| 12 | Reports | Workforce reports and summaries |
| 13 | Notifications | System alerts and announcements |
| 14 | Administration | Administrative account management |
| 15 | Staff Access | Staff account access configuration |
| 16 | Authentication | Login, registration, and password recovery |
| 17 | Profile | Personal account information |
| 18 | Workspace | Centralized application workspace |

## System Architecture

The Employee Management System follows the Model–View–Controller (MVC) architectural pattern.

The application separates user interface presentation, request handling, business logic, and database operations into organized components.

```text
+----------------------------------+
|              Users               |
|                                  |
|      Administrator / Staff       |
+----------------+-----------------+
                 |
                 | HTTP Requests
                 v
+----------------------------------+
|         Presentation Layer       |
|                                  |
| Razor Views                      |
| HTML5 / CSS3                     |
| JavaScript / jQuery              |
+----------------+-----------------+
                 |
                 v
+----------------------------------+
|         Application Layer        |
|                                  |
| ASP.NET Core MVC                 |
| Controllers                      |
| Authentication                   |
| Request Processing               |
+----------------+-----------------+
                 |
                 v
+----------------------------------+
|          Business Layer          |
|                                  |
| Application Services             |
| Employee Management              |
| Staff Access                     |
| Password Recovery                |
| Announcements                    |
+----------------+-----------------+
                 |
                 v
+----------------------------------+
|         Data Access Layer        |
|                                  |
| Entity Framework Core            |
| EmsDbContext                     |
| Entity Models                    |
+----------------+-----------------+
                 |
                 | SQL Operations
                 v
+----------------------------------+
|          MySQL Database          |
|                                  |
| Employees                        |
| Departments                      |
| Attendance                       |
| Leave Records                    |
| Payroll                          |
| Account Information              |
+----------------------------------+
```

### Model–View–Controller Architecture

| Component | Responsibility |
|---|---|
| Model | Represents application entities and data structures |
| View | Displays information through the user interface |
| Controller | Processes user requests and application responses |
| Service | Organizes business logic and application operations |
| DbContext | Manages database access and entity relationships |
| Database | Stores application and organizational information |

## Application Workflow

```text
+-------------------------+
|       User Login        |
+------------+------------+
             |
             v
+-------------------------+
|     Authentication      |
+------------+------------+
             |
             v
+-------------------------+
|       Account Role      |
+------------+------------+
             |
      +------+------+
      |             |
      v             v
+------------+ +------------+
|   Admin    | |   Staff    |
| Workspace  | | Workspace  |
+------+-----+ +------+-----+
       |              |
       v              v
+------------+ +------------+
| Management | | Authorized |
|  Modules   | |  Features  |
+------+-----+ +------+-----+
       |              |
       +------+-------+
              |
              v
+-------------------------+
|    Application Services |
+------------+------------+
             |
             v
+-------------------------+
|      MySQL Database     |
+-------------------------+
```

## Project Structure

The repository is organized into separate directories for controllers, models, services, database resources, views, and frontend assets.

```text
Employee-Management-System/
|
|-- Controllers/
|   |-- EmsController.cs
|   |-- RecruitmentController.cs
|   |-- ToolsController.cs
|   `-- WorkspaceController.cs
|
|-- Data/
|   `-- EmsDbContext.cs
|
|-- Database/
|   |-- Sample/
|   |   |-- 01-create-sample.sql
|   |   `-- Employee_System-Workbench.sql
|   |
|   |-- 01-check-existing.sql
|   |-- 05-employee-profiles.sql
|   |-- engineering-design.svg
|   `-- schema.sql
|
|-- Models/
|   |-- AdminProfile.cs
|   |-- EmployeeProfile.cs
|   |-- Entities.cs
|   |-- ErrorViewModel.cs
|   |-- PresentationJobs.cs
|   `-- WorkspacePage.cs
|
|-- Services/
|   |-- AnnouncementFeed.cs
|   |-- LocalSampleMySql.cs
|   |-- PasswordRecovery.cs
|   |-- PeopleStore.cs
|   |-- StaffAccess.cs
|   `-- StaffRegistration.cs
|
|-- Views/
|   |-- Account/
|   |-- Employees/
|   |-- Home/
|   |-- Recruitment/
|   |-- Shared/
|   |-- Tools/
|   |-- Workspace/
|   |-- _ViewImports.cshtml
|   `-- _ViewStart.cshtml
|
|-- wwwroot/
|   |-- css/
|   |-- js/
|   |-- lib/
|   `-- favicon.ico
|
|-- Presentation/
|   `-- Jobs.json
|
|-- Properties/
|   `-- launchSettings.json
|
|-- .editorconfig
|-- .gitignore
|-- appsettings.json
|-- Employee_System.csproj
|-- Employee_System.sln
|-- NuGet.Config
|-- PRESENTATION.md
|-- Program.cs
|-- Start-Presentation.ps1
`-- README.md
```

## User Roles and Permissions

The Employee Management System provides separate application experiences for administrators and staff.

| Role | Main Responsibilities |
|---|---|
| Administrator | Manage employees, departments, attendance, payroll, leave, recruitment, performance, reports, and staff access |
| Staff | Manage personal account information, receive notifications, and access authorized application features |

### Administrator Workflow

1. Log in to the administrator account.
2. Access the management dashboard.
3. Review workforce information.
4. Manage employee records.
5. Organize departments and designations.
6. Monitor attendance and leave information.
7. Manage payroll records.
8. Manage recruitment activities.
9. Review employee performance.
10. Configure staff accounts and access.
11. Review reports and notifications.
12. Manage administrative settings.

### Staff Workflow

1. Register or log in to a staff account.
2. Access the staff workspace.
3. View authorized application features.
4. Review personal account information.
5. Receive organizational notifications.
6. Review applicable company policies.
7. Manage personal profile information.
8. Request password recovery when necessary.

## Object-Oriented Programming

The project is designed around fundamental Object-Oriented Programming principles.

### Encapsulation

Application data and related operations are organized within classes, models, controllers, and services.

### Abstraction

Application services separate business responsibilities from user interface and database implementation details.

### Inheritance

ASP.NET Core controller and framework class structures support reusable application behavior.

### Polymorphism

Framework abstractions and service-based design provide opportunities for flexible and extensible application behavior.

| Principle | Application |
|---|---|
| Encapsulation | Models and service classes |
| Abstraction | Business services and data access |
| Inheritance | MVC framework class structures |
| Polymorphism | Framework abstractions and extensible behavior |

## Database Architecture

The Employee Management System uses MySQL as its relational database management system.

The database supports the storage and management of organizational information, including:

- Employee records.
- Employee profiles.
- Department information.
- Employment information.
- Attendance records.
- Leave records.
- Payroll information.
- Account information.
- Other application records defined in the database schema.

### Database Resources

| File | Purpose |
|---|---|
| schema.sql | Main database schema |
| 01-check-existing.sql | Existing database verification |
| 05-employee-profiles.sql | Employee profile database operations |
| 01-create-sample.sql | Sample database initialization |
| Employee_System-Workbench.sql | MySQL Workbench database resources |
| engineering-design.svg | Database engineering design |

### Database Engineering Design

![Database Engineering Design](Database/engineering-design.svg)

Refer to the database schema and engineering design for the actual database entities, relationships, primary keys, and foreign keys.

## Security and Authentication

Security is an important consideration in the design of the Employee Management System.

The application includes account management workflows for administrators and staff.

Security-related components include:

- Administrator and staff authentication.
- Staff account registration.
- Staff access management.
- Password recovery services.
- Administrator-controlled password management.
- Application configuration management.
- Server-side request processing.

For secure deployment:

- Keep database credentials private.
- Store sensitive configuration outside the public repository.
- Use strong passwords.
- Review authorization rules for protected operations.
- Use HTTPS in production.
- Protect application encryption keys.
- Avoid storing real employee information in sample database files.
- Review authentication and password storage implementations before production use.

## Technology Stack

### Frontend

| Technology | Purpose |
|---|---|
| HTML5 | Web page structure |
| CSS3 | User interface styling |
| JavaScript | Client-side functionality |
| Razor Views | Dynamic server-rendered interfaces |
| jQuery | Client-side interactions |
| jQuery Validation | Client-side form validation |

### Backend

| Technology | Purpose |
|---|---|
| C# | Primary programming language |
| ASP.NET Core MVC | Web application framework |
| .NET | Application development platform |
| Entity Framework Core | Object-relational mapping |
| NuGet | Dependency management |

### Database

| Technology | Purpose |
|---|---|
| MySQL | Relational database management |
| MySQL Workbench | Database administration |
| SQL | Database queries and operations |

### Development Tools

| Tool | Purpose |
|---|---|
| JetBrains Rider | Primary development environment |
| Git | Source code version control |
| GitHub | Repository hosting and collaboration |
| PowerShell | Local development commands |
| Web Browser | Application access and testing |

## Screenshots

Application screenshots can be added to demonstrate the system interface and major workflows.

### Administrator Application

Recommended screenshots:

- Administrator login.
- Management dashboard.
- Employee management.
- Employee profile details.
- Department management.
- Attendance management.
- Leave management.
- Payroll management.
- Recruitment management.
- Performance management.
- Reports.
- Administrator settings.

### Staff Application

Recommended screenshots:

- Staff login.
- Staff registration.
- Staff workspace.
- Personal profile.
- Notifications.
- Password recovery.

## Getting Started

Follow the instructions below to configure and run the Employee Management System locally.

### Prerequisites

Install the following software before starting:

- Git
- .NET SDK compatible with the project
- JetBrains Rider
- MySQL Server
- MySQL Workbench
- Modern web browser

Verify the required installations:

```bash
git --version
dotnet --version
mysql --version
```

The required .NET version can be found in:

```text
Employee_System.csproj
```

### Clone the Repository

```bash
git clone https://github.com/lay667-coder/Employee-Management-System.git
```

Navigate to the project directory:

```bash
cd Employee-Management-System
```

### Open the Project

1. Launch JetBrains Rider.
2. Select Open.
3. Navigate to the cloned repository.
4. Open the solution file:

```text
Employee_System.sln
```

5. Allow Rider to restore the project dependencies.

## Environment Configuration

The application requires database connection settings to communicate with the MySQL server.

The main application configuration file is located at:

```text
appsettings.json
```

Development-specific configuration may be created locally using:

```text
appsettings.Development.json
```

### Database Connection

Example MySQL connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=employee_management_system;User=root;Password=YOUR_PASSWORD;"
  }
}
```

Replace the example values with your local MySQL configuration.

Confirm the connection string name and database name against the actual configuration in `Program.cs` and the database scripts.

Do not commit real database credentials to GitHub.

### Local Secret Configuration

ASP.NET Core User Secrets can be used to keep development credentials outside the repository.

```bash
dotnet user-secrets init
```

Example:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_CONNECTION_STRING"
```

Use the connection string key supported by the application.

## Database Setup

### Option 1: MySQL Workbench

1. Open MySQL Workbench.
2. Connect to your local MySQL server.
3. Open the database directory.
4. Review the main schema:

```text
Database/schema.sql
```

5. Execute the required database initialization statements.
6. Review and execute additional database scripts when necessary.
7. Import sample records if required.
8. Confirm that the required database tables have been created.
9. Configure the application database connection.

### Option 2: MySQL Command Line

From Windows PowerShell, open the MySQL client:

```powershell
mysql -u root -p
```

Execute the database schema from the MySQL client:

```sql
SOURCE Database/schema.sql;
```

Review the database script requirements before importing additional sample records.

### Sample Database

Sample database resources are located in:

```text
Database/Sample/
```

These resources support local development and academic presentation.

Use sample data rather than real employee information when sharing or demonstrating the project.

## Running the Application

### 1. Restore Dependencies

```bash
dotnet restore
```

### 2. Build the Application

```bash
dotnet build
```

### 3. Start the Application

```bash
dotnet run
```

Alternatively, run the project directly from JetBrains Rider using the configured run profile.

### 4. Open the Application

Open the local application URL displayed in the terminal.

The application port depends on the configuration in:

```text
Properties/launchSettings.json
```

### 5. Verify Database Connectivity

After starting the application:

- Confirm that the application loads successfully.
- Verify the MySQL connection.
- Check that employee records are displayed.
- Verify administrator and staff authentication.
- Review the main application modules.

## Presentation Mode

The repository includes resources for local academic presentations.

```text
PRESENTATION.md
Start-Presentation.ps1
Presentation/Jobs.json
```

Refer to `PRESENTATION.md` for the presentation-specific configuration and instructions.

Review the PowerShell script before executing it.

## Testing

Testing should cover the application interface, authentication, database connectivity, and major workforce management workflows.

### Build Verification

```bash
dotnet build
```

### Manual Testing

| No. | Test Scenario |
|---|---|
| 01 | Administrator authentication |
| 02 | Staff authentication |
| 03 | Staff account registration |
| 04 | Password recovery |
| 05 | Employee record creation |
| 06 | Employee information updates |
| 07 | Employee profile display |
| 08 | Department management |
| 09 | Designation management |
| 10 | Attendance information |
| 11 | Leave information |
| 12 | Payroll information |
| 13 | Recruitment management |
| 14 | Employee performance information |
| 15 | Notifications and announcements |
| 16 | Staff access management |
| 17 | Administrator profile management |
| 18 | Database connectivity |
| 19 | Navigation and interface consistency |
| 20 | Input validation |

### Database Testing

Important database operations to verify include:

- Database connectivity.
- Employee record insertion.
- Employee record updates.
- Data retrieval.
- Database relationships.
- Required field validation.
- Data consistency.

## Deployment

The Employee Management System is configured for local development and academic presentation.

For future production deployment, the application can be published using the .NET publishing tools.

```bash
dotnet publish -c Release -o publish
```

A production environment requires:

- Compatible .NET hosting environment.
- MySQL database server.
- Secure environment configuration.
- HTTPS configuration.
- Protected application encryption keys.
- Database backup procedures.
- Application monitoring.

Potential hosting platforms include:

- Microsoft Azure
- Windows Server with IIS
- Linux-based cloud servers
- Railway
- Docker-compatible hosting services

Production hosting requires additional configuration and verification.

## Troubleshooting

| Issue | Possible Solution |
|---|---|
| Application fails to build | Restore NuGet dependencies and verify the .NET SDK |
| MySQL connection fails | Check database credentials, hostname, port, and server status |
| Database tables are missing | Review and execute the database initialization scripts |
| Application port is unavailable | Review the launch settings and select an available port |
| Employee records are missing | Verify database initialization and sample records |
| Authentication fails | Review account records and authentication configuration |
| Git author identity unknown | Configure Git username and email |
| Git push fails | Verify the local commit, remote URL, and GitHub authentication |

## Advantages of the Project

- Centralizes workforce management operations.
- Combines administrative and staff workflows.
- Organizes employee and organizational information.
- Reduces manual administrative processes.
- Provides an integrated human resource management environment.
- Uses a centralized relational database.
- Separates application responsibilities through MVC architecture.
- Demonstrates practical object-oriented programming concepts.
- Supports database initialization and sample records.
- Provides a foundation for future enterprise-level development.

## Current Limitations

The project is primarily intended for academic development and demonstration.

The following areas require verification or additional implementation before production use:

- Production security configuration.
- Comprehensive automated testing.
- External email service integration.
- Advanced payroll automation.
- Large-scale workforce performance testing.
- Production database backup and recovery.
- Cloud deployment configuration.
- Compliance with applicable employee data protection requirements.

## Future Improvements

Potential improvements for future development include:

- Mobile application integration.
- Khmer and English language support.
- Biometric attendance integration.
- QR-based employee attendance.
- Automated payroll calculations.
- Digital employee identification cards.
- Advanced workforce analytics.
- PDF, Excel, and CSV reporting.
- Email and SMS notifications.
- Employee self-service portal enhancements.
- Multi-branch organization management.
- Advanced role and permission management.
- Recruitment workflow automation.
- Cloud database integration.
- Automated database backups.
- Comprehensive automated testing.
- Improved accessibility and responsive design.

## Version Control

The project uses Git and GitHub for source code management and development collaboration.

### Check Project Status

```bash
git status
```

### Commit Project Changes

```bash
git add .
git commit -m "Update Employee Management System"
```

### Push Changes

```bash
git push origin main
```

### Pull Latest Changes

```bash
git pull origin main
```

### Recommended Commit Conventions

| Prefix | Purpose |
|---|---|
| feat | Introduce a new feature |
| fix | Resolve an application issue |
| docs | Update project documentation |
| style | Update interface or code formatting |
| refactor | Improve existing code structure |
| test | Add or update tests |
| chore | Maintain project configuration |

## Project Status

The Employee Management System is an academic software engineering project developed to demonstrate practical full-stack web application development, object-oriented programming, relational database management, and workforce administration.

The project combines ASP.NET Core MVC, C#, Entity Framework Core, and MySQL within an organized application architecture.

Additional testing, security verification, and deployment configuration are required before the system can be considered a fully production-ready enterprise human resource management platform.

## Academic Information

| Item | Description |
|---|---|
| Project Title | Employee Management System |
| Subject | Object-Oriented Programming II |
| Major | Software Engineering |
| Project Category | Human Resource Management System |
| Development Approach | Object-Oriented Programming |
| Software Architecture | Model–View–Controller |
| Database Management | MySQL |
| Development Environment | JetBrains Rider |

## Contributors

<p>
  <a href="https://github.com/lay667-coder/Employee-Management-System/graphs/contributors">
    <img src="https://contrib.rocks/image?repo=lay667-coder/Employee-Management-System" />
  </a>
</p>

View all [Contributors](https://github.com/lay667-coder/Employee-Management-System/graphs/contributors).

## Repository Information

| Resource | Link |
|---|---|
| Source Code | [GitHub Repository](https://github.com/lay667-coder/Employee-Management-System) |
| Issues | [GitHub Issues](https://github.com/lay667-coder/Employee-Management-System/issues) |
| Contributors | [Project Contributors](https://github.com/lay667-coder/Employee-Management-System/graphs/contributors) |
| Releases | [Project Releases](https://github.com/lay667-coder/Employee-Management-System/releases) |
| Commit History | [Project Commits](https://github.com/lay667-coder/Employee-Management-System/commits/main/) |

## License

This project was developed for academic and educational purposes.

If the repository includes a LICENSE file, refer to that file for the applicable license terms.

Public repository visibility does not automatically grant permission to redistribute or commercially use the source code.

## Author

Developed as a Software Engineering academic project.

GitHub Profile:

https://github.com/lay667-coder

GitHub Repository:

https://github.com/lay667-coder/Employee-Management-System

## Acknowledgements

This project demonstrates the practical application of software engineering, object-oriented programming, web development, database design, and human resource management concepts.

Special appreciation is extended to the instructors, project contributors, and open-source communities that support software development and technical education.

---

<p align="center">
  <strong>Employee Management System – Simplifying Workforce Management Through Technology.</strong>
</p>

<p align="center">
  Designed for Efficiency · Built for Scalability · Developed with Purpose
</p>
