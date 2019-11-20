using System;
using System.Collections.Generic;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.DocumentService.Models
{
    /// <summary>
    /// Contains details common to all IMS document types
    /// </summary>
    public class NewImsDetails : DocumentModel
    {
        /// <summary>
        /// Year of the document
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Gets or sets the action officers.
        /// </summary>
        public ICollection<User> ActionOfficers { get; set; }

        /// <summary>
        /// Date and time when comment or silence is due
        /// </summary>
        public DateTimeOffset? EndOfCommentOrSilence { get; set; }

        /// <summary>
        /// Where an action sheet is required
        /// </summary>
        public bool ActionSheetRequired { get; set; }

        /// <summary>
        /// Whether French translation is required
        /// </summary>
        public bool FrenchTranslationRequired { get; set; }

        /// <summary>
        /// Remarks made by the originator
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// The type of action to be taken with the document
        /// </summary>
        public ImsDocumentActionType ActionType { get; set; }

        /// <summary>
        /// Addressee of the document
        /// </summary>
        public string Addressee { get; set; }

        /// <summary>
        /// User creating the document
        /// </summary>
        public User DocumentCreator { get; set; }

        /// <summary>
        /// The IMS header logo to use in a generated AC/322 document.
        /// </summary>
        public ImsHeaderLogo ImsHeaderLogo { get; set; }

        /// <summary>
        /// Gets or sets the parent document, for which this document is a supplement.
        /// </summary>
        public ImsDocument ParentDocument { get; set; }
    }
}
