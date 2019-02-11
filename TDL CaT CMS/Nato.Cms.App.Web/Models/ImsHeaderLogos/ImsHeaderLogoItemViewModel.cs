using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.ImsHeaderLogos
{
    /// <summary>
    /// View model for a <see cref="ImsHeaderLogo"/>.
    /// </summary>
    public class ImsHeaderLogoItemViewModel : ImsHeaderLogoViewModelBase
    {
        /// <summary>
        /// Gets or sets the POSTed file to use as the header logo. Only used during new/update.
        /// </summary>
        [Required]
        [DataType(DataType.Upload)]
        [DisplayName("Header Logo File")]
        public HttpPostedFileBase HeaderLogoFile { get; set; }
    }
}