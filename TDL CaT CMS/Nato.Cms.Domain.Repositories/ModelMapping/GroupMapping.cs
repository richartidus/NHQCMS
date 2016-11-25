using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Responsible for configuring the mapping between group entity and database
    /// </summary>
    public class GroupMapping : EntityTypeConfiguration<Group>
    {
        public GroupMapping()
        {
            ToTable(nameof(Group));

            HasKey(group => group.Id);

            Property(group => group.Name)
                .IsRequired()
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("unique_name") { IsUnique = true }))
                .HasMaxLength(200);

            Property(group => group.FullName)
                .IsOptional()
                .HasMaxLength(200);

            HasRequired(group => group.SupportStaff);

            HasOptional(group => group.Parent)
                .WithMany(group => group.Children);
        }
    }
}
