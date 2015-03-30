using System;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService
{
    public class ChangeProposalModel : DocumentModel
    {
        public ConfigurationItem ConfigurationItem { get; set; }

        public Group Group { get; set; }

        public bool CoordinatedImplementation { get; set; }

        public MultiDocumentGroup MultiDocumentGroup { get; set; }
    }
}
