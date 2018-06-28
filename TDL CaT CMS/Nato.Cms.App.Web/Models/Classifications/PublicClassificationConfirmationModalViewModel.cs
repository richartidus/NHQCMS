using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Classifications
{
    /// <summary>
    /// View model for the public <see cref="Classification"/> confirmation modal.
    /// </summary>
    public class PublicClassificationConfirmationModalViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PublicClassificationConfirmationModalViewModel"/> class.
        /// </summary>
        /// <param name="itemSubject">The <see cref="ClassificationSubject"/> to set.</param>
        public PublicClassificationConfirmationModalViewModel(ClassificationSubject itemSubject)
        {
            ItemSubject = itemSubject;
        }

        /// <summary>
        /// Gets or sets the context of the <see cref="Classification"/> being chosen.
        /// </summary>
        public ClassificationSubject ItemSubject { get; protected set; }
    }
}