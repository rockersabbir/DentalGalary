using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Data.Entity.Migrations.Infrastructure;
using System.Linq;
using DG.Repo.Migrations;

namespace DG.Repo
{
    public class SchmDatabaseInitializer : IDatabaseInitializer<SCHMDbContext>
    {
        public const string InitialMigrationId = "202611251859216_InitialDental";
        public const string ContextKey = "SCHM.Repo.Migrations.Configuration";

        public void InitializeDatabase(SCHMDbContext context)
        {
            if (TableExists(context, "Users") && !HistoryContains(context, InitialMigrationId))
            {
                EnsureHistoryTable(context);
                context.Database.ExecuteSqlCommand(
                    "INSERT INTO [dbo].[__MigrationHistory] ([MigrationId], [ContextKey], [Model], [ProductVersion]) VALUES ({0}, {1}, {2}, {3})",
                    InitialMigrationId,
                    ContextKey,
                    new byte[] { 0x1F, 0x8B, 0x08, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x0B },
                    "6.2.0-61023");
            }

            try
            {
                new DbMigrator(new Configuration()).Update();
            }
            catch (AutomaticMigrationsDisabledException)
            {
                // Code-based migrations have been applied. Extra live-DB columns/tables
                // (or a stale snapshot) must not block the site.
            }
        }

        private static bool TableExists(SCHMDbContext context, string tableName)
        {
            var count = context.Database.SqlQuery<int>(
                "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = {0}",
                tableName).First();
            return count > 0;
        }

        private static bool HistoryContains(SCHMDbContext context, string migrationId)
        {
            if (!TableExists(context, "__MigrationHistory"))
            {
                return false;
            }

            var count = context.Database.SqlQuery<int>(
                "SELECT COUNT(*) FROM [dbo].[__MigrationHistory] WHERE [MigrationId] = {0} AND [ContextKey] = {1}",
                migrationId,
                ContextKey).First();
            return count > 0;
        }

        private static void EnsureHistoryTable(SCHMDbContext context)
        {
            context.Database.ExecuteSqlCommand(@"
IF OBJECT_ID(N'[dbo].[__MigrationHistory]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[__MigrationHistory] (
        [MigrationId] [nvarchar](150) NOT NULL,
        [ContextKey] [nvarchar](300) NOT NULL,
        [Model] [varbinary](max) NOT NULL,
        [ProductVersion] [nvarchar](32) NOT NULL,
        CONSTRAINT [PK_dbo.__MigrationHistory] PRIMARY KEY ([MigrationId], [ContextKey])
    );
END");
        }
    }
}
