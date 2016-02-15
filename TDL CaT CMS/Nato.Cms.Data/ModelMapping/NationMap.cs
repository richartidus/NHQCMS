using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.ModelMapping
{
    /// <summary>
    /// Responsible for containing mapping infomration between Nation entity type and database
    /// </summary>
    class NationMap:EntityTypeConfiguration<Nation>
    {
        public NationMap()
        {
            this.ToTable("Nation");           
                       
            this.Property(nation=>nation.ShortAbbreviation)
                .IsRequired()
                .HasColumnAnnotation("Index",new IndexAnnotation(new IndexAttribute("unique_ShortAbbreviation"){IsUnique=true}))
                .HasMaxLength(Nation.SHORT_ABBREVIATION_LENGTH);               
        }
    }
}
