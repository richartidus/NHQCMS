using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.WordprocessingMetadataSync
{
    /// <summary>
    /// Updates metadata between the CMS data store and an OpenXML document.
    /// </summary>
    /// <typeparam name="TMetadataHandler">The type of metadata handler for the OpenXML document.</typeparam>
    internal abstract class BaseWordprocessingMetadataSync<TMetadataHandler> : IMetadataSync
        where TMetadataHandler : BaseOpenXmlWordprocessingMetadataHandler
    {
        /// <summary>
        /// The string used by string.Format when formatting the releasability name.
        /// </summary>
        private const string RELEASABILITY_FORMAT_STRING = "Releasable to {0}";

        /// <summary>
        /// The OpenXML metadata handler to use when updating the OpenXML document.
        /// </summary>
        protected readonly TMetadataHandler OpenXmlWordprocessingMetadataHandler;

        /// <summary>
        /// The CMS revision model for the document.
        /// </summary>
        protected readonly Revision Revision;

        /// <summary>
        /// Creates a base metadata sync which updates the metadata shared by all documents.
        /// </summary>
        /// <param name="revision">The CMS revision model to be updated.</param>
        /// <param name="openXmlWordprocessingMetadataHandler">The handler to use when updating the OpenXML document.</param>
        protected BaseWordprocessingMetadataSync(Revision revision, TMetadataHandler openXmlWordprocessingMetadataHandler)
        {
            Revision = revision;
            OpenXmlWordprocessingMetadataHandler = openXmlWordprocessingMetadataHandler;
        }

        /// <summary>
        /// Updates metadata between a OpenXML document and the CMS metadata.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS properties.</param>
        /// <exception cref="MetadataSyncException">Thrown if the sync fails.</exception>
        public void Sync(bool prioritizeCms = false)
        {
            try
            {
                var associatedDocument = Revision.Document;
                var assignedClassification = Revision.Classification;

                SyncMetadataProperty(
                    associatedDocument,
                    document => document.Title,
                    openXml => openXml.Title,
                    GetMetadataSourcePriority(MetadataSourcePriority.PrioritiseDocumentProperty, prioritizeCms));

                SyncMetadataProperty(
                    assignedClassification,
                    classification => classification.Name,
                    openXml => openXml.Classification,
                    GetMetadataSourcePriority(MetadataSourcePriority.AlwaysCmsDataStoreProperty, prioritizeCms));

                SetMetadataProperty(
                    Revision.ApprovedDate ?? DateTime.UtcNow,
                    OpenXmlWordprocessingMetadataHandler,
                    openXml => openXml.DocumentDate);

                SetMetadataProperty(
                    GetReleasability(),
                    OpenXmlWordprocessingMetadataHandler,
                    openXml => openXml.Releasability);

                SyncAdditionalMetadata();

                OpenXmlWordprocessingMetadataHandler.CommitChanges();
            }
            catch (Exception exception)
            {
                throw new MetadataSyncException(exception);
            }
        }

        /// <summary>
        /// Gets the releasability string to display in headers.
        /// </summary>
        /// <returns>String to display in headers.</returns>
        private string GetReleasability()
        {
            var releasability = string.Empty;

            if (!ReleasabilityIsNone(Revision))
            {
                releasability = string.Format(RELEASABILITY_FORMAT_STRING, Revision.Releasability.DisplayName);
            }

            return releasability;
        }

        /// <summary>
        /// Retrieve the metadata priority, enforcing <see cref="MetadataSourcePriority.AlwaysCmsDataStoreProperty"/> if
        /// required.
        /// </summary>
        /// <param name="defaultPriority">The priority to use if forcing of priority has not been set.</param>
        /// <param name="forceCmsPriority">Force the <see cref="MetadataSourcePriority.AlwaysCmsDataStoreProperty"/>.</param>
        /// <returns>
        /// The correct metadata priority, forcing <see cref="MetadataSourcePriority.AlwaysCmsDataStoreProperty"/>
        /// where necessary.
        /// </returns>
        protected MetadataSourcePriority GetMetadataSourcePriority (MetadataSourcePriority defaultPriority, bool forceCmsPriority = false)
        {
            return forceCmsPriority ? MetadataSourcePriority.AlwaysCmsDataStoreProperty : defaultPriority;
        }

        /// <summary>
        /// Checks if a revisions releasability is the "None" releasability.
        /// </summary>
        /// <param name="revision">The revision to check the releasability of.</param>
        /// <returns>True if the releasability is None, false otherwise.</returns>
        private static bool ReleasabilityIsNone(Revision revision)
        {
            return string.Equals(
                revision.Releasability.DisplayName,
                Releasability.NoneReleasabilityName,
                StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Updates additional metadata on top of the base classes metadata.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS.</param>
        protected abstract void SyncAdditionalMetadata(bool prioritizeCms = false);

        /// <summary>
        /// Updates a metadata property with the passed value.
        /// </summary>
        /// <typeparam name="TTarget">The type of the object being updated with the passed value.</typeparam>
        /// <typeparam name="TProperty">The type of the value being updated.</typeparam>
        /// <param name="value">The value that the metadata property will be set to.</param>
        /// <param name="targetObject">The object to set the metadata property on.</param>
        /// <param name="targetProperty">The property of the target object to update with the value.</param>
        protected void SetMetadataProperty<TTarget, TProperty>(
            TProperty value, TTarget targetObject, Expression<Func<TTarget, TProperty>> targetProperty)
        {
            var targetPropertyExpression = (MemberExpression)targetProperty.Body;
            var targetPropertyInfo = (PropertyInfo)targetPropertyExpression.Member;

            targetPropertyInfo.SetValue(targetObject, value);
        }

        /// <summary>
        /// Updates a metadata property with the passed value only if it is currently null.
        /// </summary>
        /// <typeparam name="TTarget">The type of the object being updated with the passed value.</typeparam>
        /// <typeparam name="TProperty">The type of the value being updated.</typeparam>
        /// <param name="value">The value that the metadata property will be set to.</param>
        /// <param name="targetObject">The object to set the metadata property on.</param>
        /// <param name="targetProperty">The property of the target object to update with the value.</param>
        protected void SetMetadataPropertyIfNull<TTarget, TProperty>(
            TProperty value, TTarget targetObject, Expression<Func<TTarget, TProperty>> targetProperty)
        {
            var targetPropertyExpression = (MemberExpression)targetProperty.Body;
            var targetPropertyInfo = (PropertyInfo)targetPropertyExpression.Member;
            var targetPropertyValue = (TProperty)targetPropertyInfo.GetValue(targetObject);

            if (targetPropertyValue == null)
            {
                targetPropertyInfo.SetValue(targetObject, value);
            }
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
        protected void SyncMetadataProperty<TCmsModel, TProperty>(
            TCmsModel cmsModel,
            Expression<Func<TCmsModel, TProperty>> cmsProperty,
            Expression<Func<TMetadataHandler, TProperty>> openXmlProperty,
            MetadataSourcePriority sourcePriority)
        {
            var cmsPropertyExpression = (MemberExpression)cmsProperty.Body;
            var cmsPropertyInfo = (PropertyInfo)cmsPropertyExpression.Member;
            var cmsPropertyValue = (TProperty)cmsPropertyInfo.GetValue(cmsModel);

            var openXmlPropertyExpression = default(MemberExpression);
            if (openXmlProperty.Body is UnaryExpression)
            {
                openXmlPropertyExpression = (MemberExpression)((UnaryExpression)openXmlProperty.Body).Operand;
            }
            else
            {
                openXmlPropertyExpression = (MemberExpression)openXmlProperty.Body;
            }

            var openXmlPropertyInfo = (PropertyInfo)openXmlPropertyExpression.Member;
            var openXmlValue = (TProperty)openXmlPropertyInfo.GetValue(OpenXmlWordprocessingMetadataHandler);

            switch (sourcePriority)
            {
                case MetadataSourcePriority.AlwaysCmsDataStoreProperty:
                    openXmlPropertyInfo.SetValue(OpenXmlWordprocessingMetadataHandler, cmsPropertyValue);
                    break;

                case MetadataSourcePriority.PrioritiseCmsDataStoreProperty:
                    if (cmsPropertyValue != null)
                    {
                        openXmlPropertyInfo.SetValue(OpenXmlWordprocessingMetadataHandler, cmsPropertyValue);
                    }
                    else
                    {
                        cmsPropertyInfo.SetValue(cmsModel, openXmlValue);
                    }

                    break;

                case MetadataSourcePriority.PrioritiseDocumentProperty:
                    if (openXmlValue != null)
                    {
                        cmsPropertyInfo.SetValue(cmsModel, openXmlValue);
                    }
                    else
                    {
                        openXmlPropertyInfo.SetValue(OpenXmlWordprocessingMetadataHandler, cmsPropertyValue);
                    }

                    break;

                default:
                    throw new NotImplementedException("Metadata source priority is not implemented.");
            }
        }

        /// <summary>
        /// Sets the value of a content control in a document. Also removes any placeholders from the control.
        /// </summary>
        /// <param name="document">The document containing the content control to change.</param>
        /// <param name="controlTag">The Tag property of the content control to change.</param>
        /// <param name="newContent">The new SdtContentBlock to use for the content control.</param>
        protected static void SetContentControlBlockValue(
            WordprocessingDocument document,
            string controlTag,
            SdtContentBlock newContent)
        {
            var sdtBlocks = document.MainDocumentPart.Document.Descendants<SdtBlock>();
            var controlBlock = sdtBlocks.FirstOrDefault(
                block => block.SdtProperties.GetFirstChild<Tag>().Val.Value == controlTag);
            if (controlBlock != null)
            {
                controlBlock.SdtContentBlock = newContent;
                RemovePlaceholders(controlBlock);
            }
        }

        /// <summary>
        /// Sets the value of a content control in a document. Also removes any placeholders from the control.
        /// </summary>
        /// <param name="document">The document containing the content control to change.</param>
        /// <param name="controlTag">The Tag property of the content control to change.</param>
        /// <param name="newContent">The new SdtContentRun to use for the content control.</param>
        protected static void SetContentControlRunValue(
            WordprocessingDocument document,
            string controlTag,
            SdtContentRun newContent)
        {
            var sdtRuns = document.MainDocumentPart.Document.Descendants<SdtRun>();
            var controlRun = sdtRuns.FirstOrDefault(
                run => run.SdtProperties.GetFirstChild<Tag>().Val.Value == controlTag);
            if (controlRun != null)
            {
                controlRun.SdtContentRun = newContent;
                RemovePlaceholders(controlRun);
            }
        }

        /// <summary>
        /// Removes any ShowingPlaceholder elements from the passed element or it's descendants.
        /// </summary>
        /// <param name="element">The element to remove w:showingPlcHdr tags from.</param>
        private static void RemovePlaceholders(OpenXmlElement element)
        {
            var placeholderElements = element.Descendants<ShowingPlaceholder>();
            foreach (var placeholderElement in placeholderElements)
            {
                placeholderElement.Remove();
            }
        }
    }
}
