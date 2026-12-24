# Customer presentation

In Rider, run the default **http** profile and open **http://localhost:5051/Employees**. It uses the isolated local MySQL instance at **127.0.0.1:33307**, schema `employee_system_sample`. The ten employee records and their linked payroll, attendance, and leave records are fictional. They are not mixed into the regular database.

The http profile starts the isolated sample database automatically after Windows restarts. If you need to start the database manually, run `& .\Start-Presentation.ps1 -DatabaseOnly` in Rider Terminal, then run **http**. Alternatively, choose **Regular data** in Rider to use the original MySQL database, with the same website port **5051**. Stop the running profile before switching. The **https** profile also uses the regular database.


Sign-in passwords are in the local file **%LOCALAPPDATA%\Employee_System_Sample\sample-logins.txt**. These sign-ins are for the local presentation only. Never reuse these predictable sample passwords for real employee accounts. On the login page choose the matching account type.

| Account | What it shows |
| --- | --- |
| Admin / `admin` | Dashboard, employees, salary, payroll, permissions, and reports |
| Staff / `dara` | Own profile, attendance, leave, and announcements |
| Staff / `lina` | Own profile, leave, and announcements |
| Staff / `maly` | Own profile and own payslips |

Use separate browser profiles or a private window to compare Admin and Staff side by side. Existing performance reviews are also limited to the signed-in employee. Staff cannot open Admin salary or reports, regardless of their permissions.

All names, payroll, leave and attendance records in the presentation are fictional. Planned modules are hidden in this profile, not shown as working features.

## Staff password setup

As Admin, fill in **Username**, **Password**, and **Confirm Password** on Add Employee. Once saved, active employees can sign in immediately as **Staff**. If they later need to set a new password, open their Details page, select **Create password setup link**, and give the link privately to that employee. It expires in 24 hours and stops working after the password is set. The employee chooses a password of at least 12 characters, then signs in as **Staff** with their assigned username or work email. To test both roles on one laptop, open the Staff link in a private browser window. Localhost links cannot be opened from another computer.
