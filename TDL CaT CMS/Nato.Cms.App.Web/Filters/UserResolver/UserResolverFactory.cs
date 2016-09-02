using System;
using Nato.Cms.App.Web.Filters.GroupResolver;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Filters.UserResolver
{
    /// <summary>
    /// Factory for getting the correct <see cref="BaseUserResolver"/>.
    /// </summary>
    internal class UserResolverFactory
    {
        /// <summary>
        /// Unit of Work to use for resolving the <see cref="Group"/>.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserResolverFactory"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use when resolving <see cref="User"/> from data store.</param>
        public UserResolverFactory(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Gets the correct resolver for the passed resolver ID source.
        /// </summary>
        /// <param name="resolverSource">The type of source to use to get the <see cref="User"/>.</param>
        /// <returns>Resolver for getting a <see cref="User"/> from a source object ID.</returns>
        public BaseUserResolver GetResolver(ResolverIdSource resolverSource)
        {
            switch (resolverSource)
            {
                case ResolverIdSource.AccountId:
                    return new AccountResolver(_unitOfWork);
                case ResolverIdSource.UserId:
                    return new IdResolver(_unitOfWork);
                default:
                    throw new NotImplementedException("Resolver ID source not implemented.");
            }
        }
    }
}
