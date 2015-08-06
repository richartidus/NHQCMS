using System.Linq;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extensions for the Community repository.
    /// </summary>
    public static class CommunityRepository
    {
        /// <summary>
        /// Name of the NATO community within the database.
        /// </summary>
        private const string NATO_COMMUNITY_NAME = "North Atlantic Treaty Organisation (NATO)";
        
        /// <summary>
        /// Gets the NATO community from the repository.
        /// </summary>
        /// <param name="repository">Repository to use to access Community data.</param>
        /// <returns>The NATO community.</returns>
        public static Community GetNatoCommunity(this GenericRepository<Community> repository)
        {
            var natoCommunity = repository
                .Get(community => community.Name == NATO_COMMUNITY_NAME)
                .FirstOrDefault();

            if (natoCommunity == null)
            {
                throw new EntityNotFoundException("The 'North Atlantic Treaty Organisation (NATO)' community could not be found in the repository.");
            }

            return natoCommunity;
        }
    }
}
