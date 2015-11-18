using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Maps the AC322 document model to the database structure
    /// </summary>
    class Ac322DocumentMap : EntityTypeConfiguration<Ac322Document>
    {
        /// <summary>
        /// Maps the AC322 document model to the database structure
        /// </summary>
        public Ac322DocumentMap()
        {
            this.ToTable("AC322");
        }
    }

}
