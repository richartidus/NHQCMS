using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.ImsHeaderLogos
{
    /// <summary>
    /// View model for viewing Ims Header Logos
    /// </summary>
    public class ImsHeaderLogoViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ImsHeaderLogoViewModel"/> class.
        /// </summary>
        /// <param name="headerLogos">The header logos to set.</param>
        public ImsHeaderLogoViewModel(IEnumerable<ImsHeaderLogoItemViewModel> headerLogos)
        {

        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImsHeaderLogoViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public ImsHeaderLogoViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the header logos to display.
        /// </summary>
        public IEnumerable<ImsHeaderLogoItemViewModel> HeaderLogos { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a super user.
        /// </summary>
        public bool IsSuperUser { get; set; }
    }
}