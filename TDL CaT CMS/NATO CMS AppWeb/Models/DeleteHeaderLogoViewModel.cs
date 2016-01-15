using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Contains information regarding the removal of the header logo
    /// </summary>
    public class DeleteHeaderLogoViewModel
    {
        private ImsHeaderLogo HeaderLogo = default(ImsHeaderLogo);

        /// <summary>
        /// Constructor for setting <see cref="HeaderLogoId"/>
        /// </summary>
        /// <param name="id">Id of the Header Logo to be removed</param>
        public DeleteHeaderLogoViewModel(ImsHeaderLogo headerLogo)
        {
            HeaderLogo = headerLogo;
        }

        /// <summary>
        /// Id of the header logo to remove
        /// </summary>
        public int HeaderLogoId { get { return HeaderLogo.Id; } }

        /// <summary>
        /// Name of the header logo to remove
        /// </summary>
        public string HeaderLogoName { get { return HeaderLogo.DisplayName; } }

        /// <summary>
        /// Image file URL location
        /// </summary>
        public string ImageSrc { get { return "Content/img/ImsHeaderLogo/" + HeaderLogo.ImageFileName; } }
    }
}
