using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.App.Web.Models.Enums;

namespace Nato.Cms.App.Web.Models
{
    public class ChangeProposalJsonDocumentNumberRequest
    {
        public ChangeProposalType Type { get; set; }

        public int ConfigurationItemId { get; set; }

        public int? MultiLinkId { get; set; }
    }
}