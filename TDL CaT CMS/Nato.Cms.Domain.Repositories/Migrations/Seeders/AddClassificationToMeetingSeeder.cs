using System.Data.Entity;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Seeder that checks for and updates any <see cref="RecordActionComment"/> entities that have an unset position.
    /// </summary>
    /// <remarks>
    /// Entities can have an unset position since a migration can add the Position column with existing data. This
    /// column is required and cannot be set to null, so EF adds a default value of 0.
    /// </remarks>
    internal class AddClassificationToMeetingSeeder : BaseSeeder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AddClassificationToMeetingSeeder"/> class.
        /// </summary>
        /// <param name="dbContext">Database context to check.</param>
        public AddClassificationToMeetingSeeder(DbContext dbContext)
            : base(dbContext)
        {
        }

        /// <summary>
        /// Perform the seed actions of the seeder.
        /// </summary>
        public override void Seed()
        {
            var meetings = DbContext
                .Set<Meeting>()
                .ToList();

            if (meetings.Any())
            {
                var natoUnclassified = DbContext
                .Set<Classification>()
                .Single(classification => classification.Name == "NATO Unclassified");

                // Look for any comments with a Position of 0 and group by the entity they belong to.
                var unsetMeetingClassifications = DbContext
                    .Set<Meeting>()
                    .Where(meeting => meeting.Classification == null);

                foreach (var unsetMeetingClassification in unsetMeetingClassifications)
                {
                    unsetMeetingClassification.Classification = natoUnclassified;
                }

                // Commit the changes to the database.
                DbContext.SaveChanges();
            }
        }
    }
}
