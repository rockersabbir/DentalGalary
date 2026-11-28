IF OBJECT_ID('dbo.Branches', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Branches (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name NVARCHAR(200) NOT NULL,
        Address NVARCHAR(500) NULL,
        Phone NVARCHAR(50) NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Branches_IsActive DEFAULT(1),
        Status TINYINT NULL,
        CreatedAt DATETIME NULL,
        UpdatedAt DATETIME NULL,
        CreatedBy INT NULL,
        UpdatedBy INT NULL,
        IsDeleted BIT NOT NULL CONSTRAINT DF_Branches_IsDeleted DEFAULT(0)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Branches WHERE IsDeleted = 0)
BEGIN
    INSERT INTO dbo.Branches (Name, Address, Phone, IsActive, Status, CreatedAt, IsDeleted)
    VALUES (N'Main Clinic', NULL, NULL, 1, 1, GETDATE(), 0);
END
GO

IF COL_LENGTH('dbo.Users', 'BranchId') IS NULL
BEGIN
    ALTER TABLE dbo.Users ADD BranchId INT NULL;
    ALTER TABLE dbo.Users ADD CONSTRAINT FK_Users_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches(Id);
END
GO

IF COL_LENGTH('dbo.Patients', 'BranchId') IS NULL
BEGIN
    ALTER TABLE dbo.Patients ADD BranchId INT NULL;
    ALTER TABLE dbo.Patients ADD CONSTRAINT FK_Patients_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches(Id);
END
GO

IF COL_LENGTH('dbo.DentalPatientOperations', 'BranchId') IS NULL
BEGIN
    ALTER TABLE dbo.DentalPatientOperations ADD BranchId INT NULL;
    ALTER TABLE dbo.DentalPatientOperations ADD CONSTRAINT FK_DentalPatientOperations_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches(Id);
END
GO

DECLARE @defaultBranchId INT;
SELECT TOP 1 @defaultBranchId = Id FROM dbo.Branches WHERE IsDeleted = 0 ORDER BY Id;

UPDATE dbo.Users SET BranchId = @defaultBranchId WHERE BranchId IS NULL;
UPDATE dbo.Patients SET BranchId = @defaultBranchId WHERE BranchId IS NULL;
UPDATE dbo.DentalPatientOperations SET BranchId = @defaultBranchId WHERE BranchId IS NULL;
GO
