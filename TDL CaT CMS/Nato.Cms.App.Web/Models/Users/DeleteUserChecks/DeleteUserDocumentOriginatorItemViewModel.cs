using System;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for viewing a single document that the <see cref="User"/> being deleted is the originator of.
    /// </summary>
    public class DeleteUserDocumentOriginatorItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentOriginatorItemViewModel"/> class.
        /// </summary>
        /// <param name="document">The document to initialize the view model with.</param>
        public DeleteUserDocumentOriginatorItemViewModel(ImsDocument document)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document), "Cannot be null");
            }

            DocumentId = document.Id;
            DocumentName = document.DocumentNumberBase;
            GroupName = document.Group.Name;
            PaperType = EnumHelper.GetValueDisplayName<PaperType>(document.PaperType);
            Status = EnumHelper.GetValueDisplayName<RevisionStatus>(document.GetLatestCreatedRevision().Status);
        }

        /// <summary>
        /// Gets the Id of the document.
        /// </summary>
        public int DocumentId { get; private set; }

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