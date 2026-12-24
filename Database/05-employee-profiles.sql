-- Run against the existing employee_management_system schema. No records are replaced.
CREATE TABLE IF NOT EXISTS EmployeeProfiles (
    EmployeeId INT NOT NULL PRIMARY KEY,
    FirstName VARCHAR(80) NOT NULL,
    LastName VARCHAR(80) NOT NULL,
    EmployeeCode VARCHAR(24) NOT NULL UNIQUE,
    Username VARCHAR(40) NOT NULL UNIQUE,
    Company VARCHAR(120) NOT NULL,
    About VARCHAR(1500) NOT NULL,
    Photo MEDIUMBLOB NULL,
    PhotoType VARCHAR(24) NULL,
    CONSTRAINT FK_EmployeeProfiles_Employees FOREIGN KEY (EmployeeId) REFERENCES Employees(Id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
