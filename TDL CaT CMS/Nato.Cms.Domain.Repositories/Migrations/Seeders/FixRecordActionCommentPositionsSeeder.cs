using System.Data.Entity;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Seeder for fixing duplicate <see cref="RecordActionComment.Position"/>s.
    /// </summary>
    internal class FixRecordActionCommentPositionsSeeder : BaseSeeder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FixRecordActionCommentPositionsSeeder"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        public FixRecordActionCommentPositionsSeeder(DbContext dbContext)
            : base(dbContext)
        {
        }

        /// <summary>
        /// Perform the seed actions of the seeder.
        /// </summary>
        public override void Seed()
        {
            // Get RecordActions where there are duplicate positions in the comments.
            var recordActionsWithDuplicateCommentPositions = DbContext
                .Set<RecordAction>()
                .Where(action => action.Comments
                    .GroupBy(comment => comment.Position)
                    .Any(commentByPosition => commentByPosition.Count() > 1))
                .ToList();

            // Only run seeder if there are comments to fix.
            if (recordActionsWithDuplicateCommentPositions.Any())
            {
                foreach (var recordActionWithDuplicatePositions in recordActionsWithDuplicateCommentPositions)
                {
                    // Order the current comments by position to keep ordering, and ToList to separate var.
                    var oldRecordActionComments = recordActionWithDuplicatePositions
                        .Comments
                        .OrderBy(comment => comment.Position)
                        .ToList();

                    // Remove old comments from RecordAction.
                    recordActionWithDuplicatePositions.Comments.Clear();

                    // Loop through the ordered list of comments, re-assign the position and re-add to RecordAction.
                    var position = 1;
                    foreach (var recordActionComment in oldRecordActionComments)
                    {
                        recordActionComment.Position = position;
                        recordActionWithDuplicatePositions.Comments.Add(recordActionComment);

                        position++;
                    }
                }

                // Commit the changes to the database.
                DbContext.SaveChanges();
            }
        }
    }
}
