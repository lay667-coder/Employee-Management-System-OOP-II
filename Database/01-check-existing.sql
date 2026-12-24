-- Read only. Run these statements first.
USE employee_management_system;
SELECT DATABASE() AS schema_name, @@server_uuid AS server_id, @@port AS server_port, VERSION() AS mysql_version;
SHOW TABLES;
SELECT TABLE_NAME, COLUMN_NAME, REFERENCED_TABLE_NAME, REFERENCED_COLUMN_NAME
FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE
WHERE TABLE_SCHEMA = DATABASE() AND REFERENCED_TABLE_NAME IS NOT NULL
ORDER BY TABLE_NAME, ORDINAL_POSITION;

-- Run the rest only if the expected four tables exist.
SELECT 'LeaveRequests' AS child_table, COUNT(*) AS missing_employee_rows FROM LeaveRequests c LEFT JOIN Employees e ON e.Id = c.EmployeeId WHERE e.Id IS NULL
UNION ALL
SELECT 'AttendanceRecords' AS child_table, COUNT(*) AS missing_employee_rows FROM AttendanceRecords c LEFT JOIN Employees e ON e.Id = c.EmployeeId WHERE e.Id IS NULL
UNION ALL
SELECT 'PayrollRecords' AS child_table, COUNT(*) AS missing_employee_rows FROM PayrollRecords c LEFT JOIN Employees e ON e.Id = c.EmployeeId WHERE e.Id IS NULL;
SELECT Id, Name, Department, Position, Status FROM Employees WHERE Department = 'IT' ORDER BY Name, Id;
