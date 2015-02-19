using System;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Models.Workflows.RequestAccess
{
    /// <summary>
    /// Exception thrown when no user type is specified in an access request.
    /// </summary>
    public class NoUserTypeException : Exception
    {
        public NoUserTypeException(string message) : base(message) { }
    }

    /// <summary>
    /// Factory for getting the appropriate work flows for passed access requests.
    /// </summary>
    public static class RequestAccessFactory
    {
        /// <summary>
        /// Returns an appropriate work flow for the passed access request model.
        /// </summary>
        /// <param name="accessRequest">The access request to get the work flow for.</param>
        /// <param name="rankTitleRepository">Repository for working with ranks and titles.</param>
        /// <param name="participatingEntityRepository">Repository for working with participating entities.</param>
        /// <param name="userRepository">Repository for working with users.</param>
        /// <returns>Work flow for the passed accessRequest.</returns>
        public static IAccessRequestWorkflow GetWorkflow(IAccessRequest accessRequest,
            INatoRankTitleRepository rankTitleRepository, IParticipatingEntityRepository participatingEntityRepository,
            IUserRepository userRepository)
        {
            var workflow = default(IAccessRequestWorkflow);

            switch (accessRequest.UserType)
            {
                case Account.Roles.User:
                    workflow = new AccessRequestUserWorkflow(accessRequest, rankTitleRepository, participatingEntityRepository, userRepository);
                    break;
                default:
                    throw new NoUserTypeException("User type is required.");
            }

            return workflow;
        }
    }
}
