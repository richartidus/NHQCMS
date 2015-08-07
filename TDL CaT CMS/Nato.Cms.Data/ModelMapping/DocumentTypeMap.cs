using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    class DocumentTypeMap : EntityTypeConfiguration<DocumentType>
    {
        public DocumentTypeMap()
        {
            ToTable("DocumentType");
            Property(type => type.Name).IsRequired();
            Property(type => type.IsDeprecated).IsRequired();
            Property(type => type.GroupTypeSubmissibleTo).IsRequired();
        }
    }
}
