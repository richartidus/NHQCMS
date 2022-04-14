using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Converters
{
    /// <summary>
    /// Responsible for converting Change Proposal from domain to view model
    /// </summary>
    public class ChangeProposalModelConverter
    {
        /// <summary>
        /// Converts from domain model to view model
        /// </summary>
        /// <param name="changeProposal">Domain model to convert</param>
        /// <returns>Converted view model</returns>
        public CheckableListTableChangeProposalExtensionViewModel ToViewModel(ChangeProposal changeProposal)
        {
            var viewModel = new CheckableListTableChangeProposalExtensionViewModel()
            {
                Id = changeProposal.Id,
                Label = changeProposal.Title,
                ChangeProposalNumber = changeProposal.DocumentName,
                DocumentSection = changeProposal.CurrentSectionLetter()
            };
            return viewModel;
        }
    }
}