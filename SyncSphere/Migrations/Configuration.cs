using System.Data.Entity.Migrations;
using SyncSphere.Data;

namespace SyncSphere.Migrations
{
    internal sealed class Configuration : DbMigrationsConfiguration<ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }
    }
}
