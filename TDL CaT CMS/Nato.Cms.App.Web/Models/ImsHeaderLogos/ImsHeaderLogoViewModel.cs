using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.ImsHeaderLogos
{
    /// <summary>
    /// Represents an ImsHeaderLogo in views.
    /// </summary>
    public class ImsHeaderLogoViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ImsHeaderLogoViewModel"/> class.
        /// </summary>
        /// <param name="headerLogo">Header logo to construct view model with.</param>
        public ImsHeaderLogoViewModel(ImsHeaderLogo headerLogo)
        {
            Id = headerLogo.Id;
            DisplayName = headerLogo.DisplayName;
            ImsDocumentTypeId = headerLogo.ImsDocumentType.Id;
            ImsDocumentTypeName = headerLogo.ImsDocumentType.Name;
            ImageFileName = headerLogo.ImageFileName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImsHeaderLogoViewModel"/> class.
        /// </summary>
        public ImsHeaderLogoViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the database ID of the header logo.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the display name of the header logo.
        /// </summary>
        [Required]
        [DisplayName("Display Name")]
        [MaxLength(ImsHeaderLogo.MAX_DISPLAY_NAME_LENGTH, ErrorMessage = "{0} cannot exceed {1} characters.")]
        public string DisplayName { get; set; }

        /// <summary>
        /// Gets or sets the database ID of the IMS document type the logo is for.
        /// </summary>
        [Required]
        [DisplayName("IMS Document Type")]
        public int ImsDocumentTypeId { get; set; }

        /// <summary>
        /// Gets or sets the display name for the associated IMS Document Type. Used in views.
        /// </summary>
        [DisplayName("IMS Document Type")]
        public string ImsDocumentTypeName { get; set; }

        /// <summary>
        /// Gets or sets the file name of the image file for the logo. Only used in views.
        /// </summary>
        public string ImageFileName { get; set; }

        /// <summary>
        /// Gets or sets the POSTed file to use as the header logo. Only used during new/update.
        /// </summary>
        [Required]
        [DataType(DataType.Upload)]
        [DisplayName("Header Logo File")]
        public HttpPostedFileBase HeaderLogoFile { get; set; }

        /// <summary>
        /// Gets or sets the select list of IMS document types. Used when editing an IMS header logo.
        /// </summary>
        public SelectList ImsDocumentTypes { get; set; }

        /// <summary>
        /// Converts this view model to a domain model.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to resolve foreign domain objects.</param>
        /// <returns>The domain model representation of this view model.</returns>
        public ImsHeaderLogo ConvertToDomainModel(UnitOfWork unitOfWork)
        {
            var associatedImsDocumentType = unitOfWork.GetRepository<ImsDocumentType>().Get()
                .FirstOrDefault(imsDocumentType => imsDocumentType.Id == ImsDocumentTypeId);

            var imsHeaderLogo = new ImsHeaderLogo
            {
                DisplayName = DisplayName,
                ImsDocumentType = associatedImsDocumentType
            };

            return imsHeaderLogo;
        }

        /// <summary>
        /// Converts a list of ImsHeaderLogo domain models to view models.
        /// </summary>
        /// <param name="domainModels">Enumerable of ImsHeaderLogo domain objects.</param>
        /// <returns>Enumerable of view models.</returns>
        public static IEnumerable<ImsHeaderLogoViewModel> ConvertToViewModels(
            IEnumerable<ImsHeaderLogo> domainModels)
        {
            return domainModels.Select(domainModel => new ImsHeaderLogoViewModel(domainModel));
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
