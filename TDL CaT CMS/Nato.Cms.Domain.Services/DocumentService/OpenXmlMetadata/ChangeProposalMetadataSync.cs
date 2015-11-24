using System;
using System.Linq.Expressions;
using System.Reflection;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadata
{
    /// <summary>
    /// Updates metadata between an OpenXML Word Processing document and the CMS data store.
    /// </summary>
    class ChangeProposalMetadataSync
    {
        /// <summary>
        /// The Change Proposal revision the document is.
        /// </summary>
        private readonly Revision m_revision;

        /// <summary>
        /// The Change Proposal object the revision is associated with.
        /// </summary>
        private ChangeProposal ChangeProposal
        {
            get { return m_revision.Document as ChangeProposal; }
        }

        /// <summary>
        /// The metadata of the OpenXML Word Processing document (.docx) file of the revision.
        /// </summary>
        private readonly ChangeProposalOpenXmlWordprocessingMetadataHandler m_openXmlMetadata;

        /// <summary>
        /// Creates a new metadata sync for Change Proposal documents.
        /// </summary>
        /// <param name="changeProposalRevision">The revision of the .docx document.</param>
        /// <param name="xmlHandler">Handler for the metadata in the .docx document.</param>
        public ChangeProposalMetadataSync(Revision changeProposalRevision,
            ChangeProposalOpenXmlWordprocessingMetadataHandler xmlHandler)
        {
            m_revision = changeProposalRevision;
            m_openXmlMetadata = xmlHandler;
        }

        /// <summary>
        /// Updates metadata between a OpenXML document and the CMS metadata.
        /// </summary>
        public void Sync()
        {
            UpdateMetadataProperty(ChangeProposal,
                changeProposal => changeProposal.Classification.Name,
                openXml => openXml.Classification,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            UpdateMetadataProperty(ChangeProposal,
                changeProposal => changeProposal.ConfigurationItem.Name,
                openXml => openXml.ConfigurationItemVersion,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            UpdateMetadataProperty(ChangeProposal,
                changeProposal => changeProposal.CoordinatedImplementationRequired,
                openXml => openXml.CoordinatedImplementation,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            UpdateMetadataProperty(m_revision,
                revision => revision.ApprovedDate,
                openXml => openXml.DocumentDate,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            UpdateMetadataProperty(m_revision,
                revision => revision.DocumentNumberForRevision,
                openXml => openXml.DocumentNumber,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            UpdateMetadataProperty(ChangeProposal,
                changeProposal => changeProposal.SubmittedTo().DocumentPrefix,
                openXml => openXml.Group,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            UpdateMetadataProperty(m_revision,
                revision => revision.Meeting.Number,
                openXml => openXml.Meeting,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            UpdateMetadataProperty(ChangeProposal,
                changeProposal => changeProposal.NatoEffectiveDate,
                openXml => openXml.NatoEffectiveDate,
                MetadataSourcePriority.PrioritiseCmsDataStoreProperty);

            UpdateMetadataProperty(ChangeProposal,
                changeProposal => changeProposal.Originator.Abbreviation,
                openXml => openXml.Originator,
                MetadataSourcePriority.PrioritiseCmsDataStoreProperty);

            UpdateMetadataProperty(ChangeProposal,
                changeProposal => changeProposal.Releasability.Name,
                openXml => openXml.Releasability,
                MetadataSourcePriority.PrioritiseCmsDataStoreProperty);

            UpdateMetadataProperty(m_revision,
                revision => revision.RevisionNumber,
                openXml => openXml.Revision,
                MetadataSourcePriority.PrioritiseCmsDataStoreProperty);

            m_openXmlMetadata.CommitChanges();
        }

        /// <summary>
        /// Updates metadata properties with values from each other.
        /// </summary>
        /// <typeparam name="TCmsModel">The type of model containing the CMS metadata property.</typeparam>
        /// <typeparam name="TProperty">The type of the metadata property.</typeparam>
        /// <param name="cmsModel">The model containing the metadata property in the CMS.</param>
        /// <param name="cmsProperty">The CMS metadata property.</param>
        /// <param name="openXmlProperty">The metadata property within the OpenXML document.</param>
        /// <param name="sourcePriority">Whether to prioritise the CMS or OpenXML metadata.</param>
        private void UpdateMetadataProperty<TCmsModel, TProperty>(TCmsModel cmsModel, Expression<Func<TCmsModel, TProperty>> cmsProperty,
            Func<ChangeProposalOpenXmlWordprocessingMetadataHandler, TProperty> openXmlProperty, MetadataSourcePriority sourcePriority)
            where TCmsModel : DataStoreEntityBase
        {
            var cmsPropertyExpression = (MemberExpression)cmsProperty.Body;
            var cmsPropertyInfo = (PropertyInfo)cmsPropertyExpression.Member;

            var cmsPropertyValue = (TProperty)cmsPropertyInfo.GetValue(cmsModel);
            var openXmlValue = openXmlProperty(m_openXmlMetadata);

            switch (sourcePriority)
            {
                case MetadataSourcePriority.AlwaysCmsDataStoreProperty:
                    openXmlValue = cmsPropertyValue;
                    break;

                case MetadataSourcePriority.PrioritiseCmsDataStoreProperty:
                    if (cmsPropertyValue != null) openXmlValue = cmsPropertyValue;
                    else cmsPropertyInfo.SetValue(cmsModel, openXmlValue);
                    break;

                case MetadataSourcePriority.PrioritiseDocumentProperty:
                    if (openXmlValue != null) cmsPropertyInfo.SetValue(cmsModel, openXmlValue);
                    else openXmlValue = cmsPropertyValue;
                    break;

                default:
                    throw new NotImplementedException("Metadata source priority is not implemented.");
            }
        }
    }
}
