using System;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.CapabilityTeamDocumentMappers
{
    /// <summary>
    /// Maps metadata between Change Proposal revisions and the stored file within SharePoint.
    /// </summary>
    class ChangeProposalMetadataMapper : BaseCapabilityTeamDocumentMetadataMapper<ChangeProposalContentType>
    {
        /// <summary>
        /// Creates a mapper for the passed SharePoint file.
        /// </summary>
        /// <param name="sharePointFile">The SharePoint file to update the metadata of.</param>
        public ChangeProposalMetadataMapper(File sharePointFile)
            : base(new ChangeProposalContentType(sharePointFile)) { }

        /// <summary>
        /// Updates metadata that is not included in the base mapper.
        /// </summary>
        /// <param name="revision">The CMS revision object to get data from.</param>
        protected override void UpdateAdditionalMetadata(Revision revision)
        {
            var changeProposal = revision.Document as ChangeProposal;

            if (changeProposal == null)
            {
                throw new NullReferenceException(
                    "Document associated with the revision could not be cast to a Change Proposal.");
            }

            ContentTypeInstance.ConfigurationItemVersion = changeProposal.ConfigurationItem.Name;
            ContentTypeInstance.CoordinatedImplementation = changeProposal.CoordinatedImplementationRequired;

            if (changeProposal.NatoEffectiveDate != null)
            {
                ContentTypeInstance.NatoEffectiveDate = (DateTime)changeProposal.NatoEffectiveDate;
            }
        }
    }
}
