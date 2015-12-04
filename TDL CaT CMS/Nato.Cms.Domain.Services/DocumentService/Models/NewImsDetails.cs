using System;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService.Models
{
    /// <summary>
    /// Contains details common to all IMS document types
    /// </summary>
    public class NewImsDetails : DocumentModel
    {
        /// <summary>
        /// The classification of the new AC322 Document.
        /// </summary>
        public Classification Classification { get; set; }

        /// <summary>
        /// The releasability of the new AC322 document.
        /// </summary>
        public Releasability Releasability { get; set; }

        /// <summary>
        /// Member variable behind Property <see cref="Title"/>
        /// </summary>
        private string m_title;

        /// <summary>
        /// The Title of the new AC3322 Document.
        /// </summary>
        public string Title
        {
            get
            {
                return m_title;
            }
            set
            {
                m_title = value.Trim();
            }
        }

        /// <summary>
        /// Year of the document
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// The action officer
        /// </summary>
        public User ActionOfficer { get; set; }

        /// <summary>
        /// Date and time when comment or silence is due
        /// </summary>
        public DateTime? EndOfCommentOrSilence { get; set; }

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
    }
}
