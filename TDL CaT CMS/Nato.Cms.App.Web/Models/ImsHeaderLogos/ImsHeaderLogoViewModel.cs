using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models.ImsHeaderLogos
{
    /// <summary>
    /// View model for a
    /// </summary>
    public class ImsHeaderLogoViewModel : ImsHeaderLogoViewModelBase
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