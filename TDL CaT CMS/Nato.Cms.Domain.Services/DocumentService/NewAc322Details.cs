using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Contains the details of a new AC322 that needs to be generated
    /// </summary>
    public class NewAc322Details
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
        /// Substructure element (e.g. C3 Board or Capability Panel) the document is being submitted to
        /// </summary>
        public Group TargetSubstructure { get; set; }

        /// <summary>
        /// The Source group of the document
        /// </summary>
        public Group SourceSubstructure { get; set; }

        /// <summary>
        /// Subtype of the document
        /// </summary>
        public Ac322DocumentSubType SubType { get; set; }

        /// <summary>
        /// The Community that owns this document
        /// </summary>
        public Community Community { get; set; }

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
        public Ac322ActionType ActionType { get; set; }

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
