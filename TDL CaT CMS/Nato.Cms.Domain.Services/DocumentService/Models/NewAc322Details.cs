using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using System.Collections.Generic;

namespace Nato.Cms.Domain.Services.DocumentService.Models
{
    /// <summary>
    /// Contains the details of a new AC322 that needs to be generated
    /// </summary>
    public class NewAc322Details : NewImsDetails
    {
        /// <summary>
        /// Substructure element (e.g. C3 Board or Capability Panel) the document is being submitted to
        /// </summary>
        public Group TargetSubstructure { get; set; }

        /// <summary>
        /// Additional panels (Group) the document is being submitted to
        /// </summary>
        public ICollection<Group> MultiRefs { get; set; } = new List<Group>();

        /// <summary>
        /// Gets or sets the Capability Team the document is part of.
        /// </summary>
        /// <remarks>Used during header generation.</remarks>
        public Group CapabilityTeam { get; set; }

        /// <summary>
        /// Gets or sets the Subordinate Group the document is part of.
        /// </summary>
        /// <remarks>Used during header generation.</remarks>
        public Group SubordinateGroup { get; set; }

        /// <summary>
        /// Subtype of the document
        /// </summary>
        public Ac322DocumentSubType SubType { get; set; }

        /// <summary>
        /// The Community that owns this document
        /// </summary>
        public Community Community { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the document will involve invited <see cref="Nation"/>s.
        /// </summary>
        public bool Invited { get; set; }
    }
}
