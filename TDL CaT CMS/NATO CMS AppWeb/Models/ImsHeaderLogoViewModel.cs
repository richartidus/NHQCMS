using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.Domain.Repositories;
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
        /// The database ID of the IMS document type the logo is for.
        /// </summary>
        [Required]
        [DisplayName("IMS Document Type")]
        public int ImsDocumentTypeId { get; set; }

        /// <summary>
        /// The POSTed file to use as the header logo. Only used during new/update.
        /// </summary>
        [Required]
        [DataType(DataType.Upload)]
        [DisplayName("Header Logo File")]
        public HttpPostedFileBase HeaderLogoFile { get; set; }

        /// <summary>
        /// List of IMS document types. Used when editing an IMS header logo.
        /// </summary>
        public SelectList ImsDocumentTypes { get; set; }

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
                DisplayName = imsHeaderLogo.DisplayName,
                ImsDocumentTypeId = imsHeaderLogo.ImsDocumentType.Id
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

        /// <summary>
        /// Populates common fields such as SelectLists on the passed view model.
        /// </summary>
        /// <param name="viewModel">The view model to populate.</param>
        /// <param name="unitOfWork">Unit of Work to use to get common data.</param>
        public static void PopulateCommonFields(ImsHeaderLogoViewModel viewModel, UnitOfWork unitOfWork)
        {
            viewModel.ImsDocumentTypes = new SelectList(unitOfWork.GetRepository<ImsDocumentType>().Get(), "Id", "Name");
        }
    }
}