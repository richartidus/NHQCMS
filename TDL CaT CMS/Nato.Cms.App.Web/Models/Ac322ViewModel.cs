using System.Collections.Generic;
using System.ComponentModel;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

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

        /// <summary>
        /// Gets or sets a value indicating whether the document will involve invited <see cref="Nation"/>s.
        /// </summary>
        public bool Invited { get; set; }

        /// <summary>
        /// Gets a list of references assigned to the <see cref="Ac322Document"/>.
        /// </summary>
        public IEnumerable<Ac322DocumentReference> References { get; internal set; }
            = new List<Ac322DocumentReference>();

        /// <summary>
        /// Gets a list of annexes assigned to the <see cref="Ac322Document"/>.
        /// </summary>
        public IEnumerable<Ac322DocumentAnnex> Annexes { get; internal set; }
            = new List<Ac322DocumentAnnex>();

        /// <summary>
        /// Gets a list of enclosures assigned to the <see cref="Ac322Document"/>.
        /// </summary>
        public IEnumerable<Ac322DocumentEnclosure> Enclosures { get; internal set; }
            = new List<Ac322DocumentEnclosure>();

        /// <summary>
        /// Gets a value indicating whether silence has been broken.
        /// </summary>
        public bool SilenceBroken { get; internal set; }
    }
}
