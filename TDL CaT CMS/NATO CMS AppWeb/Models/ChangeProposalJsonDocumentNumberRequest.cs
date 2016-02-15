using Nato.Cms.Domain.Services.DocumentService.Enums;

namespace Nato.Cms.App.Web.Models
{
    public class ChangeProposalJsonDocumentNumberRequest
    {
        public ChangeProposalType Type { get; set; }

        public int ConfigurationItemId { get; set; }

        public int? MultiLinkId { get; set; }
    }
}
