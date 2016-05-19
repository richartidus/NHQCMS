using System.Linq;
using Nato.Cms.Models.Domain;
using Nato.Cms.Domain.Repositories.Exceptions;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extensions for the Community repository.
    /// </summary>
    public static class CommunityRepository
    {
        /// <summary>
        /// Gets the NATO community from the repository.
        /// </summary>
        /// <param name="repository">Repository to use to access Community data.</param>
        /// <returns>The NATO community.</returns>
        public static Community GetNatoCommunity(this GenericRepository<Community> repository)
        {
            var natoCommunity = repository
                .Get(community => community.IsNatoCommunity)
                .FirstOrDefault();

            if (natoCommunity == null)
            {
                throw new EntityNotFoundException(
                    "No community could be found with the IsNatoCommunity property set to true.");
            }

            return natoCommunity;
        }
    }
}
