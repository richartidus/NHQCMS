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
    /// Contains mapping information between the database and the Community model
    /// </summary>
    class CommunityMap : EntityTypeConfiguration<Community>
    {
        public CommunityMap()
        {
            this.ToTable("Community");
            this.HasKey(community => community.Id);

            this.Property(community => community.Name)
                .IsRequired()
                .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("unique_Name") { IsUnique = true }))
                .HasMaxLength(60);

            this.Property(community => community.Abbreviation)
                .IsRequired()
                .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("unique_Abbreviation") { IsUnique = true }))
                .HasMaxLength(Community.ABBREVIATION_MAX_LENGTH);
        }
    }
}
