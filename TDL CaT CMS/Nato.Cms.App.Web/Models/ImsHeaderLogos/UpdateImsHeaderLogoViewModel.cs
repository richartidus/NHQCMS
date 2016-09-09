using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.ImsHeaderLogos
{
    /// <summary>
    /// View model for updating a <see cref="ImsHeaderLogo"/>.
    /// </summary>
    public class UpdateImsHeaderLogoViewModel : ImsHeaderLogoViewModelBase
    {
        /// <summary>
        /// Gets or sets the POSTed file to use as the header logo. Only used during new/update.
        /// </summary>
        [DataType(DataType.Upload)]
        [DisplayName("Header Logo File")]
        public new HttpPostedFileBase HeaderLogoFile { get; set; }
    }
}