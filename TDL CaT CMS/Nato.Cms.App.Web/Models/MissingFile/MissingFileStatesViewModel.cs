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
                .OrderBy(viewModel => viewModel.RevisionDocumentNumber);
        }

        /// <summary>
        /// Gets the view models containing file state information.
        /// </summary>
        public IEnumerable<RevisionFileStateViewModel> RevisionsMissingFiles { get; }
    }
}