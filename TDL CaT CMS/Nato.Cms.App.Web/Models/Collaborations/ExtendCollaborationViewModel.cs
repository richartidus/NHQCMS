using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.App.Web.Models.Collaborations
{
    /// <summary>
    /// View model used when extending a <see cref="DocumentCollaboration"/>.
    /// </summary>
    public class ExtendCollaborationViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ExtendCollaborationViewModel"/> class.
        /// </summary>
        /// <param name="documentCollaboration">Collaboration to be extended.</param>
        public ExtendCollaborationViewModel(DocumentCollaboration documentCollaboration)
        {
            if (documentCollaboration == null)
            {
                throw new ArgumentNullException(nameof(documentCollaboration));
            }

            Id = documentCollaboration.Id;

            // Default new expiry date to the next day.
            NewTargetEndDate = documentCollaboration.TargetEndDate.AddDays(1);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExtendCollaborationViewModel"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor required by MVC.</remarks>
        public ExtendCollaborationViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the Id of the <see cref="DocumentCollaboration"/> to extend.
        /// </summary>
        [Required]
        public int? Id { get; set; }

        /// <summary>
        /// Gets or sets the new expiry date of the <see cref="DocumentCollaboration"/>.
        /// </summary>
        [Required]
        [DisplayName("New Expiry Date")]
        [DataType(DataType.Date)]
        public DateTime NewTargetEndDate { get; set; }
    }
}
