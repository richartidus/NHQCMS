using System;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService
{
    public class ChangeProposalModel : DocumentModel
    {
        public ConfigurationItem ConfigurationItem { get; set; }

        public Group Group { get; set; }

        public bool CoordinatedImplementation { get; set; }

        public MultiDocumentGroup MultiDocumentGroup { get; set; }

        public ChangeProposalType ChangeProposalType { get; set; }

        public DateTime? Ned { get; set; }

        public ConfigurationItemEdition TargetEdition { get; set; }
    
    }

}
