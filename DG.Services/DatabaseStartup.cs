using System.Data.Entity;
using DG.Repo;

namespace DG.Services
{
    public static class DatabaseStartup
    {
        public static void ApplyMigrations()
        {
            Database.SetInitializer(new SchmDatabaseInitializer());
            using (var db = new SCHMDbContext())
            {
                db.Database.Initialize(true);
            }
        }
    }
}
