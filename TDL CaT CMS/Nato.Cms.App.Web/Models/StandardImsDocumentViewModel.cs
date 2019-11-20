using System.Collections.Generic;
using System.ComponentModel;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model most IMS documents will used to be displayed to the user
    /// </summary>
    public class StandardImsDocumentViewModel : ImsDocumentViewModelBase
    {
        /// <summary>
        /// Gets the Supplementary Documents for <see cref="ImsDocument"/> IMS Document
        /// </summary>
        [DisplayName("Supplementary Documents")]
        public IEnumerable<ImsDocument> SupplementaryDocuments { get; internal set; }

        /// <summary>
        /// Gets or the patent document for <see cref="this"/> Document
        /// </summary>
        [DisplayName("Parent Document")]
        public ImsDocument ParentDocument { get; internal set; }
    }
}
