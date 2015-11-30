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
    /// Maps the IMSWM document to database
    /// </summary>
    internal class ImswmDocumentMap : EntityTypeConfiguration<ImswmDocument>
    {

        public ImswmDocumentMap()
        {
            ToTable("ImswmDocument");
        }
    }
}
