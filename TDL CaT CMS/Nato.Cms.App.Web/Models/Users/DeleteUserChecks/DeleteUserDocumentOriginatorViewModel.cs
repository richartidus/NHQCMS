using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Extensions;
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
        /// <param name="domainModel">The <see cref="DeleteUserDocumentOriginatorRequest"/> to initialize the <see cref="DeleteUserDocumentOriginatorViewModel"/> with.</param>
        public DeleteUserDocumentOriginatorViewModel(DeleteUserDocumentOriginatorRequest domainModel)
        {
            domainModel.EnsureNotNull(nameof(domainModel));

            UserId = domainModel.UserId;
            Documents = domainModel
                .OriginatorsDocuments
                .Select(document => new DeleteUserDocumentOriginatorItemViewModel(document));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentOriginatorViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public DeleteUserDocumentOriginatorViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="ImsDocument"/>(s) that the <see cref="User"/> is the <see cref="ImsDocument.OriginatingUser"/> for.
        /// </summary>
        public IEnumerable<DeleteUserDocumentOriginatorItemViewModel> Documents { get; set; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="User"/> is an <see cref="ImsDocument.OriginatingUser"/>.
        /// </summary>
        public override bool CanBeDeleted
        {
            get
            {
                return Documents == null ||
                    Documents.Any() == false;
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
                    Documents.Any())
                {
                    returnResult = Documents.Count();
                }

                return returnResult;
            }
        }
    }
}