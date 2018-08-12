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
        /// Gets or sets the <see cref="Platform"/>Id for the <see cref="DataLinkViewModel"/>.
        /// </summary>
        public int PlatformId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="DataLink"/>Id for the <see cref="DataLinkViewModel"/>.
        /// </summary>
        public int DataLinkId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="DataLink"/>Name for the <see cref="DataLinkViewModel"/>.
        /// </summary>
        [DisplayName("Name")]
        [Required]
        public string DataLinkName { get; set; }

        /// <summary>
        /// Gets or sets the CategoryName for the <see cref="DataLinkViewModel"/>.
        /// </summary>
        [DisplayName("Category Name")]
        public string CategoryName { get; set; }

        /// <summary>
        /// Gets or sets the CategoryId for the <see cref="DataLinkViewModel"/>.
        /// </summary>
        public int CategoryId { get; set; }

        /// <summary>
        /// Gets or sets the Categories for the <see cref="DataLinkViewModel"/>.
        /// </summary>
        public SelectList Categories { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="DataLinkImplementationViewModel"/> of the <see cref="DataLinkViewModel"/>.
        /// </summary>
        public DataLinkImplementationViewModel ImplementationDetail { get; set; }
    }
}
