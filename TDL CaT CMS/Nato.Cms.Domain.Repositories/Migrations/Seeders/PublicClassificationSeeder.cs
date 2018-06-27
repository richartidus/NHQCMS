using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Nato.Cms.Common;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Seeder for creating a <see cref="Classification"/> called Public which essentially means 'No classification'
    /// </summary>
    internal class PublicClassificationSeeder : BaseSeeder
    {
        /// <summary>
        /// Constant string for the name of the new classification.
        /// </summary>
        private const string PublicName = "Public";

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicClassificationSeeder"/> class.
        /// </summary>
        /// <param name="dbContext">Database context.</param>
        public PublicClassificationSeeder(DbContext dbContext)
            : base(dbContext)
        {
        }

        /// <summary>
        /// Perform the seed actions of the seeder.
        /// </summary>
        public override void Seed()
        {
            var classifications = DbContext
                .Set<Classification>()
                .ToList();

            if (!DoesPublicExist(classifications))
            {
                var position = GetPosition(classifications);

                var publicClassification = new Classification(PublicName)
                {
                    Position = position
                };
                DbContext.Set<Classification>().Add(publicClassification);
                DbContext.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the position of the new Public <see cref="Classification"/>s based on the positions of the <see cref="Classification"/>s passed in.
        /// </summary>
        /// <param name="classifications">The <see cref="Classification"/>s to check.</param>
        /// <returns>The position to set on Public.</returns>
        private int GetPosition(List<Classification> classifications)
        {
            var position = new List<int>();

            position.AddRange(classifications.Select(c => c.Position));
            position.Sort();

            // Gets last position, adds 1
            var returnPosition = position.Last() + 1;

            return returnPosition;
        }

        /// <summary>
        /// Determines whether a Public <see cref="Classification"/> already exists.
        /// </summary>
        /// <param name="classifications">The <see cref="Classification"/> to check.</param>
        /// <returns>True or false.</returns>
        private bool DoesPublicExist(List<Classification> classifications)
        {
            var returnResult = false;
            StringComparison comp = StringComparison.OrdinalIgnoreCase;

            foreach (var classification in classifications)
            {
                if (classification.Name.Contains(PublicName, comp))
                {
                    returnResult = true;
                    break;
                }
            }

            return returnResult;
        }
    }
}
