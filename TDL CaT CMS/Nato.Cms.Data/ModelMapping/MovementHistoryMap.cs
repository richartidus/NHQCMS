using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    class MovementHistoryMap:EntityTypeConfiguration<MovementHistory>
    {
        public MovementHistoryMap()
        {
            ToTable("MovementHistory");
            HasKey(mh => mh.Id);
            Property(mh => mh.MovementId).IsRequired();
            Property(mh => mh.ChangePropId).IsRequired();
            Property(mh => mh.MovedTime).IsRequired();
            Property(mh => mh.MeetingId).IsRequired();
        }
    }
}
