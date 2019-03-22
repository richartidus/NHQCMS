using System.ComponentModel.DataAnnotations;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for viewing a single <see cref="Document"/> that the <see cref="User"/> being deleted has checked out to them.
    /// </summary>
    public class DeleteUserDocumentCheckedOutItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentCheckedOutItemViewModel"/> class.
        /// </summary>
        /// <param name="document">The <see cref="Document"/> to initialize the view model with.</param>
        public DeleteUserDocumentCheckedOutItemViewModel(Document document)
        {
            document.EnsureNotNull(nameof(document));

            DocumentId = document.Id;
            DocumentNumber = document.DocumentNumberBase;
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
        /// Gets the Id of the <see cref="Document"/>.
        /// </summary>
        [Required]
        public int? DocumentId { get; private set; }

        /// <summary>
        /// Gets the Id of the <see cref="User"/> that the <see cref="Document"/> is checked out to.
        /// </summary>
        [Required]
        public int? CheckedOutUserId { get; internal set; }

        /// <summary>
        /// Gets the name of the <see cref="Document"/>.
        /// </summary>
        public string DocumentNumber { get; private set; }

        /// <summary>
        /// Gets the name of the <see cref="Group"/> that the <see cref="Document"/> belongs to.
        /// </summary>
        public string GroupName { get; private set; }

        /// <summary>
        /// Gets the paper type of the <see cref="Document"/>.
        /// </summary>
        public string PaperType { get; private set; }

        /// <summary>
        /// Gets the <see cref="RevisionStatus"/> of the <see cref="Document"/>.
        /// </summary>
        public string Status { get; private set; }
    }
}