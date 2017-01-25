using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Services.DocumentService.FileStates;

namespace Nato.Cms.App.Web.Models.MissingFile
{
    /// <summary>
    /// View model for <see cref="MissingFileStates"/>.
    /// </summary>
    public class MissingFileStatesViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MissingFileStatesViewModel"/> class.
        /// </summary>
        /// <param name="missingfileStates">Details to create view model from.</param>
        public MissingFileStatesViewModel(MissingFileStates missingfileStates)
        {
            RevisionsMissingFiles = missingfileStates.RevisionsMissingFiles
                .Select(revisionFileState => new RevisionFileStateViewModel(revisionFileState))
                .OrderBy(viewModel => viewModel.DocumentNumber);

            RemainingPublishedFileNames = missingfileStates.RemainingPublishedFileNames.OrderBy(fileName => fileName);
            RemainingDraftFileNames = missingfileStates.RemainingDraftFileNames.OrderBy(fileName => fileName);
        }

        /// <summary>
        /// Gets the view models containing file state information.
        /// </summary>
        public IEnumerable<RevisionFileStateViewModel> RevisionsMissingFiles { get; }

        /// <summary>
        /// Gets a list of file names that are in published SharePoint lists but do not have an entry in the CMS.
        /// </summary>
        public IEnumerable<string> RemainingPublishedFileNames { get; }

        /// <summary>
        /// Gets a list of file names that are in draft SharePoint lists but do not have an entry in the CMS.
        /// </summary>
        public IEnumerable<string> RemainingDraftFileNames { get; }
    }
}