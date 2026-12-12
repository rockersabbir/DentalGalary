using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Diagnostics;
using System.Linq;
using DG.Entities;

namespace DG.Repo
{
    public class SCHMDbContext : DbContext
    {
        public SCHMDbContext() : base("SCHMConnectionString")
        {
        }

        public SCHMDbContext(string nameOrConnectionString) : base(nameOrConnectionString)
        {
        }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<GeneralConfig> GeneralConfigs { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<UserRolePermission> UserRolePermissions { get; set; }
        public DbSet<PasswordPolicyConfig> PasswordPolicyConfigs { get; set; }
        public DbSet<PasswordRecord> PasswordRecords { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<LoginRecord> LoginRecords { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<PatientSyndromeConfiguration> PatientSyndromeConfigurations { get; set; }
        public DbSet<DentalPatientOperation> DentalPatientOperations { get; set; }
        public DbSet<DentalPatientOperationSyndrome> DentalPatientOperationSyndromes { get; set; }
        public DbSet<DentalPatientOperationItem> DentalPatientOperationItems { get; set; }
        public DbSet<AttachementFileType> AttachementFileTypes { get; set; }
        public DbSet<AttachementFile> AttachementFiles { get; set; }
        public DbSet<ExpenseCategory> ExpenseCategories { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<MedicineConfiguration> MedicineConfigurations { get; set; }
        public DbSet<AdviceConfiguration> AdviceConfigurations { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }
        public DbSet<PrescriptionMedicine> PrescriptionMedicines { get; set; }
        public DbSet<PrescriptionAdvice> PrescriptionAdvices { get; set; }
        public DbSet<WebsiteInquiry> WebsiteInquiries { get; set; }

        public int SaveChanges(string occurrenceUserId)

        {
            if (!String.IsNullOrEmpty(occurrenceUserId))
            {
                int userId = Convert.ToInt32(occurrenceUserId);
                foreach (var ent in this.ChangeTracker.Entries().Where(p => p.State == EntityState.Added || p.State == EntityState.Deleted || p.State == EntityState.Modified))
                {
                    foreach (AuditLog x in GetAuditRecordsForChange(ent, userId))
                    {
                        this.AuditLogs.Add(x);
                    }
                }
            }

            try
            {
                return base.SaveChanges();
            }
            catch (DbEntityValidationException ex)
            {
                var errorMessages = ex.EntityValidationErrors
                        .SelectMany(x => x.ValidationErrors)
                        .Select(x => x.ErrorMessage);
                var fullErrorMessage = string.Join("; ", errorMessages);
                var exceptionMessage = string.Concat(ex.Message, " The validation errors are: ", fullErrorMessage);
                throw new DbEntityValidationException(exceptionMessage, ex.EntityValidationErrors);
            }

        }
        private List<AuditLog> GetAuditRecordsForChange(DbEntityEntry dbEntry, int? userId)
        {
            List<AuditLog> result = new List<AuditLog>();
            DateTime changeTime = DateTime.Now;
            TableAttribute tableAttr = dbEntry.Entity.GetType().GetCustomAttributes(typeof(TableAttribute), true).SingleOrDefault() as TableAttribute;
            string tableName = tableAttr != null ? tableAttr.Name : dbEntry.Entity.GetType().Name;
            string keyName = dbEntry.Entity.GetType().GetProperties().Single(p => p.GetCustomAttributes(typeof(KeyAttribute), false).Count() > 0).Name;
            if (dbEntry.State == EntityState.Added)
            {
                try
                {
                    base.SaveChanges();
                }
                catch (DbEntityValidationException dbEx)
                {
                    foreach (var validationErrors in dbEx.EntityValidationErrors)
                    {
                        foreach (var validationError in validationErrors.ValidationErrors)
                        {
                            Trace.TraceInformation("Property: {0} Error: {1}",
                                                    validationError.PropertyName,
                                                    validationError.ErrorMessage);
                        }
                    }
                }
                result.Add(new AuditLog()
                {
                    AuditLogId = Guid.NewGuid(),
                    EventType = "Create",
                    TableName = tableName,
                    PrimaryKeyName = keyName,
                    PrimaryKeyValue = dbEntry.GetDatabaseValues().GetValue<object>(keyName).ToString(),
                    CreatedUser = userId,
                    UpdatedDate = changeTime,
                }
            );
            }
            else if (dbEntry.State == EntityState.Modified)
            {
                foreach (string propertyName in dbEntry.OriginalValues.PropertyNames)
                {
                    var originalValue = dbEntry.GetDatabaseValues().GetValue<object>(propertyName) == null ? null : dbEntry.GetDatabaseValues().GetValue<object>(propertyName).ToString();
                    var newValue = dbEntry.CurrentValues.GetValue<object>(propertyName) == null ? null : dbEntry.CurrentValues.GetValue<object>(propertyName).ToString();
                    result.Add(new AuditLog()
                    {
                        AuditLogId = Guid.NewGuid(),
                        EventType = "Update",
                        TableName = tableName,
                        PrimaryKeyName = keyName,
                        PrimaryKeyValue = dbEntry.OriginalValues.GetValue<object>(keyName).ToString(),
                        ColumnName = propertyName,
                        OldValue = originalValue,
                        NewValue = newValue,
                        CreatedUser = userId,
                        UpdatedDate = changeTime
                    });
                }
            }
            else if (dbEntry.State == EntityState.Deleted)
            {
                result.Add(new AuditLog()
                {
                    AuditLogId = Guid.NewGuid(),
                    EventType = "Delete",
                    TableName = tableName,
                    PrimaryKeyName = keyName,
                    PrimaryKeyValue = dbEntry.OriginalValues.GetValue<object>(keyName).ToString(),
                    CreatedUser = userId,
                    UpdatedDate = changeTime
                }
                );
            }
            return result;
        }
    }
}
