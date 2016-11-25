using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class MovementMap : EntityTypeConfiguration<Movement>
    {
        public MovementMap()
        {
            ToTable(nameof(Movement));

            HasKey(mh => mh.Id);
            Property(mh => mh.MovedTime).IsRequired();
        }
    }
}
