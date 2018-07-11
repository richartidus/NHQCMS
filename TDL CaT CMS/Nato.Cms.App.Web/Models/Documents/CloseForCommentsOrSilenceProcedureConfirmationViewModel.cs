using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// View model for the confirmation modal to end a For Comments / Silence Procedure.
    /// </summary>
    public class CloseForCommentsOrSilenceProcedureConfirmationViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CloseForCommentsOrSilenceProcedureConfirmationViewModel"/> class.
        /// </summary>
        /// <param name="id">The Id of the <see cref="ImsDocument"/> to end the For Comments / Silence Procedure for.</param>
        public CloseForCommentsOrSilenceProcedureConfirmationViewModel(int id)
        {
            Id = id;
        }

        /// <summary>
        /// Gets or sets the Id of the <see cref="ImsDocument"/> to end the For Comments / Silence Procedure for.
        /// </summary>
        public int Id { get; set; }
    }
}