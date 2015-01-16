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
    /// Database mapping information for particpating entities
    /// </summary>
    class ParticipatingEntityMap : EntityTypeConfiguration<ParticipatingEntity>
    {
        /// <summary>
        /// Nato Entity mapping for EF
        /// </summary>
        public ParticipatingEntityMap()
        {
            this.ToTable("ParticipatingEntity");

            this.Property(entity => entity.Name)
                .IsRequired()
                .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("unique_name") { IsUnique = true }))
                .HasMaxLength(ParticipatingEntity.NAME_MAX_LENGTH);

            this.Property(entity => entity.Abbreviation)
                .IsRequired()
                .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("unique_Abbreviation") { IsUnique = true }))
                .HasMaxLength(10);
        }
    }
}
