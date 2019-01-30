using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="DeleteUserDocumentReviewerViewModelBuilder"/>.
    /// </summary>
    public interface IDeleteUserDocumentReviewerViewModelBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="DeleteUserDocumentReviewerRequest"/> to initialize the <see cref="DeleteUserDocumentReviewerViewModel"/> with.
        /// </summary>
        /// <param name="domainModel">The <see cref="DeleteUserDocumentReviewerRequest"/> to initialize the <see cref="DeleteUserDocumentReviewerViewModel"/> with.</param>
        /// <returns>This builder.</returns>
        IDeleteUserDocumentReviewerViewModelBuilder SetDomainModel(DeleteUserDocumentReviewerRequest domainModel);

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserDocumentReviewerViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserDocumentReviewerViewModel"/>.</returns>
        DeleteUserDocumentReviewerViewModel Build();
    }
}