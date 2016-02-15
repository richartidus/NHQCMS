using System.Collections.Generic;
using System.ComponentModel;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for AC322 Document
    /// </summary>
    public class Ac322ViewModel : ImsDocumentViewModelBase
    {
        /// <summary>
        /// Contains a list of all the related Documents for <see cref="this"/> AC322 Document
        /// </summary>
        [DisplayName("Related Documents")]
        public IEnumerable<Ac322Document> RelatedDocuments { get; internal set; }

        /// <summary>
        /// Contains the patent document for <see cref="this"/> Document
        /// </summary>
        [DisplayName("Parent Document")]
        public Ac322Document ParentDocument { get; internal set; }
    }
}
