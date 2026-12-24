-- Run once in MySQL Workbench using an administrator connection.
-- This creates a separate database. Do not edit the schema name. Stop on any SQL error.
CREATE DATABASE employee_system_sample CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
USE employee_system_sample;
-- MySQL dump 10.13  Distrib 8.0.46, for Win64 (x86_64)
--
-- Host: localhost    Database: employee_management_system
-- ------------------------------------------------------
-- Server version	8.0.46

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `accesschanges`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `accesschanges` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `EmployeeId` int NOT NULL,
  `Feature` varchar(32) NOT NULL,
  `Enabled` tinyint(1) DEFAULT NULL,
  `AdminId` int NOT NULL,
  `ChangedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `EmployeeId` (`EmployeeId`,`Feature`,`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `attendancerecords`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `attendancerecords` (
  `EmployeeId` int NOT NULL,
  `EmployeeName` varchar(120) NOT NULL,
  `Date` date NOT NULL,
  `CheckIn` time DEFAULT NULL,
  `CheckOut` time DEFAULT NULL,
  PRIMARY KEY (`EmployeeId`,`Date`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `departments`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `departments` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Name` varchar(80) NOT NULL,
  `Manager` longtext NOT NULL,
  `Description` longtext NOT NULL,
  `Archived` tinyint(1) NOT NULL DEFAULT '0',
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `employeeprofiles`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `employeeprofiles` (
  `EmployeeId` int NOT NULL,
  `FirstName` varchar(80) NOT NULL,
  `LastName` varchar(80) NOT NULL,
  `EmployeeCode` varchar(24) NOT NULL,
  `Username` varchar(40) NOT NULL,
  `Company` varchar(120) NOT NULL,
  `About` varchar(1500) NOT NULL,
  `Photo` mediumblob,
  `PhotoType` varchar(24) DEFAULT NULL,
  PRIMARY KEY (`EmployeeId`),
  UNIQUE KEY `EmployeeCode` (`EmployeeCode`),
  UNIQUE KEY `Username` (`Username`),
  CONSTRAINT `FK_EmployeeProfiles_Employees` FOREIGN KEY (`EmployeeId`) REFERENCES `employees` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `employees`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `employees` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Name` varchar(80) NOT NULL,
  `Email` varchar(254) NOT NULL,
  `Phone` varchar(50) NOT NULL DEFAULT '',
  `Department` varchar(100) NOT NULL DEFAULT 'People',
  `Position` varchar(120) NOT NULL DEFAULT '',
  `Salary` decimal(12,2) NOT NULL DEFAULT '0.00',
  `HireDate` date NOT NULL,
  `Status` varchar(30) NOT NULL DEFAULT 'Active',
  `DepartmentId` int DEFAULT NULL,
  `JobRoleId` int DEFAULT NULL,
  `PositionId` int DEFAULT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `IX_Employees_Email` (`Email`),
  KEY `DepartmentId` (`DepartmentId`),
  KEY `JobRoleId` (`JobRoleId`),
  KEY `PositionId` (`PositionId`),
  CONSTRAINT `employees_ibfk_1` FOREIGN KEY (`DepartmentId`) REFERENCES `departments` (`Id`),
  CONSTRAINT `employees_ibfk_2` FOREIGN KEY (`JobRoleId`) REFERENCES `jobroles` (`Id`),
  CONSTRAINT `employees_ibfk_3` FOREIGN KEY (`PositionId`) REFERENCES `positions` (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `jobroles`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `jobroles` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `DepartmentId` int NOT NULL,
  `Name` varchar(100) NOT NULL,
  `Archived` tinyint(1) NOT NULL DEFAULT '0',
  PRIMARY KEY (`Id`),
  UNIQUE KEY `DepartmentId` (`DepartmentId`,`Name`),
  CONSTRAINT `jobroles_ibfk_1` FOREIGN KEY (`DepartmentId`) REFERENCES `departments` (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `leaverequests`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `leaverequests` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `EmployeeId` int NOT NULL,
  `EmployeeName` varchar(120) NOT NULL,
  `Type` varchar(60) NOT NULL DEFAULT 'Annual',
  `From` date NOT NULL,
  `To` date NOT NULL,
  `Reason` varchar(500) NOT NULL DEFAULT '',
  `Status` varchar(30) NOT NULL DEFAULT 'Pending',
  PRIMARY KEY (`Id`),
  KEY `IX_LeaveRequests_EmployeeId` (`EmployeeId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `notifications`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `notifications` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `UserEmail` longtext NOT NULL,
  `Title` longtext NOT NULL,
  `Message` longtext NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `IsRead` tinyint(1) NOT NULL,
  `AccountId` int DEFAULT NULL,
  `Kind` varchar(32) NOT NULL DEFAULT 'General',
  PRIMARY KEY (`Id`),
  KEY `AccountId` (`AccountId`,`IsRead`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `payrollrecords`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `payrollrecords` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `EmployeeId` int NOT NULL,
  `EmployeeName` varchar(120) NOT NULL,
  `Month` varchar(40) NOT NULL,
  `Basic` decimal(12,2) NOT NULL DEFAULT '0.00',
  `Allowance` decimal(12,2) NOT NULL DEFAULT '0.00',
  `Deduction` decimal(12,2) NOT NULL DEFAULT '0.00',
  PRIMARY KEY (`Id`),
  KEY `IX_PayrollRecords_EmployeeId` (`EmployeeId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `performancereviews`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `performancereviews` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `EmployeeId` int NOT NULL,
  `EmployeeName` longtext NOT NULL,
  `Reviewer` longtext NOT NULL,
  `ReviewDate` date NOT NULL,
  `Score` int NOT NULL,
  `Goals` longtext NOT NULL,
  `Feedback` longtext NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `positions`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `positions` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `DepartmentId` int NOT NULL,
  `JobRoleId` int DEFAULT NULL,
  `Name` varchar(120) NOT NULL,
  `Archived` tinyint(1) NOT NULL DEFAULT '0',
  PRIMARY KEY (`Id`),
  UNIQUE KEY `JobRoleId` (`JobRoleId`,`Name`),
  KEY `DepartmentId` (`DepartmentId`),
  CONSTRAINT `positions_ibfk_1` FOREIGN KEY (`DepartmentId`) REFERENCES `departments` (`Id`),
  CONSTRAINT `positions_ibfk_2` FOREIGN KEY (`JobRoleId`) REFERENCES `jobroles` (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `salaryhistory`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `salaryhistory` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `EmployeeId` int NOT NULL,
  `OldAmount` decimal(12,2) DEFAULT NULL,
  `NewAmount` decimal(12,2) NOT NULL,
  `Reason` text NOT NULL,
  `AdminId` int NOT NULL,
  `ChangedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `EmployeeId` (`EmployeeId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `useraccounts`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `useraccounts` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Email` varchar(254) NOT NULL,
  `DisplayName` longtext NOT NULL,
  `Role` longtext NOT NULL,
  `EmployeeId` int DEFAULT NULL,
  `PasswordSalt` varbinary(32) NOT NULL,
  `PasswordHash` varbinary(32) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `IX_UserAccounts_Email` (`Email`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-17 13:51:02
-- This file belongs to the isolated employee_system_sample database.
USE employee_system_sample;
START TRANSACTION;
INSERT INTO departments (Id,Name,Manager,Description,Archived) VALUES
(901,'Information Technology','Dara Sok','Sample: systems and support',0),
(902,'People Operations','Lina Chan','Sample: employee services',0),
(903,'Finance','Maly Heng','Sample: budgeting and payroll',0);
INSERT INTO jobroles (Id,DepartmentId,Name,Archived) VALUES
(911,901,'Engineering',0),(912,902,'Human Resources',0),(913,903,'Accounting',0);
INSERT INTO positions (Id,DepartmentId,JobRoleId,Name,Archived) VALUES
(921,901,911,'IT Support Specialist',0),(922,902,912,'HR Coordinator',0),(923,903,913,'Finance Assistant',0);
INSERT INTO employees (Id,Name,Email,Phone,Department,Position,Salary,HireDate,Status,DepartmentId,JobRoleId,PositionId) VALUES
(931,'Dara Sok','dara.sample@example.invalid','','Information Technology','IT Support Specialist',740.00,DATE_SUB(CURDATE(),INTERVAL 14 DAY),'Active',901,911,921),
(932,'Lina Chan','lina.sample@example.invalid','','People Operations','HR Coordinator',690.00,DATE_SUB(CURDATE(),INTERVAL 40 DAY),'Active',902,912,922),
(933,'Maly Heng','maly.sample@example.invalid','','Finance','Finance Assistant',710.00,DATE_SUB(CURDATE(),INTERVAL 90 DAY),'Active',903,913,923);
INSERT INTO employeeprofiles (EmployeeId,FirstName,LastName,EmployeeCode,Username,Company,About) VALUES
(931,'Dara','Sok','SAMPLE-931','dara.sample','Sample Company','Fictional IT staff account.'),
(932,'Lina','Chan','SAMPLE-932','lina.sample','Sample Company','Fictional HR staff account.'),
(933,'Maly','Heng','SAMPLE-933','maly.sample','Sample Company','Fictional finance staff account.');
INSERT INTO attendancerecords (EmployeeId,EmployeeName,`Date`,CheckIn,CheckOut) VALUES
(931,'Dara Sok',CURDATE(),'08:10:00',NULL),(932,'Lina Chan',CURDATE(),'08:25:00',NULL),
(933,'Maly Heng',DATE_SUB(CURDATE(),INTERVAL 1 DAY),'08:05:00','17:05:00'),
(931,'Dara Sok',DATE_SUB(CURDATE(),INTERVAL 1 DAY),'08:03:00','17:07:00');
INSERT INTO leaverequests (EmployeeId,EmployeeName,Type,`From`,`To`,Reason,Status) VALUES
(931,'Dara Sok','Annual',DATE_ADD(CURDATE(),INTERVAL 4 DAY),DATE_ADD(CURDATE(),INTERVAL 5 DAY),'Sample leave request','Pending'),
(933,'Maly Heng','Annual',CURDATE(),CURDATE(),'Sample approved leave','Approved');
INSERT INTO payrollrecords (EmployeeId,EmployeeName,`Month`,Basic,Allowance,Deduction) VALUES
(931,'Dara Sok',DATE_FORMAT(CURDATE(),'%M %Y'),740.00,35.00,10.00),
(932,'Lina Chan',DATE_FORMAT(CURDATE(),'%M %Y'),690.00,25.00,0.00),
(933,'Maly Heng',DATE_FORMAT(CURDATE(),'%M %Y'),710.00,30.00,5.00);
INSERT INTO performancereviews (EmployeeId,EmployeeName,Reviewer,ReviewDate,Score,Goals,Feedback) VALUES
(931,'Dara Sok','Sample Admin',CURDATE(),4,'Document the help desk onboarding process','Closes requests promptly and keeps clear notes.'),
(932,'Lina Chan','Sample Admin',CURDATE(),5,'Publish an onboarding checklist','Onboarding guides were delivered on time.');
INSERT INTO useraccounts (Id,Email,DisplayName,Role,EmployeeId,PasswordSalt,PasswordHash) VALUES (941,'sample.admin@example.invalid','Sample Admin','Admin',NULL,0x66C4C4A8E799BB58B72143F661F99AF4A140BE49B29BEFE73747081344BA73BC,0xB0F0B636FDB95F397592AC59480AC420E7EDA8A3B1DFB435F7D74B4D7DB42A5C);
INSERT INTO useraccounts (Id,Email,DisplayName,Role,EmployeeId,PasswordSalt,PasswordHash) VALUES (942,'dara.sample@example.invalid','Dara Sok','Staff',931,0x0FE6F68D0014B48FD3F386BF1E68DB1BFB78234B01EBD46B140D0AB53AB85FCD,0x3A8507787C94849EF213036CB911017A02D8468C32DEC5D4393809F41F477C17);
INSERT INTO useraccounts (Id,Email,DisplayName,Role,EmployeeId,PasswordSalt,PasswordHash) VALUES (943,'lina.sample@example.invalid','Lina Chan','Staff',932,0xFE4BD2333B9E44E2F3940D07872F33DF6C26E949FCD6D80C29C558511EB9E5EB,0xDAA9680864BA7057C2406B7BC6FE36D8C688E879492CF4F5CF8F3E58481B8F76);
INSERT INTO useraccounts (Id,Email,DisplayName,Role,EmployeeId,PasswordSalt,PasswordHash) VALUES (944,'maly.sample@example.invalid','Maly Heng','Staff',933,0x4426AB48B0C09ACC3CC118A9ADA00E647EFACA57BC0436BB58D89738EA715A4C,0x78159C79F75782F173F2F0E899E3AFA35A2DE1FEC6CDEA94DB93DB6C2B085FB6);
INSERT INTO salaryhistory (EmployeeId,OldAmount,NewAmount,Reason,AdminId,ChangedAt) VALUES
(931,710.00,740.00,'Fictional pay review',941,UTC_TIMESTAMP());
INSERT INTO accesschanges (EmployeeId,Feature,Enabled,AdminId,ChangedAt) VALUES
(0,'Profile',1,941,UTC_TIMESTAMP()),
(931,'Attendance',1,941,UTC_TIMESTAMP()),(931,'Leave',1,941,UTC_TIMESTAMP()),(931,'Announcements',1,941,UTC_TIMESTAMP()),
(932,'Leave',1,941,UTC_TIMESTAMP()),(932,'Announcements',1,941,UTC_TIMESTAMP()),
(933,'Payslips',1,941,UTC_TIMESTAMP());
INSERT INTO notifications (UserEmail,Title,Message,CreatedAt,IsRead,AccountId,Kind) VALUES
('sample.admin@example.invalid','Sample leave request','An IT staff member has a pending leave request.',UTC_TIMESTAMP(),0,941,'General'),
('dara.sample@example.invalid','Welcome to the sample workspace','Your IT schedule is available under My Attendance.',UTC_TIMESTAMP(),0,942,'Announcements'),
('lina.sample@example.invalid','Onboarding checklist','A sample announcement for People Operations.',UTC_TIMESTAMP(),0,943,'Announcements'),
('maly.sample@example.invalid','Payslip available','A fictional pay statement is ready.',UTC_TIMESTAMP(),0,944,'Payslips');
-- Account rows injected below by the package builder before commit.

COMMIT;
GRANT SELECT, INSERT, UPDATE, DELETE ON employee_system_sample.* TO 'ems_app'@'localhost';