USE employee_management_system;

CREATE TABLE IF NOT EXISTS `Employees` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Name` VARCHAR(80) NOT NULL,
  `Email` VARCHAR(254) NOT NULL,
  `Phone` VARCHAR(50) NOT NULL DEFAULT '',
  `Department` VARCHAR(100) NOT NULL DEFAULT 'People',
  `Position` VARCHAR(120) NOT NULL DEFAULT '',
  `Salary` DECIMAL(12,2) NOT NULL DEFAULT 0,
  `HireDate` DATE NOT NULL,
  `Status` VARCHAR(30) NOT NULL DEFAULT 'Active',
  PRIMARY KEY (`Id`),
  UNIQUE KEY `IX_Employees_Email` (`Email`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE IF NOT EXISTS `LeaveRequests` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `EmployeeId` INT NOT NULL,
  `EmployeeName` VARCHAR(120) NOT NULL,
  `Type` VARCHAR(60) NOT NULL DEFAULT 'Annual',
  `From` DATE NOT NULL,
  `To` DATE NOT NULL,
  `Reason` VARCHAR(500) NOT NULL DEFAULT '',
  `Status` VARCHAR(30) NOT NULL DEFAULT 'Pending',
  PRIMARY KEY (`Id`),
  KEY `IX_LeaveRequests_EmployeeId` (`EmployeeId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE IF NOT EXISTS `AttendanceRecords` (
  `EmployeeId` INT NOT NULL,
  `EmployeeName` VARCHAR(120) NOT NULL,
  `Date` DATE NOT NULL,
  `CheckIn` TIME NULL,
  `CheckOut` TIME NULL,
  PRIMARY KEY (`EmployeeId`, `Date`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE IF NOT EXISTS `PayrollRecords` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `EmployeeId` INT NOT NULL,
  `EmployeeName` VARCHAR(120) NOT NULL,
  `Month` VARCHAR(40) NOT NULL,
  `Basic` DECIMAL(12,2) NOT NULL DEFAULT 0,
  `Allowance` DECIMAL(12,2) NOT NULL DEFAULT 0,
  `Deduction` DECIMAL(12,2) NOT NULL DEFAULT 0,
  PRIMARY KEY (`Id`),
  KEY `IX_PayrollRecords_EmployeeId` (`EmployeeId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;



SELECT * FROM Employees;

SELECT * FROM LeaveRequests;

SELECT * FROM AttendanceRecords;

SELECT * FROM PayrollRecords;