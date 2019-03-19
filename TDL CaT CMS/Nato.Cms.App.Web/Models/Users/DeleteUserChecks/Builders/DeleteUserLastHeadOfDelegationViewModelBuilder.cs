using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Interfaces;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.DeleteUser.Enums;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Builder for building a <see cref="IDeleteUserViewModel"/>.
    /// </summary>
    public class DeleteUserLastHeadOfDelegationViewModelBuilder : IDeleteUserViewModelBuilder
    {
        /// <summary>
        /// The <see cref="IDeleteUserRequest"/> to build the <see cref="IDeleteUserViewModel"/> with.
        /// </summary>
        private DeleteUserLastHeadOfDelegationRequest _domainModel;

        /// <summary>
        /// Gets the <see cref="DeleteUserRequestType"/> of the <see cref="IDeleteUserViewModelBuilder"/>.
        /// </summary>
        public DeleteUserRequestType BuilderType => DeleteUserRequestType.LastHeadOfDelegation;

        /// <summary>
        /// Method for setting the <see cref="IDeleteUserRequest"/> to build the <see cref="IDeleteUserViewModel"/> with.
        /// </summary>
        /// <param name="domainModel">The <see cref="IDeleteUserRequest"/> to build the <see cref="IDeleteUserViewModel"/> with.</param>
        /// <returns>This <see cref="IDeleteUserViewModelBuilder"/>.</returns>
        public IDeleteUserViewModelBuilder SetDomainModel(IDeleteUserRequest domainModel)
        {
            _domainModel = domainModel as DeleteUserLastHeadOfDelegationRequest;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="IDeleteUserViewModel"/> using the <see cref="IDeleteUserRequest"/>.
        /// </summary>
        /// <returns>A built <see cref="IDeleteUserViewModel"/>.</returns>
        public IDeleteUserViewModel Build()
        {
            Validate();
            return new DeleteUserLastHeadOfDelegationViewModel(_domainModel);
        }

        /// <summary>
        /// Method for ensuring the builder is in the correct state to build.
        /// </summary>
        private void Validate()
        {
            if (_domainModel == null)
            {
                throw new BuilderException($"{nameof(SetDomainModel)} not called", nameof(_domainModel));
            }
        }
    }
}
