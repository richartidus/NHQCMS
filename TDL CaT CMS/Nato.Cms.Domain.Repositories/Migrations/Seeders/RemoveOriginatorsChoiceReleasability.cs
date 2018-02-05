using System.Data.Entity;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Seeder that removes the Originators Choice releasability.
    /// </summary>
    /// <remarks>This seeder should be deleted once it has been run against all databases.</remarks>
    internal class RemoveOriginatorsChoiceReleasability : BaseSeeder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RemoveOriginatorsChoiceReleasability"/> class.
        /// </summary>
        /// <param name="dbContext">Context to seed.</param>
        public RemoveOriginatorsChoiceReleasability(DbContext dbContext)
            : base(dbContext)
        {
        }

        /// <summary>
        /// Perform the seed actions of the seeder.
        /// </summary>
        public override void Seed()
        {
            // Only run seed if the Originators Choice releasability still exists.
            var originatorsChoiceReleasability = DbContext
                .Set<Releasability>()
                .SingleOrDefault(releasability => releasability.Name == "Originators Choice");

            if (originatorsChoiceReleasability != null)
            {
                DbContext.Set<Releasability>().Remove(originatorsChoiceReleasability);
                DbContext.SaveChanges();
            }
        }
    }
}
