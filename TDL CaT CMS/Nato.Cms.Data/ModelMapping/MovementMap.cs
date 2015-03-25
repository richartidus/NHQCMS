using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    class MovementMap:EntityTypeConfiguration<MovementHistory>
    {
        public MovementMap()
        {
            ToTable("Movement");
            HasKey(mh => mh.Id);
            Property(mh => mh.SectionId).IsRequired();
            Property(mh => mh.ChangeProposalId).IsRequired();
            Property(mh => mh.MovedTime).IsRequired();
            Property(mh => mh.MeetingId).IsRequired();
        }
    }
}
