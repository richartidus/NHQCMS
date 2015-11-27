using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService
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
        /// The Source group of the document
        /// </summary>
        public Group SourceSubstructure { get; set; }

        /// <summary>
        /// Subtype of the document
        /// </summary>
        public Ac322DocumentSubType SubType { get; set; }

        /// <summary>
        /// The Community that owns this document
        /// </summary>
        public Community Community { get; set; }
        /// <summary>
        /// The IMS header logo to use in a generated AC/322 document.
        /// </summary>
        public ImsHeaderLogo ImsHeaderLogo { get; set; }
    }
}
