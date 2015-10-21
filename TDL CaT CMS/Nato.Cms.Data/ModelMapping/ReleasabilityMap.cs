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
    /// Contains mapping information between the database and the Releasability model
    /// </summary>
    class ReleasabilityMap : EntityTypeConfiguration<Releasability>
    {
        public ReleasabilityMap()
        {
            this.ToTable("Releasability");
            this.HasKey(releasability => releasability.Id);

            this.Property(releasability => releasability.Name)
                .IsRequired()
                .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("unique_Name") { IsUnique = true }))
                .HasMaxLength(60);
        }
    }
}
