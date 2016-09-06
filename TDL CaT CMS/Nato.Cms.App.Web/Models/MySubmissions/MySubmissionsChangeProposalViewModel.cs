using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.MySubmissions
{
    /// <summary>
    /// Represents a <see cref="ChangeProposal"/> submitted by the current user.
    /// </summary>
    public class MySubmissionsChangeProposalViewModel : MySubmissionsDocumentViewModelBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MySubmissionsChangeProposalViewModel"/> class.
        /// </summary>
        /// <param name="changeProposal">Change proposal that the view model represents.</param>
        /// <param name="checkedOutTo">user that the document is checked out to.</param>
        public MySubmissionsChangeProposalViewModel(ChangeProposal changeProposal, User checkedOutTo)
            : base(checkedOutTo)
        {
            ChangeProposal = changeProposal;
        }

        /// <summary>
        /// Gets or sets the Change Proposal that the view model represents.
        /// </summary>
        public ChangeProposal ChangeProposal { get; set; }
    }
}