using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Represents a Multi document group for display in the movement record
    /// </summary>
    public class MovementRecordMultiDocumentGroupViewModel
    {
        /// <summary>
        /// Multi document group number
        /// </summary>
        public int Number { get; set; }

        /// <summary>
        /// Change Proposals in the group
        /// </summary>
        public List<MovementRecordChangeProposalItemViewModel> ChangeProposals { get; set; }

        /// <summary>
        /// Comments made against the whole group
        /// </summary>
        public List<MovementRecordCommentSheetViewModel> CommentSheets { get; set; }

        /// <summary>
        /// Represents a Multi document group for display in the movement record report
        /// </summary>
        public MovementRecordMultiDocumentGroupViewModel()
        {
            ChangeProposals = new List<MovementRecordChangeProposalItemViewModel>();
            CommentSheets = new List<MovementRecordCommentSheetViewModel>();
        }


    }
}