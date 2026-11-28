namespace DG.Repo.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddPrescriptions : DbMigration
    {
        public override void Up()
        {
            Sql(@"
IF OBJECT_ID(N'dbo.MedicineConfigurations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MedicineConfigurations (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name NVARCHAR(200) NOT NULL,
        Strength NVARCHAR(50) NULL,
        DisplayOrder INT NOT NULL CONSTRAINT DF_MedicineConfigurations_DisplayOrder DEFAULT(0),
        IsActive BIT NOT NULL CONSTRAINT DF_MedicineConfigurations_IsActive DEFAULT(1),
        Status TINYINT NULL,
        CreatedAt DATETIME NULL,
        UpdatedAt DATETIME NULL,
        CreatedBy INT NULL,
        UpdatedBy INT NULL,
        IsDeleted BIT NOT NULL CONSTRAINT DF_MedicineConfigurations_IsDeleted DEFAULT(0)
    );
END");
            Sql(@"
IF OBJECT_ID(N'dbo.AdviceConfigurations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AdviceConfigurations (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name NVARCHAR(500) NOT NULL,
        DisplayOrder INT NOT NULL CONSTRAINT DF_AdviceConfigurations_DisplayOrder DEFAULT(0),
        IsActive BIT NOT NULL CONSTRAINT DF_AdviceConfigurations_IsActive DEFAULT(1),
        Status TINYINT NULL,
        CreatedAt DATETIME NULL,
        UpdatedAt DATETIME NULL,
        CreatedBy INT NULL,
        UpdatedBy INT NULL,
        IsDeleted BIT NOT NULL CONSTRAINT DF_AdviceConfigurations_IsDeleted DEFAULT(0)
    );
END");
            Sql(@"
IF OBJECT_ID(N'dbo.Prescriptions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Prescriptions (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        SerialNumber NVARCHAR(50) NOT NULL,
        PatientId INT NOT NULL,
        DentalPatientOperationId INT NULL,
        BranchId INT NULL,
        PrescriptionDate DATETIME NOT NULL,
        Notes NVARCHAR(1000) NULL,
        Status TINYINT NULL,
        CreatedAt DATETIME NULL,
        UpdatedAt DATETIME NULL,
        CreatedBy INT NULL,
        UpdatedBy INT NULL,
        IsDeleted BIT NOT NULL CONSTRAINT DF_Prescriptions_IsDeleted DEFAULT(0),
        CONSTRAINT FK_Prescriptions_Patients FOREIGN KEY (PatientId) REFERENCES dbo.Patients(Id),
        CONSTRAINT FK_Prescriptions_Operations FOREIGN KEY (DentalPatientOperationId) REFERENCES dbo.DentalPatientOperations(Id),
        CONSTRAINT FK_Prescriptions_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches(Id)
    );
END");
            Sql(@"
IF OBJECT_ID(N'dbo.PrescriptionMedicines', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PrescriptionMedicines (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        PrescriptionId INT NOT NULL,
        MedicineConfigurationId INT NOT NULL,
        MedicineNameSnapshot NVARCHAR(200) NULL,
        StrengthSnapshot NVARCHAR(50) NULL,
        Morning DECIMAL(18,2) NOT NULL CONSTRAINT DF_PrescriptionMedicines_Morning DEFAULT(0),
        Noon DECIMAL(18,2) NOT NULL CONSTRAINT DF_PrescriptionMedicines_Noon DEFAULT(0),
        Night DECIMAL(18,2) NOT NULL CONSTRAINT DF_PrescriptionMedicines_Night DEFAULT(0),
        DurationDays INT NOT NULL CONSTRAINT DF_PrescriptionMedicines_DurationDays DEFAULT(0),
        Instruction NVARCHAR(50) NULL,
        DisplayOrder INT NOT NULL CONSTRAINT DF_PrescriptionMedicines_DisplayOrder DEFAULT(0),
        IsDeleted BIT NOT NULL CONSTRAINT DF_PrescriptionMedicines_IsDeleted DEFAULT(0),
        CONSTRAINT FK_PrescriptionMedicines_Prescriptions FOREIGN KEY (PrescriptionId) REFERENCES dbo.Prescriptions(Id) ON DELETE CASCADE,
        CONSTRAINT FK_PrescriptionMedicines_MedicineConfigurations FOREIGN KEY (MedicineConfigurationId) REFERENCES dbo.MedicineConfigurations(Id)
    );
END");
            Sql(@"
IF OBJECT_ID(N'dbo.PrescriptionAdvices', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PrescriptionAdvices (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        PrescriptionId INT NOT NULL,
        AdviceConfigurationId INT NULL,
        AdviceTextSnapshot NVARCHAR(500) NULL,
        DisplayOrder INT NOT NULL CONSTRAINT DF_PrescriptionAdvices_DisplayOrder DEFAULT(0),
        IsDeleted BIT NOT NULL CONSTRAINT DF_PrescriptionAdvices_IsDeleted DEFAULT(0),
        CONSTRAINT FK_PrescriptionAdvices_Prescriptions FOREIGN KEY (PrescriptionId) REFERENCES dbo.Prescriptions(Id) ON DELETE CASCADE,
        CONSTRAINT FK_PrescriptionAdvices_AdviceConfigurations FOREIGN KEY (AdviceConfigurationId) REFERENCES dbo.AdviceConfigurations(Id)
    );
END");
        }

        public override void Down()
        {
            Sql(@"
IF OBJECT_ID(N'dbo.PrescriptionAdvices', N'U') IS NOT NULL DROP TABLE dbo.PrescriptionAdvices;
IF OBJECT_ID(N'dbo.PrescriptionMedicines', N'U') IS NOT NULL DROP TABLE dbo.PrescriptionMedicines;
IF OBJECT_ID(N'dbo.Prescriptions', N'U') IS NOT NULL DROP TABLE dbo.Prescriptions;
IF OBJECT_ID(N'dbo.AdviceConfigurations', N'U') IS NOT NULL DROP TABLE dbo.AdviceConfigurations;
IF OBJECT_ID(N'dbo.MedicineConfigurations', N'U') IS NOT NULL DROP TABLE dbo.MedicineConfigurations;
");
        }
    }
}
