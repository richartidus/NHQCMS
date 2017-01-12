using System;
using System.Linq.Expressions;
using System.Reflection;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.OpenXmlMetadataHandlers;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.Sync;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.Syncs
{
    /// <summary>
    /// Base implementation required by all metadata sync classes.
    /// </summary>
    /// <typeparam name="TMetadataHandler">Type of handler to use when working with metadata.</typeparam>
    internal abstract class BaseMetadataSync<TMetadataHandler> : IMetadataSync
        where TMetadataHandler : OpenXmlPackageMetadataHandler
    {
        /// <summary>
        /// The string used by string.Format when formatting the releasability name.
        /// </summary>
        private const string ReleasabilityFormatString = "Releasable to {0}";

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseMetadataSync{TMetadataHandler}"/> class.
        /// </summary>
        /// <param name="revision">The CMS <see cref="Revision"/> model to be updated.</param>
        /// <param name="openXmlMetadataHandler">The handler to use when updating the OpenXML document.</param>
        protected BaseMetadataSync(Revision revision, TMetadataHandler openXmlMetadataHandler)
        {
            Revision = revision;
            OpenXmlMetadataHandler = openXmlMetadataHandler;
        }

        /// <summary>
        /// Gets the OpenXML metadata handler to use when updating the OpenXML document.
        /// </summary>
        protected TMetadataHandler OpenXmlMetadataHandler { get; }

        /// <summary>
        /// Gets the CMS <see cref="Revision"/> model for the document.
        /// </summary>
        protected Revision Revision { get; }

        /// <summary>
        /// Updates metadata between an OpenXML document and the CMS metadata.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS properties.</param>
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
                    OpenXmlMetadataHandler,
                    openXml => openXml.DocumentDate);

                SetMetadataProperty(
                    GetReleasability(),
                    OpenXmlMetadataHandler,
                    openXml => openXml.Releasability);

                SyncAdditionalMetadata();

                OpenXmlMetadataHandler.CommitChanges();
            }
            catch (Exception exception)
            {
                throw new MetadataSyncException(exception);
            }
        }

        /// <summary>
        /// Updates additional metadata on top of the base class's metadata.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS.</param>
        protected abstract void SyncAdditionalMetadata(bool prioritizeCms = false);

        /// <summary>
        /// Gets the releasability string to display in headers.
        /// </summary>
        /// <returns>String to display in headers.</returns>
        protected string GetReleasability()
        {
            var releasability = string.Empty;

            if (!ReleasabilityIsNone(Revision))
            {
                releasability = string.Format(ReleasabilityFormatString, Revision.Releasability.DisplayName);
            }

            return releasability;
        }

        /// <summary>
        /// Retrieve the metadata priority, enforcing <see cref="MetadataSourcePriority.AlwaysCmsDataStoreProperty"/>
        /// if required.
        /// </summary>
        /// <param name="defaultPriority">The priority to use if forcing of priority has not been set.</param>
        /// <param name="forceCmsPriority">Force the <see cref="MetadataSourcePriority.AlwaysCmsDataStoreProperty"/>.</param>
        /// <returns>
        /// The correct metadata priority, forcing <see cref="MetadataSourcePriority.AlwaysCmsDataStoreProperty"/>
        /// where necessary.
        /// </returns>
        protected MetadataSourcePriority GetMetadataSourcePriority(
            MetadataSourcePriority defaultPriority, bool forceCmsPriority = false)
        {
            return forceCmsPriority ? MetadataSourcePriority.AlwaysCmsDataStoreProperty : defaultPriority;
        }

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
            var openXmlValue = (TProperty)openXmlPropertyInfo.GetValue(OpenXmlMetadataHandler);

            switch (sourcePriority)
            {
                case MetadataSourcePriority.AlwaysCmsDataStoreProperty:
                    openXmlPropertyInfo.SetValue(OpenXmlMetadataHandler, cmsPropertyValue);
                    break;

                case MetadataSourcePriority.PrioritiseCmsDataStoreProperty:
                    if (cmsPropertyValue != null)
                    {
                        openXmlPropertyInfo.SetValue(OpenXmlMetadataHandler, cmsPropertyValue);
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
                        openXmlPropertyInfo.SetValue(OpenXmlMetadataHandler, cmsPropertyValue);
                    }

                    break;

                default:
                    throw new NotImplementedException("Metadata source priority is not implemented.");
            }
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
    }
}
