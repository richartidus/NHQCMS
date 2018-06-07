using System.Data.Entity;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Seeder that checks for and updates any <see cref="Classification"/> entities that have an unset position.
    /// </summary>
    /// <remarks>
    /// Entities can have an unset position since a migration can add the Position column with existing data. This
    /// column is required and cannot be set to null, so EF adds a default value of 0.
    /// </remarks>
    internal class UpdateUnsetClassificationPositionSeeder : BaseSeeder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUnsetClassificationPositionSeeder"/> class.
        /// </summary>
        /// <param name="dbContext">Database context to check.</param>
        public UpdateUnsetClassificationPositionSeeder(DbContext dbContext)
            : base(dbContext)
        {
        }

        /// <summary>
        /// Perform the seed actions of the seeder.
        /// </summary>
        public override void Seed()
        {
            const int unsetPositionValue = 0;

            // Look for any Classifications with a Position of 0.
            var unsetClassifications = DbContext
                .Set<Classification>()
                .Where(classification => classification.Position == unsetPositionValue)
                .OrderBy(classification => classification.Id)
                .ToList();

            if (unsetClassifications.Any())
            {
                // Find the current highest Classification position (usually 0, but do this check in case any unset positions
                // have become mixed in with set positions).
                var highestPosition = DbContext
                    .Set<Classification>()
                    .Max(classification => classification.Position);

                foreach (var unsetClassification in unsetClassifications)
                {
                    highestPosition++;
                    unsetClassification.Position = highestPosition;
                }

                // Commit the changes to the database.
                DbContext.SaveChanges();
            }
        }
    }
}
