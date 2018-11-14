using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for delete <see cref="User"/> - Document originator check.
    /// </summary>
    public class DeleteUserDocumentOriginatorViewModel : BaseDeleteUserChecksModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentOriginatorViewModel"/> class.
        /// </summary>
        /// <param name="deleteUserDocumentOriginatorRequest">The domain model to initialize the view model with.</param>
        public DeleteUserDocumentOriginatorViewModel(DeleteUserDocumentOriginatorRequest deleteUserDocumentOriginatorRequest)
        {
            if (deleteUserDocumentOriginatorRequest == null)
            {
                throw new ArgumentNullException(nameof(deleteUserDocumentOriginatorRequest), "Cannot be null");
            }

            Documents = deleteUserDocumentOriginatorRequest
                .OriginatorsDocuments
                .Select(document => new DeleteUserDocumentOriginatorItemViewModel(document));
            UserId = deleteUserDocumentOriginatorRequest.User.Id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentOriginatorViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public DeleteUserDocumentOriginatorViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the Documents that the <see cref="User"/> is an originator of.
        /// </summary>
        public IEnumerable<DeleteUserDocumentOriginatorItemViewModel> Documents { get; set; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="User"/> is an originator of a document.
        /// </summary>
        public override bool RequiresAction
        {
            get
            {
                var returnResult = false;
                if (Documents != null &&
                    Documents.Count() > 0)
                {
                    returnResult = true;
                }

                return returnResult;
            }
        }

        /// <summary>
        /// Gets the number of actions required.
        /// </summary>
        public override int ActionsRequired
        {
            get
            {
                var returnResult = 0;

                if (Documents != null &&
                    Documents.Count() > 0)
                {
                    returnResult = Documents.Count();
                }

                return returnResult;
            }
        }
    }
}