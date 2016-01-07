using Nato.Cms.Domain.Repositories.Constants;
using Nato.Cms.Models.Domain;
using System.Data.Entity.ModelConfiguration;

namespace Nato.Cms.Data.ModelMapping
{
    class ActionMap : EntityTypeConfiguration<AgendaAction>
    {
        public ActionMap()
        {
            ToTable("Action");
            HasKey(action => action.Id);

            Property(action => action.Description)
                .IsRequired()
                .HasMaxLength(new MeetingManagementConstants().GetMaximumLength);

            Property(action => action.Position)
                .IsRequired();
        }
    }
}
