-- Run against your local SQL Server. Existing records are retained.
IF DB_ID(N'FinancialCrmDb') IS NULL CREATE DATABASE FinancialCrmDb;
GO
USE FinancialCrmDb;
GO
IF OBJECT_ID(N'dbo.Banks',N'U') IS NULL
BEGIN
 CREATE TABLE dbo.Banks (BankId int IDENTITY PRIMARY KEY, BankAccountNumber nvarchar(50) NULL, BankTitle nvarchar(50) NOT NULL UNIQUE, BankBalance decimal(18,2) NOT NULL DEFAULT(0) CHECK(BankBalance>=0));
 INSERT dbo.Banks(BankTitle) VALUES(N'Ziraat Bankası'),(N'Albaraka Bankası'),(N'İş Bankası');
END;
IF OBJECT_ID(N'dbo.Categories',N'U') IS NULL
BEGIN
 CREATE TABLE dbo.Categories (CategoryId int IDENTITY PRIMARY KEY, CategoryName nvarchar(50) NOT NULL UNIQUE);
 INSERT dbo.Categories(CategoryName) VALUES(N'Food'),(N'Transport'),(N'Other');
END;
IF OBJECT_ID(N'dbo.Bills',N'U') IS NULL
 CREATE TABLE dbo.Bills(BillId int IDENTITY PRIMARY KEY,BillTitle nvarchar(50) NOT NULL,BillAmount decimal(18,2) NOT NULL CHECK(BillAmount>0),BillPeriod nvarchar(50) NOT NULL);
IF OBJECT_ID(N'dbo.BankProcesses',N'U') IS NULL
 CREATE TABLE dbo.BankProcesses(BankProcessId int IDENTITY PRIMARY KEY,Description nvarchar(50) NOT NULL,ProcessDate date NOT NULL,ProcessType nvarchar(50) NOT NULL CHECK(ProcessType IN (N'Gelen Havale',N'Giden Havale',N'Yatırma',N'Çekme')),Amount decimal(18,2) NOT NULL CHECK(Amount>0),BankId int NOT NULL REFERENCES dbo.Banks(BankId));
IF OBJECT_ID(N'dbo.Spendings',N'U') IS NULL
 CREATE TABLE dbo.Spendings(SpendingId int IDENTITY PRIMARY KEY,SpendingTitle nvarchar(50) NOT NULL,SpendingAmount decimal(18,2) NOT NULL CHECK(SpendingAmount>0),SpendingDate date NOT NULL,CategoryId int NOT NULL REFERENCES dbo.Categories(CategoryId));
IF OBJECT_ID(N'dbo.Users',N'U') IS NULL
 CREATE TABLE dbo.Users(UserId int IDENTITY PRIMARY KEY,UserName nvarchar(50) NOT NULL UNIQUE,Password nvarchar(200) NOT NULL);
-- Retained because the original EF database-first model maps this unused table.
IF OBJECT_ID(N'dbo.sysdiagrams',N'U') IS NULL
 CREATE TABLE dbo.sysdiagrams(name nvarchar(128) NOT NULL,principal_id int NOT NULL,diagram_id int IDENTITY PRIMARY KEY,version int NULL,definition varbinary(max) NULL);
GO
-- Widen the original password field without deleting data.
IF COL_LENGTH(N'dbo.Users',N'Password') < 400
 ALTER TABLE dbo.Users ALTER COLUMN Password nvarchar(200) NULL;
GO
