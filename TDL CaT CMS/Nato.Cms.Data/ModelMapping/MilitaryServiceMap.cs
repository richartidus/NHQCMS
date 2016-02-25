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
                .IsRequired();

            Property(service => service.Abbreviation)
                .IsRequired();
        }
    }
}
