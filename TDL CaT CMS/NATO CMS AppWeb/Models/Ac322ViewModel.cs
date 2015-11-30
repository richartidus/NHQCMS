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
    public class Ac322ViewModel : ImsDocumentViewModelBase
    {
        //TODO: Currently empty but expect view data for related extension documents to appear in here
        /// Returns a boolean value as to whether the document is currently checked out to the current user
        /// The extension doucuments of the current Ac322 Document
        /// </summary>
        public bool IsCheckedOutToUser { get; set; }
        public IEnumerable<Ac322Document> RelatedDocuments { get; set; }

        /// <summary>
    }
}