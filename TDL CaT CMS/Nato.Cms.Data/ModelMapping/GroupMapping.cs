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
    /// Responsible for configuring the mapping between group entity and database
    /// </summary>
    public class GroupMapping:EntityTypeConfiguration<Group>
    {
        public GroupMapping()
        {
            this.ToTable("Group");
            this.HasKey(group => group.Id);

            this.Property(group => group.Name)
                .IsRequired()
                .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("unique_name") { IsUnique = true }))
                .HasMaxLength(200);

            this.HasOptional(group => group.Parent)
                .WithMany(group=>group.Children);

            //this.HasMany(group => group.ConfigurationItems);

        }
    }
}
