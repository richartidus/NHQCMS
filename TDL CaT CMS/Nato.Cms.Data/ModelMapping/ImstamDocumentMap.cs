using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Maps the Imstam document model to the database structure
    /// </summary>
    class ImstamDocumentMap : EntityTypeConfiguration<ImstamDocument>
    {
        /// <summary>
        /// Maps the Istam document model to the database structure
        /// </summary>
        public ImstamDocumentMap()
        {
            this.ToTable("Imstam");
        }
    }
}
