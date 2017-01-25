using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Services.DocumentService.FileStates;

namespace Nato.Cms.App.Web.Models.MissingFile
{
    public class RevisionFileStatesViewModel
    {
        public RevisionFileStatesViewModel(MissingFileStates missingfileStates)
        {
            FileStates = missingfileStates.RevisionsMissingFiles.Select(
                revisionFileState => new RevisionFileStateViewModel(revisionFileState));

            RemainingPublishedFiles = missingfileStates.RemainingPublishedFileNames;
            RemainingDraftFiles = missingfileStates.RemainingDraftFileNames;
        }

        public IEnumerable<string> RemainingPublishedFiles { get; }

        public IEnumerable<string> RemainingDraftFiles { get; }

        public IEnumerable<RevisionFileStateViewModel> FileStates { get; }
    }
}