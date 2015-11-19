using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    public class ImsHeaderLogoViewModel
    {
        /// <summary>
        /// The database ID of the header logo.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The display name of the header logo.
        /// </summary>
        [Required]
        [DisplayName("Display Name")]
        [MaxLength(ImsHeaderLogo.MAX_DISPLAY_NAME_LENGTH, ErrorMessage = "{0} cannot exceed {1} characters.")]
        public string DisplayName { get; set; }

        /// <summary>
        /// Converts a single ImsHeaderLogo to a view model.
        /// </summary>
        /// <param name="imsHeaderLogo">The domain ImsHeaderLogo object.</param>
        /// <returns>View model for passed domain object.</returns>
        public static ImsHeaderLogoViewModel ConvertToViewModel(ImsHeaderLogo imsHeaderLogo)
        {
            return new ImsHeaderLogoViewModel
            {
                Id = imsHeaderLogo.Id,
                DisplayName = imsHeaderLogo.DisplayName
            };
        }

        /// <summary>
        /// Converts a list of ImsHeaderLogo domain models to view models.
        /// </summary>
        /// <param name="domainModels">Enumerable of ImsHeaderLogo domain objects.</param>
        /// <returns>Enumerable of view models.</returns>
        public static IEnumerable<ImsHeaderLogoViewModel> ConvertToViewModels(
            IEnumerable<ImsHeaderLogo> domainModels)
        {
            return domainModels.Select(ConvertToViewModel);
        }
    }
}