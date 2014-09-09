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
    /// Contains mapping information between the database and the Membership model
    /// </summary>
    class MembershipMap : EntityTypeConfiguration<Membership>
    {
        public MembershipMap()
        {
            this.ToTable("Membership");
            this.HasKey(membership => membership.Id);

            this.Property(membership => membership.Name)
                .IsRequired()
                .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("unique_Name") { IsUnique = true }))
                .HasMaxLength(60);
        }
    }
}
