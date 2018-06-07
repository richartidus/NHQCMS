using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.App.Web.Models.Collaborations
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExtendCollaborationViewModel"/> class.
    /// </summary>
    public class ExtendCollaborationViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ExtendCollaborationViewModel"/> class.
        /// </summary>
        /// <param name="id">The Id of the document collaboration.</param>
        public ExtendCollaborationViewModel(int id)
        {
            Id = id;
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
        public DateTime NewExpiryDate { get; set; }
    }
}
