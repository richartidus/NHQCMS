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
        /// The extension doucuments of the current Ac322 Document
        /// </summary>
        public IEnumerable<Ac322Document> RelatedDocuments { get; set; }

        /// <summary>
    }
}