using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Models.Enums
{
    /// <summary>
    /// Types of <see cref="Paper"/> documents.
    /// These relate to the Id's of the <see cref="DocumentType"/>
    /// </summary>
    public enum PaperType
    {
        /// <summary>
        /// Default value.
        /// </summary>
        Undefined = 0,

        /// <summary>
        /// For when the document is a type of Working Paper.
        /// </summary>
        [Display(Name = "Working Paper")]
        WorkingPaper = 1,

        /// <summary>
        /// For when the document is a type of Information Paper.
        /// </summary>
        [Display(Name = "Information Paper")]
        InformationPaper = 2,

        /// <summary>
        /// For when the document is a type of General Document.
        /// </summary>
        [Display(Name = "General Document")]
        GeneralDocument = 3,

        /// <summary>
        /// For when the document is a type of Presentation.
        /// </summary>
        [Display(Name = "Presentation")]
        Presentation = 5,

        /// <summary>
        /// For when the document is a type of Change Proposal.
        /// </summary>
        [Display(Name = "Change Proposal")]
        ChangeProposal = 6,

        /// <summary>
        /// For when the document is a type of Comment Sheet.
        /// </summary>
        [Display(Name = "Comment Sheet")]
        CommentSheet = 7,

        /// <summary>
        /// For when the document is a type of AC322 Document.
        /// </summary>
        [Display(Name = "Ac322 Document")]
        AC322 = 8,

        /// <summary>
        /// For when the document is a type of IMSTAM Document.
        /// </summary>
        [Display(Name = "IMSTAM Document")]
        IMSTAM = 9,

        /// <summary>
        /// For when the document is a type of NHQC3S Document.
        /// </summary>
        [Display(Name = "NHQC3S Document")]
        NHQC3S = 10,

        /// <summary>
        /// For when the document is a type of IMSWM Document.
        /// </summary>
        [Display(Name = "IMSWM Document")]
        IMSWM = 11,

        /// <summary>
        /// For when the document is a type of IMSM Document.
        /// </summary>
        [Display(Name = "IMSM Document")]
        IMSM = 12,

        /// <summary>
        /// For when the document is a type of MCM Document.
        /// </summary>
        [Display(Name = "MCM Document")]
        MCM = 13
    }
}
