using System;
using System.Linq.Expressions;
using System.Reflection;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization
{
    /// <summary>
    /// Updates metadata between the CMS data store and an OpenXML document.
    /// </summary>
    /// <typeparam name="TMetadataHandler">The type of metadata handler for the OpenXML document.</typeparam>
    public abstract class BaseMetadataSync<TMetadataHandler> : IMetadataSync
        where TMetadataHandler : BaseOpenXmlWordprocessingMetadataHandler
    {
        /// <summary>
        /// The CMS revision model for the document.
        /// </summary>
        protected readonly Revision Revision;

        /// <summary>
        /// The OpenXML metadata handler to use when updating the OpenXML document.
        /// </summary>
        protected readonly TMetadataHandler OpenXmlWordprocessingMetadataHandler;

        /// <summary>
        /// Creates a base metadata sync which updates the metadata shared by all documents.
        /// </summary>
        /// <param name="revision">The CMS revision model to be updated.</param>
        /// <param name="openXmlWordprocessingMetadataHandler">The handler to use when updating the OpenXML document.</param>
        protected BaseMetadataSync(Revision revision, TMetadataHandler openXmlWordprocessingMetadataHandler)
        {
            Revision = revision;
            OpenXmlWordprocessingMetadataHandler = openXmlWordprocessingMetadataHandler;
        }

        /// <summary>
        /// Updates metadata between a OpenXML document and the CMS metadata.
        /// </summary>
        public void Sync()
        {
            var associatedDocument = Revision.Document;
            var assignedClassification = Revision.Classification;
            var assignedReleasability = Revision.Releasability;

            UpdateMetadataProperty(associatedDocument,
                document => document.Title,
                openXml => openXml.Title,
                MetadataSourcePriority.PrioritiseDocumentProperty);

            UpdateMetadataProperty(assignedClassification,
                classification => classification.Name,
                openXml => openXml.Classification,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            UpdateMetadataProperty(Revision,
                revision => revision.ApprovedDate,
                openXml => openXml.DocumentDate,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            UpdateMetadataProperty(assignedReleasability,
                releasability => releasability.Name,
                openXml => openXml.Releasability,
                MetadataSourcePriority.AlwaysCmsDataStoreProperty);

            SyncAdditionalMetadata();

            OpenXmlWordprocessingMetadataHandler.CommitChanges();
        }

        /// <summary>
        /// Updates additional metadata on top of the base classes metadata.
        /// </summary>
        protected abstract void SyncAdditionalMetadata();

        /// <summary>
        /// Updates a metadata property with the passed value.
        /// </summary>
        /// <typeparam name="TTarget">The type of the object being updated with the passed value.</typeparam>
        /// <typeparam name="TProperty">The type of the value being updated.</typeparam>
        /// <param name="value">The value that the metadata property will be set to.</param>
        /// <param name="targetObject">The object to set the metadata property on.</param>
        /// <param name="targetProperty">The property of the target object to update with the value.</param>
        protected void UpdateStaticMetadata<TTarget, TProperty>
            (TProperty value, TTarget targetObject, Expression<Func<TTarget, TProperty>> targetProperty)
        {
            var targetPropertyExpression = (MemberExpression)targetProperty.Body;
            var targetPropertyInfo = (PropertyInfo)targetPropertyExpression.Member;

            targetPropertyInfo.SetValue(targetObject, value);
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
        protected void UpdateMetadataProperty<TCmsModel, TProperty>(TCmsModel cmsModel, Expression<Func<TCmsModel, TProperty>> cmsProperty,
            Func<TMetadataHandler, TProperty> openXmlProperty, MetadataSourcePriority sourcePriority)
            where TCmsModel : DataStoreEntityBase
        {
            var cmsPropertyExpression = (MemberExpression)cmsProperty.Body;
            var cmsPropertyInfo = (PropertyInfo)cmsPropertyExpression.Member;

            var cmsPropertyValue = (TProperty)cmsPropertyInfo.GetValue(cmsModel, null);
            var openXmlValue = openXmlProperty(OpenXmlWordprocessingMetadataHandler);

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
