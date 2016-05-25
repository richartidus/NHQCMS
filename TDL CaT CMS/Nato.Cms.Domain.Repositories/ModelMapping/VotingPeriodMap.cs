using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class VotingPeriodMap : EntityTypeConfiguration<VotingPeriod>
    {
        public VotingPeriodMap()
        {
            ToTable("VotingPeriod");
            HasKey(vp => vp.Id);
            Property(vp => vp.PeriodStart).IsRequired();
            Property(vp => vp.PeriodEnd).IsRequired();
            Property(vp => vp.MeetingId).IsRequired();
            Property(vp => vp.Active).IsRequired();
        }
    }
}
