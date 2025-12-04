using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Represents the view model for <see cref="ChangeProposalViewModel"/>.
    /// </summary>
    public class ChangeProposalViewModel : DocumentViewModel
    {
        private IEnumerable<CommentSheetViewModel> m_comments = new List<CommentSheetViewModel>();

        private IEnumerable<MovementViewModel> m_movements = new List<MovementViewModel>();

        [DisplayName("CI")]
        public string ConfigurationItem { get; set; }

        /// <summary>
        /// Gets or sets name of the Edition the Configuration Item was incorporated in.
        /// </summary>
        [DisplayName("Incorporated In")]
        public string ConfigurationItemIncorporatedEdition { get; set; }

        [DisplayName("CIR")]
        public bool CoOrdinatedImplementationRequired { get; set; }

        [DisplayName("NED")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime? NatoEffectiveDate { get; set; }

        [DisplayName("National Code")]
        public string NationalCode { get; set; }

        public IEnumerable<CommentSheetViewModel> Comments
        {
            get { return m_comments; }
            set { m_comments = value; }
        }

        public MultiDocumentViewModel MultiDocumentGroup { get; set; }

        public IEnumerable<MovementViewModel> Movements
        {
            get { return m_movements; }
            set { m_movements = value; }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the user requesting the page has access to a draft comment sheet for the CP.
        /// </summary>
        public bool HasDraftCommentSheet { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user has permissions to convert the
        /// Change Proposal to a Multi Document.
        /// </summary>
        public bool CanConvertToMultiDocument { get; set; }
    }
}
