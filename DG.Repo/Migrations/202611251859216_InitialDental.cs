namespace DG.Repo.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialDental : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AttachementFiles",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FormCode = c.String(nullable: false),
                        RecordId = c.Int(nullable: false),
                        FileTypeId = c.Int(),
                        FileName = c.String(),
                        OrginalFileName = c.String(),
                        FileExtension = c.String(),
                        FileLocation = c.String(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AttachementFileTypes", t => t.FileTypeId)
                .Index(t => t.FileTypeId);
            
            CreateTable(
                "dbo.AttachementFileTypes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FileTypeName = c.String(),
                        FormCode = c.String(),
                        Status = c.Byte(),
                        CreatedAt = c.DateTime(),
                        UpdatedAt = c.DateTime(),
                        CreatedBy = c.Int(),
                        UpdatedBy = c.Int(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.CreatedBy)
                .ForeignKey("dbo.Users", t => t.UpdatedBy)
                .Index(t => t.CreatedBy)
                .Index(t => t.UpdatedBy);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 1000),
                        ShortName = c.String(),
                        UserName = c.String(nullable: false, maxLength: 20),
                        FatherName = c.String(),
                        MotherName = c.String(),
                        SpouseName = c.String(),
                        Email = c.String(maxLength: 1000),
                        Password = c.String(nullable: false, maxLength: 1000),
                        MobileNumber = c.String(maxLength: 1000),
                        EmergencyContNumber = c.String(maxLength: 1000),
                        Ext = c.String(maxLength: 1000),
                        PresentAddress = c.String(maxLength: 1000),
                        PermanentAddress = c.String(maxLength: 1000),
                        Gender = c.String(maxLength: 1000),
                        SupUser = c.Boolean(nullable: false),
                        ImageFile = c.String(maxLength: 1000),
                        RoleId = c.Int(),
                        DepartmentId = c.Int(),
                        DesignationId = c.Int(),
                        JoiningDate = c.DateTime(),
                        BirthDate = c.DateTime(),
                        LastPassword = c.String(maxLength: 1000),
                        LastPassChangeDate = c.DateTime(),
                        PasswordChangedCount = c.Int(),
                        SecurityStamp = c.String(maxLength: 1000),
                        CardNo = c.String(maxLength: 1000),
                        NidNo = c.String(maxLength: 1000),
                        UserType = c.String(maxLength: 1000),
                        UserSignature = c.String(maxLength: 1000),
                        EmployeeType = c.String(maxLength: 1000),
                        ExpireDate = c.DateTime(),
                        LockoutEndDateUtc = c.DateTime(),
                        LockoutEnabled = c.Boolean(nullable: false),
                        AccessFailedCount = c.Int(),
                        SuperVisorId = c.Int(),
                        Status = c.Byte(),
                        CreatedAt = c.DateTime(),
                        UpdatedAt = c.DateTime(),
                        CreatedBy = c.Int(),
                        UpdatedBy = c.Int(),
                        IsDeleted = c.Boolean(nullable: false),
                        UserRole_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.GeneralConfigs", t => t.DepartmentId)
                .ForeignKey("dbo.GeneralConfigs", t => t.DesignationId)
                .ForeignKey("dbo.Users", t => t.SuperVisorId)
                .ForeignKey("dbo.UserRoles", t => t.UserRole_Id)
                .ForeignKey("dbo.UserRoles", t => t.RoleId)
                .Index(t => t.RoleId)
                .Index(t => t.DepartmentId)
                .Index(t => t.DesignationId)
                .Index(t => t.SuperVisorId)
                .Index(t => t.UserRole_Id);
            
            CreateTable(
                "dbo.GeneralConfigs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ConfigKey = c.String(nullable: false),
                        ConfigValue = c.String(nullable: false),
                        Status = c.Byte(),
                        CreatedAt = c.DateTime(),
                        UpdatedAt = c.DateTime(),
                        CreatedBy = c.Int(),
                        UpdatedBy = c.Int(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.CreatedBy)
                .ForeignKey("dbo.Users", t => t.UpdatedBy)
                .Index(t => t.CreatedBy)
                .Index(t => t.UpdatedBy);
            
            CreateTable(
                "dbo.UserRoles",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RoleName = c.String(nullable: false, maxLength: 1000),
                        Status = c.Byte(),
                        CreatedAt = c.DateTime(),
                        UpdatedAt = c.DateTime(),
                        CreatedBy = c.Int(),
                        UpdatedBy = c.Int(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.CreatedBy)
                .ForeignKey("dbo.Users", t => t.UpdatedBy)
                .Index(t => t.CreatedBy)
                .Index(t => t.UpdatedBy);
            
            CreateTable(
                "dbo.UserRolePermissions",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        RoleId = c.Int(nullable: false),
                        Permission = c.String(maxLength: 1000),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.UserRoles", t => t.RoleId, cascadeDelete: true)
                .Index(t => t.RoleId);
            
            CreateTable(
                "dbo.AuditLogs",
                c => new
                    {
                        AuditLogId = c.Guid(nullable: false),
                        EventType = c.String(),
                        TableName = c.String(nullable: false),
                        PrimaryKeyName = c.String(),
                        PrimaryKeyValue = c.String(),
                        ColumnName = c.String(),
                        OldValue = c.String(),
                        NewValue = c.String(),
                        CreatedUser = c.Int(),
                        UpdatedDate = c.DateTime(),
                    })
                .PrimaryKey(t => t.AuditLogId)
                .ForeignKey("dbo.Users", t => t.CreatedUser)
                .Index(t => t.CreatedUser);
            
            CreateTable(
                "dbo.Companies",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        Address = c.String(),
                        Phone = c.String(),
                        Email = c.String(),
                        FaxNo = c.String(),
                        Status = c.Byte(),
                        CreatedAt = c.DateTime(),
                        UpdatedAt = c.DateTime(),
                        CreatedBy = c.Int(),
                        UpdatedBy = c.Int(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.CreatedBy)
                .ForeignKey("dbo.Users", t => t.UpdatedBy)
                .Index(t => t.CreatedBy)
                .Index(t => t.UpdatedBy);
            
            CreateTable(
                "dbo.DentalPatientOperationItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        DentalPatientOperationId = c.Int(nullable: false),
                        ItemDate = c.DateTime(),
                        TreatmentRecord = c.String(maxLength: 1000),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Paid = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Due = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PatientSignature = c.String(maxLength: 200),
                        DoctorSignature = c.String(maxLength: 200),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DentalPatientOperations", t => t.DentalPatientOperationId, cascadeDelete: true)
                .Index(t => t.DentalPatientOperationId);
            
            CreateTable(
                "dbo.DentalPatientOperations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SerialNumber = c.String(nullable: false, maxLength: 50),
                        PatientId = c.Int(nullable: false),
                        OperationDate = c.DateTime(nullable: false),
                        ChiefComplaint = c.String(),
                        Investigation = c.String(),
                        Diagnosis = c.String(),
                        Treatment = c.String(),
                        Status = c.Byte(),
                        CreatedAt = c.DateTime(),
                        UpdatedAt = c.DateTime(),
                        CreatedBy = c.Int(),
                        UpdatedBy = c.Int(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.CreatedBy)
                .ForeignKey("dbo.Patients", t => t.PatientId, cascadeDelete: true)
                .ForeignKey("dbo.Users", t => t.UpdatedBy)
                .Index(t => t.PatientId)
                .Index(t => t.CreatedBy)
                .Index(t => t.UpdatedBy);
            
            CreateTable(
                "dbo.Patients",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PatientCode = c.String(maxLength: 50),
                        Name = c.String(nullable: false, maxLength: 200),
                        Age = c.Int(),
                        DateOfBirth = c.DateTime(),
                        Gender = c.String(maxLength: 20),
                        ContactNumber = c.String(maxLength: 50),
                        Address = c.String(maxLength: 500),
                        Occupation = c.String(maxLength: 150),
                        Employer = c.String(maxLength: 200),
                        ParentName = c.String(maxLength: 200),
                        Notes = c.String(maxLength: 1000),
                        IsActive = c.Boolean(nullable: false),
                        Status = c.Byte(),
                        CreatedAt = c.DateTime(),
                        UpdatedAt = c.DateTime(),
                        CreatedBy = c.Int(),
                        UpdatedBy = c.Int(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.CreatedBy)
                .ForeignKey("dbo.Users", t => t.UpdatedBy)
                .Index(t => t.CreatedBy)
                .Index(t => t.UpdatedBy);
            
            CreateTable(
                "dbo.DentalPatientOperationSyndromes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        DentalPatientOperationId = c.Int(nullable: false),
                        PatientSyndromeConfigurationId = c.Int(),
                        SyndromeNameSnapshot = c.String(maxLength: 500),
                        IsQuestionTypeSnapshot = c.Boolean(nullable: false),
                        Response = c.Boolean(),
                        DisplayOrder = c.Int(nullable: false),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DentalPatientOperations", t => t.DentalPatientOperationId, cascadeDelete: true)
                .ForeignKey("dbo.PatientSyndromeConfigurations", t => t.PatientSyndromeConfigurationId)
                .Index(t => t.DentalPatientOperationId)
                .Index(t => t.PatientSyndromeConfigurationId);
            
            CreateTable(
                "dbo.PatientSyndromeConfigurations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 500),
                        DisplayOrder = c.Int(nullable: false),
                        IsQuestionType = c.Boolean(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        Status = c.Byte(),
                        CreatedAt = c.DateTime(),
                        UpdatedAt = c.DateTime(),
                        CreatedBy = c.Int(),
                        UpdatedBy = c.Int(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.CreatedBy)
                .ForeignKey("dbo.Users", t => t.UpdatedBy)
                .Index(t => t.CreatedBy)
                .Index(t => t.UpdatedBy);
            
            CreateTable(
                "dbo.LoginRecords",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(maxLength: 1000),
                        SessionId = c.String(maxLength: 1000),
                        LoggedIn = c.Boolean(nullable: false),
                        LoggedInDateTime = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.PasswordPolicyConfigs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserType = c.String(maxLength: 1000),
                        MaxLegth = c.Int(nullable: false),
                        MinLegth = c.Int(nullable: false),
                        RequireLowerCase = c.Boolean(nullable: false),
                        MinLowerCase = c.Int(),
                        RequireUpperCase = c.Boolean(nullable: false),
                        MinUpperCase = c.Int(),
                        RequireSpecialChar = c.Boolean(nullable: false),
                        MinSpecialChar = c.Int(),
                        RequiredNumericChar = c.Boolean(nullable: false),
                        MinNumber = c.Int(),
                        LockUnathorizeAccess = c.Int(),
                        PasswordExpire = c.Int(),
                        SessionOutTime = c.Int(),
                        Status = c.Byte(),
                        CreatedAt = c.DateTime(),
                        UpdatedAt = c.DateTime(),
                        CreatedBy = c.Int(),
                        UpdatedBy = c.Int(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.CreatedBy)
                .ForeignKey("dbo.Users", t => t.UpdatedBy)
                .Index(t => t.CreatedBy)
                .Index(t => t.UpdatedBy);
            
            CreateTable(
                "dbo.PasswordRecords",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(),
                        Password = c.String(maxLength: 1000),
                        CreateAt = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.UserId)
                .Index(t => t.UserId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.PasswordRecords", "UserId", "dbo.Users");
            DropForeignKey("dbo.PasswordPolicyConfigs", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.PasswordPolicyConfigs", "CreatedBy", "dbo.Users");
            DropForeignKey("dbo.DentalPatientOperations", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.DentalPatientOperationSyndromes", "PatientSyndromeConfigurationId", "dbo.PatientSyndromeConfigurations");
            DropForeignKey("dbo.PatientSyndromeConfigurations", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.PatientSyndromeConfigurations", "CreatedBy", "dbo.Users");
            DropForeignKey("dbo.DentalPatientOperationSyndromes", "DentalPatientOperationId", "dbo.DentalPatientOperations");
            DropForeignKey("dbo.Patients", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.DentalPatientOperations", "PatientId", "dbo.Patients");
            DropForeignKey("dbo.Patients", "CreatedBy", "dbo.Users");
            DropForeignKey("dbo.DentalPatientOperationItems", "DentalPatientOperationId", "dbo.DentalPatientOperations");
            DropForeignKey("dbo.DentalPatientOperations", "CreatedBy", "dbo.Users");
            DropForeignKey("dbo.Companies", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.Companies", "CreatedBy", "dbo.Users");
            DropForeignKey("dbo.AuditLogs", "CreatedUser", "dbo.Users");
            DropForeignKey("dbo.AttachementFiles", "FileTypeId", "dbo.AttachementFileTypes");
            DropForeignKey("dbo.AttachementFileTypes", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.AttachementFileTypes", "CreatedBy", "dbo.Users");
            DropForeignKey("dbo.Users", "RoleId", "dbo.UserRoles");
            DropForeignKey("dbo.Users", "UserRole_Id", "dbo.UserRoles");
            DropForeignKey("dbo.UserRoles", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.UserRolePermissions", "RoleId", "dbo.UserRoles");
            DropForeignKey("dbo.UserRoles", "CreatedBy", "dbo.Users");
            DropForeignKey("dbo.Users", "SuperVisorId", "dbo.Users");
            DropForeignKey("dbo.Users", "DesignationId", "dbo.GeneralConfigs");
            DropForeignKey("dbo.Users", "DepartmentId", "dbo.GeneralConfigs");
            DropForeignKey("dbo.GeneralConfigs", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.GeneralConfigs", "CreatedBy", "dbo.Users");
            DropIndex("dbo.PasswordRecords", new[] { "UserId" });
            DropIndex("dbo.PasswordPolicyConfigs", new[] { "UpdatedBy" });
            DropIndex("dbo.PasswordPolicyConfigs", new[] { "CreatedBy" });
            DropIndex("dbo.PatientSyndromeConfigurations", new[] { "UpdatedBy" });
            DropIndex("dbo.PatientSyndromeConfigurations", new[] { "CreatedBy" });
            DropIndex("dbo.DentalPatientOperationSyndromes", new[] { "PatientSyndromeConfigurationId" });
            DropIndex("dbo.DentalPatientOperationSyndromes", new[] { "DentalPatientOperationId" });
            DropIndex("dbo.Patients", new[] { "UpdatedBy" });
            DropIndex("dbo.Patients", new[] { "CreatedBy" });
            DropIndex("dbo.DentalPatientOperations", new[] { "UpdatedBy" });
            DropIndex("dbo.DentalPatientOperations", new[] { "CreatedBy" });
            DropIndex("dbo.DentalPatientOperations", new[] { "PatientId" });
            DropIndex("dbo.DentalPatientOperationItems", new[] { "DentalPatientOperationId" });
            DropIndex("dbo.Companies", new[] { "UpdatedBy" });
            DropIndex("dbo.Companies", new[] { "CreatedBy" });
            DropIndex("dbo.AuditLogs", new[] { "CreatedUser" });
            DropIndex("dbo.UserRolePermissions", new[] { "RoleId" });
            DropIndex("dbo.UserRoles", new[] { "UpdatedBy" });
            DropIndex("dbo.UserRoles", new[] { "CreatedBy" });
            DropIndex("dbo.GeneralConfigs", new[] { "UpdatedBy" });
            DropIndex("dbo.GeneralConfigs", new[] { "CreatedBy" });
            DropIndex("dbo.Users", new[] { "UserRole_Id" });
            DropIndex("dbo.Users", new[] { "SuperVisorId" });
            DropIndex("dbo.Users", new[] { "DesignationId" });
            DropIndex("dbo.Users", new[] { "DepartmentId" });
            DropIndex("dbo.Users", new[] { "RoleId" });
            DropIndex("dbo.AttachementFileTypes", new[] { "UpdatedBy" });
            DropIndex("dbo.AttachementFileTypes", new[] { "CreatedBy" });
            DropIndex("dbo.AttachementFiles", new[] { "FileTypeId" });
            DropTable("dbo.PasswordRecords");
            DropTable("dbo.PasswordPolicyConfigs");
            DropTable("dbo.LoginRecords");
            DropTable("dbo.PatientSyndromeConfigurations");
            DropTable("dbo.DentalPatientOperationSyndromes");
            DropTable("dbo.Patients");
            DropTable("dbo.DentalPatientOperations");
            DropTable("dbo.DentalPatientOperationItems");
            DropTable("dbo.Companies");
            DropTable("dbo.AuditLogs");
            DropTable("dbo.UserRolePermissions");
            DropTable("dbo.UserRoles");
            DropTable("dbo.GeneralConfigs");
            DropTable("dbo.Users");
            DropTable("dbo.AttachementFileTypes");
            DropTable("dbo.AttachementFiles");
        }
    }
}
