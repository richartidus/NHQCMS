using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents an AC322 document
    /// </summary>
    public class Ac322Document : ImsDocument
    {

        /// <summary>
        /// Year of the document
        /// </summary>
        public int Year { get; private set; }

        /// <summary>
        /// The sequence number for the document
        /// </summary>
        public int Number { get; private set; }

        /// <summary>
        /// Substructure element (e.g. C3 Board or Capability Panel) the document is has been submitted to
        /// </summary>
        public virtual Group TargetSubstructure { get; private set; }

        /// <summary>
        /// The Source group of the document
        /// </summary>
        public virtual Group SourceSubstructure { get; set; }

        /// <summary>
        /// Subtype of the document
        /// </summary>
        public Ac322DocumentSubType SubType { get;  private set; }

        /// <summary>
        /// The Community that owns this document
        /// </summary>
        public virtual Community Community { get; private set; }

        /// <summary>
        /// The action officer
        /// </summary>
        public virtual User ActionOfficer { get; set; }

        /// <summary>
        /// Date and time when comment or silence is due
        /// </summary>
        public DateTime EndOfCommentOrSilence { get; set; }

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
    }
}
