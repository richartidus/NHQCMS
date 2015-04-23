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
                .IsRequired();

            Property(action => action.Position)
                .IsRequired();
        }
    }
}
