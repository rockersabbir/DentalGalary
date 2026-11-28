IF OBJECT_ID('dbo.ExpenseCategories', 'U') IS NULL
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
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.ExpenseCategories WHERE IsDeleted = 0)
BEGIN
    INSERT INTO dbo.ExpenseCategories (Name, DisplayOrder, IsActive, Status, CreatedAt, IsDeleted)
    VALUES
        (N'Rent', 1, 1, 1, GETDATE(), 0),
        (N'Salary', 2, 1, 1, GETDATE(), 0),
        (N'Utility', 3, 1, 1, GETDATE(), 0),
        (N'Supplies', 4, 1, 1, GETDATE(), 0),
        (N'Other', 5, 1, 1, GETDATE(), 0);
END
GO

IF OBJECT_ID('dbo.Expenses', 'U') IS NULL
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
        IsDeleted BIT NOT NULL CONSTRAINT DF_Expenses_IsDeleted DEFAULT(0),
        CONSTRAINT FK_Expenses_ExpenseCategories FOREIGN KEY (ExpenseCategoryId) REFERENCES dbo.ExpenseCategories(Id),
        CONSTRAINT FK_Expenses_Branches FOREIGN KEY (BranchId) REFERENCES dbo.Branches(Id)
    );
END
GO
