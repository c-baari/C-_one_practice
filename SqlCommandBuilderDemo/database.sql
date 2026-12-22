-- Run this in SQL Server Management Studio (SSMS) BEFORE starting the app
CREATE DATABASE ContactDB
GO
USE ContactDB
GO
CREATE TABLE contact(
    [ID]     INT PRIMARY KEY,      -- primary key is REQUIRED by SqlCommandBuilder
    [NAME]   VARCHAR(100),
    [MOBILE] VARCHAR(100))
GO

-- Optional sample data
INSERT INTO contact VALUES (1, 'Ahmed', '0612345678')
INSERT INTO contact VALUES (2, 'Ali',   '0623456789')
INSERT INTO contact VALUES (3, 'Hassan','0634567890')
GO
