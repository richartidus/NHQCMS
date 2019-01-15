using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="DeleteUserDocumentCheckedOutViewModelBuilder"/>.
    /// </summary>
    public interface IDeleteUserDocumentCheckedOutViewModelBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/> being deleted.
        /// </summary>
        /// <param name="user">The user being deleted.</param>
        /// <returns>This builder.</returns>
        IDeleteUserDocumentCheckedOutViewModelBuilder SetUser(User user);

        /// <summary>
        /// Method for setting the <see cref="DeleteUserDocumentCheckedOutRequest"/> to build the <see cref="DeleteUserDocumentCheckedOutViewModel"/> with.
        /// </summary>
        /// <param name="domainModel">The domain model to build the view model with.</param>
        /// <returns>This builder.</returns>
        IDeleteUserDocumentCheckedOutViewModelBuilder SetDomainModel(DeleteUserDocumentCheckedOutRequest domainModel);

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserDocumentCheckedOutViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserDocumentCheckedOutViewModel"/>.</returns>
        DeleteUserDocumentCheckedOutViewModel Build();
    }
}