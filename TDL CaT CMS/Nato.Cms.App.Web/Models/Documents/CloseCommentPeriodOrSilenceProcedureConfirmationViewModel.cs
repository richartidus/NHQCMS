using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// View model for the confirmation modal to end a Comment Period / Silence Procedure.
    /// </summary>
    public class CloseCommentPeriodOrSilenceProcedureConfirmationViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CloseCommentPeriodOrSilenceProcedureConfirmationViewModel"/> class.
        /// </summary>
        /// <param name="id">The Id of the <see cref="ImsDocument"/> to end the Comment Period / Silence Procedure for.</param>
        public CloseCommentPeriodOrSilenceProcedureConfirmationViewModel(int id)
        {
            Id = id;
        }

        /// <summary>
        /// Gets or sets the Id of the <see cref="ImsDocument"/> to end the Comment Period / Silence Procedure for.
        /// </summary>
        public int Id { get; set; }
    }
}