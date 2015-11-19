using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.DGWMWorkflow;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View  model for Ac322 document
    /// </summary>
    public class Ac322ViewModel :DocumentViewModel
    {
        [DisplayName("Action Officer")]
        public string ActionOfficer { get; set; }

        /// <summary>
        /// The workflow currently open for the document
        /// </summary>
        public DgwmWorkflow Workflow { get; set; }

        /// <summary>
        /// Indicates who is currently reviewing the workflow
        /// </summary>
        public string UserReviewing { get; set; }

        /// <summary>
        /// Returns a boolean value as to whether the document is currently checked out to the current user
        /// </summary>
        public bool IsCheckedOutToUser { get; set; }

        /// <summary>
        /// The type of action to be taken with the document
        /// </summary>
        [DisplayName("Action")]
        public Ac322ActionType ActionType { get; set; }

        [DisplayName("End of Comment/Silence")]
        public string EndOfCommentOrSilence { get; set; }

        [DisplayName("Action Sheet")]
        public bool ActionSheetRequired { get; set; }

        [DisplayName("French")]
        public bool FrenchTranslationRequired { get; set; }

        /// <summary>
        /// Remarks made by the originator
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// Addressee of the document
        /// </summary>
        [DisplayName("SSDL or Addressee")]
        public string Addressee { get; set; }
    }
}