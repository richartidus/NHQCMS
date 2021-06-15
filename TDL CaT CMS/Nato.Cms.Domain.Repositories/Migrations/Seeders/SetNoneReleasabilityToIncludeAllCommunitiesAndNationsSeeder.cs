using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Seeder for setting the <see cref="Releasability"/> of None to include all nations and communities.
    /// </summary>
    internal class SetNoneReleasabilityToIncludeAllCommunitiesAndNationsSeeder : BaseSeeder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SetNoneReleasabilityToIncludeAllCommunitiesAndNationsSeeder"/> class.
        /// </summary>
        /// <param name="dbContext">Database context to check.</param>
        public SetNoneReleasabilityToIncludeAllCommunitiesAndNationsSeeder(DbContext dbContext)
            : base(dbContext)
        {
        }

        /// <summary>
        /// Perform the seed actions of the seeder.
        /// </summary>
        public override void Seed()
        {
            // Gets all Nations.
            var allNations = DbContext
                .Set<Nation>()
                .ToList();

            // Gets all Communities.
            var allCommunities = DbContext
                .Set<Community>()
                .ToList();

            // Gets the 'None' releasability.
            var releasabilityNone = DbContext
                .Set<Releasability>()
                .Where(r => r.Name == Releasability.NoneName)
                .SingleOrDefault();

            if (releasabilityNone != null)
            {
                if (releasabilityNone.AllNations.Count() != allNations.Count
                    && releasabilityNone.Communities.Count() != allCommunities.Count)
                {
                    // Adding all Nations and Communities to 'None'.
                    releasabilityNone.Nations = new List<Nation>();
                    releasabilityNone.Nations.AddRange(allNations);
                    releasabilityNone.Communities = new List<Community>();
                    releasabilityNone.Communities.AddRange(allCommunities);

                    // Commit changes.
                    DbContext.SaveChanges();
                }
            }
        }
    }
}
