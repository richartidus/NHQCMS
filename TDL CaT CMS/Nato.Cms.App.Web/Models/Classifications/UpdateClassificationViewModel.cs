using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Classifications
{
    /// <summary>
    /// View model for updating existing <see cref="Classification"/> entities.
    /// </summary>
    public class UpdateClassificationViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateClassificationViewModel"/> class.
        /// </summary>
        /// <param name="classification">Domain model to be updated.</param>
        public UpdateClassificationViewModel(Classification classification)
        {
            if (classification == null)
            {
                throw new ArgumentNullException(nameof(classification));
            }

            Id = classification.Id;
            Name = classification.Name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateClassificationViewModel"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for MVC model binding.</remarks>
        public UpdateClassificationViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the ID of the <see cref="Classification"/> to update.
        /// </summary>
        [Required]
        public int? Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the <see cref="Classification"/>.
        /// </summary>
        [Required]
        [MaxLength(60, ErrorMessage = "Cannot update classification with a name longer than 60 characters")]
        public string Name { get; set; }
    }
}
