using Nato.Cms.Domain.Services.DocumentService.FileStates;

namespace Nato.Cms.App.Web.Models.MissingFile
{
    public class RevisionFileStateViewModel
    {
        public RevisionFileStateViewModel(RevisionFileState revisionFileState)
        {
            Id = revisionFileState.Revision.Id;
            DocumentId = revisionFileState.Revision.Document.Id;
            DocumentNumber = revisionFileState.Revision.DocumentNumberForRevision;

            HasDraftDatabase = revisionFileState.HasDraftDatabase;
            HasDraftFile = revisionFileState.HasDraftFile;

            HasPublishedDatabase = revisionFileState.HasPublishedDatabase;
            HasPublishedFile = revisionFileState.HasPublishedFile;

            HasPublishedOriginalDatabase = revisionFileState.HasPublishedOriginalDatabase;
            HasPublishedOriginalFile = revisionFileState.HasPublishedOriginalFile;
        }

        public int Id { get; }

        public int DocumentId { get; }

        public string DocumentNumber { get; }

        public bool HasDraftDatabase { get; }

        public bool HasDraftFile { get; }

        public bool HasPublishedDatabase { get; }

        public bool HasPublishedFile { get; }

        public bool HasPublishedOriginalDatabase { get; }

        public bool HasPublishedOriginalFile { get; }
    }
}
