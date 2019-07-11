using System;
using System.Linq.Expressions;
using System.Reflection;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Syncs
{
    /// <summary>
    /// Base implementation required by all metadata sync classes.
    /// </summary>
    /// <typeparam name="TMetadataHandler">Type of handler to use when working with metadata.</typeparam>
    internal abstract class BaseMetadataSync<TMetadataHandler> : IMetadataSync
        where TMetadataHandler : BaseMetadata
    {
        /// <summary>
        /// The string used by string.Format when formatting the releasability name.
        /// </summary>
        private const string ReleasabilityFormatString = "Releasable to {0}";

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseMetadataSync{TMetadataHandler}"/> class.
        /// </summary>
        /// <param name="revision">The CMS <see cref="Revision"/> model to be updated.</param>
        /// <param name="metadataHandler">The handler to use when updating the document.</param>
        protected BaseMetadataSync(Revision revision, TMetadataHandler metadataHandler)
        {
            Revision = revision;
            MetadataHandler = metadataHandler;
        }

        /// <summary>
        /// Gets the metadata handler to use when updating the document.
        /// </summary>
        protected TMetadataHandler MetadataHandler { get; }

        /// <summary>
        /// Gets the CMS <see cref="Revision"/> model for the document.
        /// </summary>
        protected Revision Revision { get; }

        /// <summary>
        /// Updates metadata between an document and the CMS metadata.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS properties.</param>
        public void Sync(bool prioritizeCms = false)
        {
            try
            {
                var associatedDocument = Revision.Document;

                SyncMetadataProperty(
                    associatedDocument,
                    document => document.Title,
                    handler => handler.Title,
                    GetMetadataSourcePriority(SyncTitleMetadataSourcePriority(), prioritizeCms));

                SetMetadataProperty(
                    GetClassification(),
                    MetadataHandler,
                    handler => handler.Classification);

                SetMetadataProperty(
                    Revision.ApprovedDate ?? DateTime.UtcNow,
                    MetadataHandler,
                    handler => handler.DocumentDate);

                SetMetadataProperty(
                    DateTime.UtcNow,
                    MetadataHandler,
                    handler => handler.CreatedDate);

                SetMetadataProperty(
                    GetReleasability(),
                    MetadataHandler,
                    handler => handler.Releasability);

                SyncAdditionalMetadata(prioritizeCms);

                MetadataHandler.CommitChanges();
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
        /// Gets the classification string to display in headers.
        /// </summary>
        /// <returns>String to display in headers.</returns>
        protected string GetClassification()
        {
            // Default to showing the name of the Classification.
            var classification = Revision.Classification.Name;

            if (ClassificationIsPublic(Revision))
            {
                // The Public classification is not shown in documents, so show nothing.
                // Because the SharePoint Content Type for documents requires the Classification field to be populated,
                // set it to a white-space character to work around the required validation.
                classification = "‪‪ ";
            }

            return classification;
        }

        /// <summary>
        /// Retrieve the metadata priority, enforcing <see cref="MetadataSourcePriority.AlwaysCmsDataStoreProperty"/>
        /// if required.
        /// </summary>
        /// <param name="defaultPriority">The priority to use if forcing of priority has not been set.</param>
        /// <param name="forceCmsPriority">
        /// Force the <see cref="MetadataSourcePriority.AlwaysCmsDataStoreProperty"/>.
        /// </param>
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
        /// <param name="handlerProperty">The metadata property within the document.</param>
        /// <param name="sourcePriority">Whether to prioritise the CMS or document metadata.</param>
        protected void SyncMetadataProperty<TCmsModel, TProperty>(
            TCmsModel cmsModel,
            Expression<Func<TCmsModel, TProperty>> cmsProperty,
            Expression<Func<TMetadataHandler, TProperty>> handlerProperty,
            MetadataSourcePriority sourcePriority)
        {
            var cmsPropertyExpression = (MemberExpression)cmsProperty.Body;
            var cmsPropertyInfo = (PropertyInfo)cmsPropertyExpression.Member;
            var cmsPropertyValue = (TProperty)cmsPropertyInfo.GetValue(cmsModel);

            var handlerPropertyExpression = default(MemberExpression);
            if (handlerProperty.Body is UnaryExpression)
            {
                handlerPropertyExpression = (MemberExpression)((UnaryExpression)handlerProperty.Body).Operand;
            }
            else
            {
                handlerPropertyExpression = (MemberExpression)handlerProperty.Body;
            }

            var handlerPropertyInfo = (PropertyInfo)handlerPropertyExpression.Member;
            var handlerValue = (TProperty)handlerPropertyInfo.GetValue(MetadataHandler);

            switch (sourcePriority)
            {
                case MetadataSourcePriority.AlwaysCmsDataStoreProperty:
                    handlerPropertyInfo.SetValue(MetadataHandler, cmsPropertyValue);
                    break;

                case MetadataSourcePriority.PrioritiseCmsDataStoreProperty:
                    if (cmsPropertyValue != null)
                    {
                        handlerPropertyInfo.SetValue(MetadataHandler, cmsPropertyValue);
                    }
                    else
                    {
                        cmsPropertyInfo.SetValue(cmsModel, handlerValue);
                    }

                    break;

                case MetadataSourcePriority.PrioritiseDocumentProperty:
                    if (handlerValue != null)
                    {
                        cmsPropertyInfo.SetValue(cmsModel, handlerValue);
                    }
                    else
                    {
                        handlerPropertyInfo.SetValue(MetadataHandler, cmsPropertyValue);
                    }

                    break;

                default:
                    throw new NotImplementedException("Metadata source priority is not implemented.");
            }
        }

        /// <summary>
        /// Gets the direction to sync the Title metadata in.
        /// </summary>
        /// <returns>Source priority to get title metadata from.</returns>
        private MetadataSourcePriority SyncTitleMetadataSourcePriority()
        {
            // By default sync the CMS title to the document title.
            var titleSyncPriority = MetadataSourcePriority.PrioritiseCmsDataStoreProperty;

            if (Revision.RevisionNumber == 0)
            {
                // If Revision 0 allow syncing title from document to CMS instead (Rev 1 onwards title cannot be changed from document).
                titleSyncPriority = MetadataSourcePriority.PrioritiseDocumentProperty;
            }

            return titleSyncPriority;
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
        /// Checks if a revisions classification is the "Public" classification.
        /// </summary>
        /// <param name="revision">The revision to check the classification of.</param>
        /// <returns>True if the classification is Public, otherwise false.</returns>
        private static bool ClassificationIsPublic(Revision revision)
        {
            return string.Equals(
                revision.Classification.Name,
                Classification.PublicName,
                StringComparison.OrdinalIgnoreCase);
        }
    }
}
