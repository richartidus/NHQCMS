using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    class VotingPeriodMap : EntityTypeConfiguration<VotingPeriod>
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
