using System.Data.Entity;
using System.Linq;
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
    internal class UpdateUnsetCommentPositionSeeder : BaseSeeder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUnsetCommentPositionSeeder"/> class.
        /// </summary>
        /// <param name="dbContext">Database context to check.</param>
        public UpdateUnsetCommentPositionSeeder(DbContext dbContext)
            : base(dbContext)
        {
        }

        /// <summary>
        /// Perform the seed actions of the seeder.
        /// </summary>
        public override void Seed()
        {
            const int unsetPositionValue = 0;

            // Look for any comments with a Position of 0 and group by the entity they belong to.
            var unsetCommentContexts = DbContext
                .Set<RecordActionComment>()
                .Where(comment => comment.Position == unsetPositionValue)
                .OrderBy(comment => comment.Id)
                .ToList()
                .GroupBy(comment => comment.PositionContext.Id);

            foreach (var unsetCommentContext in unsetCommentContexts)
            {
                // Find the current highest comment position (usually 0, but do this check in case any unset positions
                // have become mixed in with set positions).
                var highestPosition = unsetCommentContext.Max(comment => comment.Position);

                // Loop through each comment and set its position up by 1.
                foreach (var comment in unsetCommentContext)
                {
                    highestPosition++;
                    comment.Position = highestPosition;
                }
            }

            // Commit the changes to the database.
            DbContext.SaveChanges();
        }
    }
}
