namespace DG.Repo.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddBranchesAndExpenses : DbMigration
    {
        public override void Up()
        {
            Sql(@"
IF OBJECT_ID(N'dbo.Branches', N'U') IS NULL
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
END");

            Sql(@"
IF COL_LENGTH('dbo.Users', 'BranchId') IS NULL
    ALTER TABLE dbo.Users ADD BranchId INT NULL;");
            Sql(@"
IF COL_LENGTH('dbo.Patients', 'BranchId') IS NULL
    ALTER TABLE dbo.Patients ADD BranchId INT NULL;");
            Sql(@"
IF COL_LENGTH('dbo.DentalPatientOperations', 'BranchId') IS NULL
    ALTER TABLE dbo.DentalPatientOperations ADD BranchId INT NULL;");

            Sql(@"
IF OBJECT_ID(N'dbo.FK_Branches_CreatedBy', N'F') IS NULL AND COL_LENGTH('dbo.Branches', 'CreatedBy') IS NOT NULL
    ALTER TABLE dbo.Branches ADD CONSTRAINT FK_Branches_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(Id);");
            Sql(@"
IF OBJECT_ID(N'dbo.FK_Branches_UpdatedBy', N'F') IS NULL AND COL_LENGTH('dbo.Branches', 'UpdatedBy') IS NOT NULL
    ALTER TABLE dbo.Branches ADD CONSTRAINT FK_Branches_UpdatedBy FOREIGN KEY (UpdatedBy) REFERENCES dbo.Users(Id);");
            Sql(@"
IF OBJECT_ID(N'dbo.FK_Users_Branches', N'F') IS NULL AND COL_LENGTH('dbo.Users', 'BranchId') IS NOT NULL
    ALTER TABLE dbo.Users ADD CONSTRAINT FK_Users_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches(Id);");
            Sql(@"
IF OBJECT_ID(N'dbo.FK_Patients_Branches', N'F') IS NULL AND COL_LENGTH('dbo.Patients', 'BranchId') IS NOT NULL
    ALTER TABLE dbo.Patients ADD CONSTRAINT FK_Patients_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches(Id);");
            Sql(@"
IF OBJECT_ID(N'dbo.FK_DentalPatientOperations_Branches', N'F') IS NULL AND COL_LENGTH('dbo.DentalPatientOperations', 'BranchId') IS NOT NULL
    ALTER TABLE dbo.DentalPatientOperations ADD CONSTRAINT FK_DentalPatientOperations_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches(Id);");

            Sql(@"
IF OBJECT_ID(N'dbo.ExpenseCategories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ExpenseCategories (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name NVARCHAR(200) NOT NULL,
        DisplayOrder INT NOT NULL CONSTRAINT DF_ExpenseCategories_DisplayOrder DEFAULT(0),
        IsActive BIT NOT NULL CONSTRAINT DF_ExpenseCategories_IsActive DEFAULT(1),
        Status TINYINT NULL,
        CreatedAt DATETIME NULL,
        UpdatedAt DATETIME NULL,
        CreatedBy INT NULL,
        UpdatedBy INT NULL,
        IsDeleted BIT NOT NULL CONSTRAINT DF_ExpenseCategories_IsDeleted DEFAULT(0)
    );
END");
            Sql(@"
IF OBJECT_ID(N'dbo.FK_ExpenseCategories_CreatedBy', N'F') IS NULL AND OBJECT_ID(N'dbo.ExpenseCategories', N'U') IS NOT NULL
    ALTER TABLE dbo.ExpenseCategories ADD CONSTRAINT FK_ExpenseCategories_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(Id);");
            Sql(@"
IF OBJECT_ID(N'dbo.FK_ExpenseCategories_UpdatedBy', N'F') IS NULL AND OBJECT_ID(N'dbo.ExpenseCategories', N'U') IS NOT NULL
    ALTER TABLE dbo.ExpenseCategories ADD CONSTRAINT FK_ExpenseCategories_UpdatedBy FOREIGN KEY (UpdatedBy) REFERENCES dbo.Users(Id);");

            Sql(@"
IF OBJECT_ID(N'dbo.Expenses', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Expenses (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        ExpenseCategoryId INT NOT NULL,
        BranchId INT NULL,
        ExpenseDate DATETIME NOT NULL,
        Amount DECIMAL(18,2) NOT NULL CONSTRAINT DF_Expenses_Amount DEFAULT(0),
        Remarks NVARCHAR(500) NULL,
        Status TINYINT NULL,
        CreatedAt DATETIME NULL,
        UpdatedAt DATETIME NULL,
        CreatedBy INT NULL,
        UpdatedBy INT NULL,
        IsDeleted BIT NOT NULL CONSTRAINT DF_Expenses_IsDeleted DEFAULT(0)
    );
END");
            Sql(@"
IF OBJECT_ID(N'dbo.FK_Expenses_ExpenseCategories', N'F') IS NULL AND OBJECT_ID(N'dbo.Expenses', N'U') IS NOT NULL
    ALTER TABLE dbo.Expenses ADD CONSTRAINT FK_Expenses_ExpenseCategories FOREIGN KEY (ExpenseCategoryId) REFERENCES dbo.ExpenseCategories(Id);");
            Sql(@"
IF OBJECT_ID(N'dbo.FK_Expenses_Branches', N'F') IS NULL AND OBJECT_ID(N'dbo.Expenses', N'U') IS NOT NULL
    ALTER TABLE dbo.Expenses ADD CONSTRAINT FK_Expenses_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches(Id);");
            Sql(@"
IF OBJECT_ID(N'dbo.FK_Expenses_CreatedBy', N'F') IS NULL AND OBJECT_ID(N'dbo.Expenses', N'U') IS NOT NULL
    ALTER TABLE dbo.Expenses ADD CONSTRAINT FK_Expenses_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(Id);");
            Sql(@"
IF OBJECT_ID(N'dbo.FK_Expenses_UpdatedBy', N'F') IS NULL AND OBJECT_ID(N'dbo.Expenses', N'U') IS NOT NULL
    ALTER TABLE dbo.Expenses ADD CONSTRAINT FK_Expenses_UpdatedBy FOREIGN KEY (UpdatedBy) REFERENCES dbo.Users(Id);");
        }

        public override void Down()
        {
            Sql(@"
IF OBJECT_ID(N'dbo.FK_Expenses_UpdatedBy', N'F') IS NOT NULL ALTER TABLE dbo.Expenses DROP CONSTRAINT FK_Expenses_UpdatedBy;
IF OBJECT_ID(N'dbo.FK_Expenses_CreatedBy', N'F') IS NOT NULL ALTER TABLE dbo.Expenses DROP CONSTRAINT FK_Expenses_CreatedBy;
IF OBJECT_ID(N'dbo.FK_Expenses_Branches', N'F') IS NOT NULL ALTER TABLE dbo.Expenses DROP CONSTRAINT FK_Expenses_Branches;
IF OBJECT_ID(N'dbo.FK_Expenses_ExpenseCategories', N'F') IS NOT NULL ALTER TABLE dbo.Expenses DROP CONSTRAINT FK_Expenses_ExpenseCategories;
IF OBJECT_ID(N'dbo.Expenses', N'U') IS NOT NULL DROP TABLE dbo.Expenses;
IF OBJECT_ID(N'dbo.FK_ExpenseCategories_UpdatedBy', N'F') IS NOT NULL ALTER TABLE dbo.ExpenseCategories DROP CONSTRAINT FK_ExpenseCategories_UpdatedBy;
IF OBJECT_ID(N'dbo.FK_ExpenseCategories_CreatedBy', N'F') IS NOT NULL ALTER TABLE dbo.ExpenseCategories DROP CONSTRAINT FK_ExpenseCategories_CreatedBy;
IF OBJECT_ID(N'dbo.ExpenseCategories', N'U') IS NOT NULL DROP TABLE dbo.ExpenseCategories;
IF OBJECT_ID(N'dbo.FK_DentalPatientOperations_Branches', N'F') IS NOT NULL ALTER TABLE dbo.DentalPatientOperations DROP CONSTRAINT FK_DentalPatientOperations_Branches;
IF OBJECT_ID(N'dbo.FK_Patients_Branches', N'F') IS NOT NULL ALTER TABLE dbo.Patients DROP CONSTRAINT FK_Patients_Branches;
IF OBJECT_ID(N'dbo.FK_Users_Branches', N'F') IS NOT NULL ALTER TABLE dbo.Users DROP CONSTRAINT FK_Users_Branches;
IF COL_LENGTH('dbo.DentalPatientOperations', 'BranchId') IS NOT NULL ALTER TABLE dbo.DentalPatientOperations DROP COLUMN BranchId;
IF COL_LENGTH('dbo.Patients', 'BranchId') IS NOT NULL ALTER TABLE dbo.Patients DROP COLUMN BranchId;
IF COL_LENGTH('dbo.Users', 'BranchId') IS NOT NULL ALTER TABLE dbo.Users DROP COLUMN BranchId;
IF OBJECT_ID(N'dbo.FK_Branches_UpdatedBy', N'F') IS NOT NULL ALTER TABLE dbo.Branches DROP CONSTRAINT FK_Branches_UpdatedBy;
IF OBJECT_ID(N'dbo.FK_Branches_CreatedBy', N'F') IS NOT NULL ALTER TABLE dbo.Branches DROP CONSTRAINT FK_Branches_CreatedBy;
IF OBJECT_ID(N'dbo.Branches', N'U') IS NOT NULL DROP TABLE dbo.Branches;
");
        }
    }
}
