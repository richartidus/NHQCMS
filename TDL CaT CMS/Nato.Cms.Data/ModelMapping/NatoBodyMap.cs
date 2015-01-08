using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.ModelMapping
{
    /// <summary>
    /// Responsible for database mappings for the <see cref="NatoBody"/> object
    /// </summary>
    public class NatoBodyMap:EntityTypeConfiguration<NatoBody>
    {
        public NatoBodyMap()
        {
            ToTable("NatoBody");
        }
    }
}
