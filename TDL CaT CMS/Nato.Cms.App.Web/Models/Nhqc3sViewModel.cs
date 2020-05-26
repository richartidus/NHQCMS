using System.Collections.Generic;
using System.ComponentModel;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.ImsDocumentAttachments;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for Nhqc3s Document
    /// </summary>
    public class Nhqc3sViewModel : ImsDocumentViewModelBase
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

        /// <summary>
        /// Gets a list of references assigned to the <see cref="Nhqc3sDocument"/>.
        /// </summary>
        public IEnumerable<ImsDocumentReference> References { get; internal set; }
            = new List<ImsDocumentReference>();

        /// <summary>
        /// Gets a list of annexes assigned to the <see cref="Nhqc3sDocument"/>.
        /// </summary>
        public IEnumerable<ImsDocumentAnnex> Annexes { get; internal set; }
            = new List<ImsDocumentAnnex>();

        /// <summary>
        /// Gets a list of enclosures assigned to the <see cref="Nhqc3sDocument"/>.
        /// </summary>
        public IEnumerable<ImsDocumentEnclosure> Enclosures { get; internal set; }
            = new List<ImsDocumentEnclosure>();

        /// <summary>
        /// Gets a value indicating whether silence has been broken.
        /// </summary>
        //public bool SilenceBroken { get; internal set; }
    }
}
