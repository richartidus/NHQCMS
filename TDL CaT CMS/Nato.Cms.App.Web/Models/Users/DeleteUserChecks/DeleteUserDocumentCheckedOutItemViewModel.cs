using System.ComponentModel.DataAnnotations;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for viewing a single document that the <see cref="User"/> being deleted has checked out to them.
    /// </summary>
    public class DeleteUserDocumentCheckedOutItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentCheckedOutItemViewModel"/> class.
        /// </summary>
        /// <param name="document">The document to initialize the view model with.</param>
        public DeleteUserDocumentCheckedOutItemViewModel(Document document)
        {
            document.EnsureNotNull(nameof(document));

            DocumentId = document.Id;
            DocumentName = document.DocumentNumberBase;
            GroupName = document.Group.Name;
            PaperType = EnumHelper.GetValueDisplayName<PaperType>(document.PaperType);
            Status = EnumHelper.GetValueDisplayName<RevisionStatus>(document.GetLatestCreatedRevision().Status);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentCheckedOutItemViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public DeleteUserDocumentCheckedOutItemViewModel()
        {
        }

        /// <summary>
        /// Gets the Id of the document.
        /// </summary>
        [Required]
        public int? DocumentId { get; private set; }

        /// <summary>
        /// Gets the Id of the user that the document is checked out to.
        /// </summary>
        [Required]
        public int? CheckedOutUserId { get; internal set; }

        /// <summary>
        /// Gets the name of the document.
        /// </summary>
        public string DocumentName { get; private set; }

        /// <summary>
        /// Gets the name of the <see cref="Group"/> that the document belongs to.
        /// </summary>
        public string GroupName { get; private set; }

        /// <summary>
        /// Gets the paper type of the document.
        /// </summary>
        public string PaperType { get; private set; }

        /// <summary>
        /// Gets the revision status of the document.
        /// </summary>
        public string Status { get; private set; }
    }
}