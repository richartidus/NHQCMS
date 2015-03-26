using System;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService
{
    public class ChangeProposalModel : DocumentModel
    {
        public string ConfigurationItemVersion { get; set; }

        public string GroupAbbreviation { get; set; }

        public bool CoordinatedImplementation { get; set; }
    }
}
