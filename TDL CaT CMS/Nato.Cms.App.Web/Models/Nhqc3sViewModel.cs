using System.Collections.Generic;
using System.ComponentModel;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Nhqc3sDocumentAttachments;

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
        public IEnumerable<Nhqc3sDocumentReference> References { get; internal set; }
            = new List<Nhqc3sDocumentReference>();

        /// <summary>
        /// Gets a list of annexes assigned to the <see cref="Nhqc3sDocument"/>.
        /// </summary>
        public IEnumerable<Nhqc3sDocumentAnnex> Annexes { get; internal set; }
            = new List<Nhqc3sDocumentAnnex>();

        /// <summary>
        /// Gets a list of enclosures assigned to the <see cref="Nhqc3sDocument"/>.
        /// </summary>
        public IEnumerable<Nhqc3sDocumentEnclosure> Enclosures { get; internal set; }
            = new List<Nhqc3sDocumentEnclosure>();

        /// <summary>
        /// Gets a value indicating whether silence has been broken.
        /// </summary>
        //public bool SilenceBroken { get; internal set; }
    }
}
