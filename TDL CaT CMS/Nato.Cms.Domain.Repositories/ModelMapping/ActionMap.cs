using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Repositories.Constants;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class ActionMap : EntityTypeConfiguration<AgendaAction>
    {
        public ActionMap()
        {
            ToTable("Action");
            HasKey(action => action.Id);

            Property(action => action.Description)
                .IsRequired()
                .HasMaxLength(MeetingManagementConstants.MaximumLength);

            Property(action => action.Position)
                .IsRequired();
        }
    }
}
