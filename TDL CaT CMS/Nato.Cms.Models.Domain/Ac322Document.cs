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
        /// The Source group of the document
        /// </summary>
        public virtual Group SourceSubstructure { get; set; }

        /// <summary>
        /// Subtype of the document
        /// </summary>
        public Ac322DocumentSubType SubType { get; private set; }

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
        /// The type of action to be taken with the document
        /// </summary>
        public Ac322ActionType ActionType { get; set; }

        /// <summary>
        /// EF constructor
        /// </summary>
        protected Ac322Document()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="documentNumberBase">Immutable part of the document number</param>
        /// <param name="originator">Originator of the document</param>
        /// <param name="type">Type of document</param>
        /// <param name="id">Id of the document</param>
        protected Ac322Document(string documentNumberBase, DocumentOwner originator, DocumentType type, int id = default(int))
            : base(documentNumberBase, originator, type, id)
        {
        }

    }
}
