using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.WordprocessingMetadataSync;
using Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes;

namespace Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers.GeneralDocumentMappers
{
    /// <summary>
    /// SharePoint mapper for the <see cref="GeneralDocument"/> content type.
    /// </summary>
    public class GeneralDocumentMapper : IMetadataSync
    {
        /// <summary>
        /// The string used by string.Format when formatting the releasability name.
        /// </summary>
        private const string ReleasabilityFormatString = "Releasable to {0}";

        /// <summary>
        /// Revision to retrieve data from.
        /// </summary>
        private readonly Revision _revision;

        /// <summary>
        /// The instance of the content type to update the metadata of.
        /// </summary>
        private GeneralDocumentContentType _contentType;

        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralDocumentMapper"/> class.
        /// </summary>
        /// <param name="revision">Revision to get data from.</param>
        /// <param name="contentType">The instance of a content type to update.</param>
        public GeneralDocumentMapper(Revision revision, GeneralDocumentContentType contentType)
        {
            _revision = revision;
            _contentType = contentType;
        }

        /// <summary>
        /// Gets document that is being mapped.
        /// </summary>
        private GeneralDocument Document => _revision.Document as GeneralDocument;

        /// <summary>
        /// Updates the metadata of the content type instance this mapper is for.
        /// </summary>
        /// <param name="prioritizeCms">Boolean value indicating to prioritize the CMS.</param>
        public void Sync(bool prioritizeCms = false)
        {
            _contentType.Classification = _revision.Classification.Name;
            _contentType.DocumentDate = _revision.ApprovedDate ?? DateTime.UtcNow;
            _contentType.DocumentNumber = _revision.DocumentNumberForRevision;
            _contentType.Revision = _revision.RevisionNumber;
            _contentType.Originator = _revision.Document.Originator.Abbreviation;
            _contentType.Group = Document.Group.DocumentPrefix;
            _contentType.Title = _revision.Document.Title;

            if (!ReleasabilityIsNone(_revision))
            {
                _contentType.Releasability = string.Format(
                    ReleasabilityFormatString,
                    _revision.Releasability.DisplayName);
            }

            _contentType.CommitChanges();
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
