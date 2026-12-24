# Employee_System
Open Employee_System.sln in JetBrains Rider, choose the http run profile, and visit http://localhost:5051.
This separate copy retains the SmartHR-style Northstar UI and ASP.NET Core backend.

## MySQL and Workbench
The Development profile uses the same local .NET User Secrets ID as the original project. Database passwords are not stored in this folder. Start MySQL locally before signing in. Connect Workbench to the same MySQL server/schema as the app; Workbench is a database client, not the server.
Both project copies intentionally use the same database. Website and Workbench changes to that schema are shared. No data was reimported. The Database folder holds reference/check scripts only. Do not run schema creation scripts against the existing database.