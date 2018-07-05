using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model representing the details of a <see cref="Classification"/>.
    /// </summary>
    public class ClassificationViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ClassificationViewModel"/> class.
        /// </summary>
        /// <param name="classification">Classification to construct view model from.</param>
        public ClassificationViewModel(Classification classification)
        {
            Id = classification.Id;
            Name = classification.Name;
            Position = classification.Position;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ClassificationViewModel"/> class.
        /// </summary>
        public ClassificationViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the ID of the Classification.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the Classification.
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the position of the Classification.
        /// </summary>
        public int Position { get; set; }

        /// <summary>
        /// Gets a value indicating whether a <see cref="Classification"/> can be modified.
        /// </summary>
        /// <returns>True or false.</returns>
        public bool CanUpdate
        {
            get
            {
                return Name != Classification.PublicName;
            }
        }

        /// <summary>
        /// Gets a value indicating whether a <see cref="Classification"/> can be archived.
        /// </summary>
        public bool CanArchive
        {
            get
            {
                return Name != Classification.PublicName;
            }
        }

        /// <summary>
        /// Returns the view model represented as a domain model.
        /// </summary>
        /// <returns>Domain model, constructed via the view model.</returns>
        public Classification ToDomainModel()
        {
            return new Classification(Name, Id);
        }
    }
}
