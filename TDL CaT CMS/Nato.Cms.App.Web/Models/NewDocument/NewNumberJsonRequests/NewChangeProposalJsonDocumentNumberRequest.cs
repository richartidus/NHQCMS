using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;

namespace Nato.Cms.App.Web.Models.NewDocument.NewNumberJsonRequests
{
    /// <summary>
    /// Represents a Json request for a new <see cref="ChangeProposal"/> number.
    /// </summary>
    public class NewChangeProposalJsonDocumentNumberRequest
    {
        /// <summary>
        /// Gets or sets the type of <see cref="ChangeProposal"/>.
        /// </summary>
        public ChangeProposalType Type { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="ConfigurationItem"/> Id.
        /// </summary>
        public int ConfigurationItemId { get; set; }

        /// <summary>
        /// Gets or sets the Multi-Link document Id.
        /// </summary>
        public int? MultiLinkId { get; set; }
    }
}
