using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data
{
    /// <summary>
    /// Db context specific to the CMS application
    /// </summary>
    public class CmsDbContext : DbContext
    {
        public CmsDbContext(SqlConnection connection, bool connectionOwnedByContext) : base(connection, connectionOwnedByContext) { }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Nation>().ToTable("Nation").HasKey(nation => nation.Id); 

           
        }
    }
}
