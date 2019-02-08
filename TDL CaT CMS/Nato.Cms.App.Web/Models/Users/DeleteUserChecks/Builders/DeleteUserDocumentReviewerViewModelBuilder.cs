using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserDocumentReviewerViewModel"/>.
    /// </summary>
    public class DeleteUserDocumentReviewerViewModelBuilder : IDeleteUserDocumentReviewerViewModelBuilder
    {
        /// <summary>
        /// The <see cref="DeleteUserDocumentReviewerRequest"/> to initialize the <see cref="DeleteUserDocumentReviewerViewModel"/> with.
        /// </summary>
        private DeleteUserDocumentReviewerRequest _domainModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentReviewerViewModelBuilder"/> class.
        /// </summary>
        public DeleteUserDocumentReviewerViewModelBuilder()
        {
        }

        /// <summary>
        /// Method for setting the <see cref="DeleteUserDocumentReviewerRequest"/> to initialize the <see cref="DeleteUserDocumentReviewerViewModel"/> with.
        /// </summary>
        /// <param name="domainModel">The <see cref="DeleteUserDocumentReviewerRequest"/> to initialize the <see cref="DeleteUserDocumentReviewerViewModel"/> with.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserDocumentReviewerViewModelBuilder SetDomainModel(DeleteUserDocumentReviewerRequest domainModel)
        {
            _domainModel = domainModel;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserDocumentReviewerViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserDocumentReviewerViewModel"/>.</returns>
        public DeleteUserDocumentReviewerViewModel Build()
        {
            Validate();
            return new DeleteUserDocumentReviewerViewModel(_domainModel);
        }

        /// <summary>
        /// Method for ensuring that the builder is in a valid state to build.
        /// </summary>
        private void Validate()
        {
            if (_domainModel == null)
            {
                throw new BuilderException($"{nameof(SetDomainModel)} not called or given null", nameof(_domainModel));
            }
        }
    }
}