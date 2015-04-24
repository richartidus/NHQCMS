using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    class PaperMap: EntityTypeConfiguration<Paper>
    {
        public PaperMap()
        {
            ToTable("Paper");
        }
    }

    
}
