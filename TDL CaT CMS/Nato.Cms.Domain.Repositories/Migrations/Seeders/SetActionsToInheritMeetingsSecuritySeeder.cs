using System.Data.Entity;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Seeder for setting all Actions to use their Meeting's Classification And Releasability.
    /// </summary>
    internal class SetActionsToInheritMeetingsSecuritySeeder : BaseSeeder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SetActionsToInheritMeetingsSecuritySeeder"/> class.
        /// </summary>
        /// <param name="dbContext">Database context to check.</param>
        public SetActionsToInheritMeetingsSecuritySeeder(DbContext dbContext)
            : base(dbContext)
        {
        }

        /// <summary>
        /// Perform the actions of the seeder.
        /// </summary>
        public override void Seed()
        {
            var allBaseActions = DbContext
                .Set<BaseAction>()
                .ToList();

            if (allBaseActions.Any(action => action.InheritMeetingsSecurity == false))
            {
                foreach (var action in allBaseActions)
                {
                    action.InheritMeetingsSecurity = true;
                }

                DbContext.SaveChanges();
            }
        }
    }
}
