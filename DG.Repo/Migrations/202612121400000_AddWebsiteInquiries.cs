namespace DG.Repo.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddWebsiteInquiries : DbMigration
    {
        public override void Up()
        {
            Sql(@"
IF OBJECT_ID(N'dbo.WebsiteInquiries', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.WebsiteInquiries (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name NVARCHAR(200) NOT NULL,
        Phone NVARCHAR(50) NOT NULL,
        Email NVARCHAR(200) NULL,
        PreferredDate DATETIME NULL,
        Message NVARCHAR(1000) NULL,
        Status TINYINT NULL,
        CreatedAt DATETIME NULL,
        UpdatedAt DATETIME NULL,
        CreatedBy INT NULL,
        UpdatedBy INT NULL,
        IsDeleted BIT NOT NULL CONSTRAINT DF_WebsiteInquiries_IsDeleted DEFAULT(0)
    );
END");

            Sql(@"
IF COL_LENGTH('dbo.WebsiteInquiries', 'Status') IS NULL
    ALTER TABLE dbo.WebsiteInquiries ADD Status TINYINT NULL;");
            Sql(@"
IF COL_LENGTH('dbo.WebsiteInquiries', 'UpdatedAt') IS NULL
    ALTER TABLE dbo.WebsiteInquiries ADD UpdatedAt DATETIME NULL;");
            Sql(@"
IF COL_LENGTH('dbo.WebsiteInquiries', 'CreatedBy') IS NULL
    ALTER TABLE dbo.WebsiteInquiries ADD CreatedBy INT NULL;");
            Sql(@"
IF COL_LENGTH('dbo.WebsiteInquiries', 'UpdatedBy') IS NULL
    ALTER TABLE dbo.WebsiteInquiries ADD UpdatedBy INT NULL;");
            Sql(@"
IF COL_LENGTH('dbo.WebsiteInquiries', 'IsDeleted') IS NULL
    ALTER TABLE dbo.WebsiteInquiries ADD IsDeleted BIT NOT NULL CONSTRAINT DF_WebsiteInquiries_IsDeleted DEFAULT(0);");

            Sql(@"
IF OBJECT_ID(N'dbo.FK_WebsiteInquiries_CreatedBy', N'F') IS NULL AND COL_LENGTH('dbo.WebsiteInquiries', 'CreatedBy') IS NOT NULL
    ALTER TABLE dbo.WebsiteInquiries ADD CONSTRAINT FK_WebsiteInquiries_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(Id);");
            Sql(@"
IF OBJECT_ID(N'dbo.FK_WebsiteInquiries_UpdatedBy', N'F') IS NULL AND COL_LENGTH('dbo.WebsiteInquiries', 'UpdatedBy') IS NOT NULL
    ALTER TABLE dbo.WebsiteInquiries ADD CONSTRAINT FK_WebsiteInquiries_UpdatedBy FOREIGN KEY (UpdatedBy) REFERENCES dbo.Users(Id);");
        }

        public override void Down()
        {
            Sql(@"
IF OBJECT_ID(N'dbo.FK_WebsiteInquiries_UpdatedBy', N'F') IS NOT NULL
    ALTER TABLE dbo.WebsiteInquiries DROP CONSTRAINT FK_WebsiteInquiries_UpdatedBy;");
            Sql(@"
IF OBJECT_ID(N'dbo.FK_WebsiteInquiries_CreatedBy', N'F') IS NOT NULL
    ALTER TABLE dbo.WebsiteInquiries DROP CONSTRAINT FK_WebsiteInquiries_CreatedBy;");
            Sql(@"
IF OBJECT_ID(N'dbo.WebsiteInquiries', N'U') IS NOT NULL
    DROP TABLE dbo.WebsiteInquiries;");
        }
    }
}
