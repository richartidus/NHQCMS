using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class MovementMap : EntityTypeConfiguration<Movement>
    {
        public MovementMap()
        {
            ToTable("Movement");
            HasKey(mh => mh.Id);
            Property(mh => mh.MovedTime).IsRequired();
        }
    }
}
