using System.Data.Entity;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Seeder that checks for and updates any <see cref="Meeting"/> entities that have an unset <see cref="Classification"/>.
    /// </summary>
    /// <remarks>
    /// Entities can have an unset classification since a migration can add the Classification column with existing data.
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
            // Look for any meetings with an unset classification.
            var unsetMeetingClassifications = DbContext
                .Set<Meeting>()
                .Where(meeting => meeting.Classification == null)
                .ToList();

            if (unsetMeetingClassifications.Any())
            {
                var natoUnclassified = DbContext
                    .Set<Classification>()
                    .Single(classification => classification.Name == "NATO Unclassified");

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
