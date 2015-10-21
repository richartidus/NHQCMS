namespace Nato.Cms.Data.Migrations
{
    using Nato.Cms.Data.Migrations.Operation;
    using Nato.Cms.Models.Domain;
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<Nato.Cms.Data.CmsDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
            ContextKey = "Nato.Cms.Data.CmsDbContext";
            SetSqlGenerator("System.Data.SqlClient", new IdentityChangeMigrationSqlGenerator());
        }

        protected override void Seed(Nato.Cms.Data.CmsDbContext context)
        {       
        }
    }
}
