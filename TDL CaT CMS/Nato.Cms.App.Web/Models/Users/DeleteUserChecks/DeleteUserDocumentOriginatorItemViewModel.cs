using Nato.Cms.Common.Extensions;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for viewing a single <see cref="ImsDocument"/> that the <see cref="User"/> being deleted is the <see cref="ImsDocument.OriginatingUser"/> of.
    /// </summary>
    public class DeleteUserDocumentOriginatorItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentOriginatorItemViewModel"/> class.
        /// </summary>
        /// <param name="document">The <see cref="ImsDocument"/> to initialize the <see cref="DeleteUserDocumentOriginatorItemViewModel"/> with.</param>
        public DeleteUserDocumentOriginatorItemViewModel(ImsDocument document)
        {
            document.EnsureNotNull(nameof(document));

            DocumentId = document.Id;
            DocumentNumber = document.DocumentNumberBase;
            GroupName = document.Group.Name;
            PaperType = EnumHelper.GetValueDisplayName<PaperType>(document.PaperType);
            Status = EnumHelper.GetValueDisplayName<RevisionStatus>(document.GetLatestCreatedRevision().Status);
        }

        /// <summary>
        /// Gets the Id of the <see cref="ImsDocument"/>.
        /// </summary>
        public int DocumentId { get; private set; }

        /// <summary>
        /// Gets the <see cref="Document.DocumentNumber"/>.
        /// </summary>
        public string DocumentNumber { get; private set; }

        /// <summary>
        /// Gets the <see cref="Group.Name"/> that the <see cref="ImsDocument"/> belongs to.
        /// </summary>
        public string GroupName { get; private set; }

        /// <summary>
        /// Gets the <see cref="Document.PaperType"/>.
        /// </summary>
        public string PaperType { get; private set; }

        /// <summary>
        /// Gets the <see cref="Revision.Status"/>.
        /// </summary>
        public string Status { get; private set; }
    }
}