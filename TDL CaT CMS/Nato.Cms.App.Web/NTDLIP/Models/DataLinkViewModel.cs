using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    /// <summary>
    /// The view model for a <see cref="DataLink"/>.
    /// </summary>
    public class DataLinkViewModel
    {
        /// <summary>
        /// Gets or sets the PlatformId for the view model.
        /// </summary>
        public int PlatformId { get; set; }

        /// <summary>
        /// Gets or sets the DataLinkID for the view model.
        /// </summary>
        public int DataLinkID { get; set; }

        /// <summary>
        /// Gets or sets the DataLinkName for the view model.
        /// </summary>
        [DisplayName("Name")]
        [Required]
        public string DataLinkName { get; set; }

        /// <summary>
        /// Gets or sets the CategoryName for the view model.
        /// </summary>
        [DisplayName("Category Name")]
        public string CategoryName { get; set; }

        /// <summary>
        /// Gets or sets the CategoryID for the view model.
        /// </summary>
        public int CategoryID { get; set; }

        /// <summary>
        /// Gets or sets the Categories for the view model.
        /// </summary>
        public SelectList Categories { get; set; }

        /// <summary>
        /// Gets or sets the ImplementationDetails of the view model.
        /// </summary>
        public DataLinkImplementationViewModel ImplementationDetail { get; set; }
    }
}
