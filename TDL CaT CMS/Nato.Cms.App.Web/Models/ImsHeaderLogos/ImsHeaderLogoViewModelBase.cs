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
    public abstract class ImsHeaderLogoViewModelBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ImsHeaderLogoViewModelBase"/> class.
        /// </summary>
        /// <param name="headerLogo">Header logo to construct view model with.</param>
        public ImsHeaderLogoViewModelBase(ImsHeaderLogo headerLogo)
        {
            Id = headerLogo.Id;
            DisplayName = headerLogo.DisplayName;
            ImsDocumentTypeId = headerLogo.ImsDocumentType.Id;
            ImsDocumentTypeName = headerLogo.ImsDocumentType.Name;
            ImageFileName = headerLogo.ImageFileName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImsHeaderLogoViewModelBase"/> class.
        /// </summary>
        public ImsHeaderLogoViewModelBase()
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
        /// Gets or sets the select list of IMS document types. Used when editing an IMS header logo.
        /// </summary>
        public SelectList ImsDocumentTypes { get; set; }
    }
}
