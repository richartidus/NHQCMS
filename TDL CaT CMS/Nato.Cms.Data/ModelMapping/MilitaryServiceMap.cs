using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class MilitaryServiceMap : EntityTypeConfiguration<MilitaryService>
    {
        public MilitaryServiceMap()
        {
            ToTable("MilitaryService");
            HasKey(service => service.Id);

            Property(service => service.Name)
                .IsRequired()
                .HasColumnAnnotation("Index",
                new IndexAnnotation(new IndexAttribute("ix_militaryService_name_unique", 1) { IsUnique = true }));

            Property(service => service.Abbreviation)
                .IsRequired()
                .HasColumnAnnotation("Index",
                new IndexAnnotation(new IndexAttribute("ix_militaryService_abbreviation_unique", 2) { IsUnique = true }));
        }
    }
}
