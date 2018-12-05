using System;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.MultinationalOrganisations
{
    /// <summary>
    /// View model for viewing multinational organisations.
    /// </summary>
    public class MultinationalOrganisationViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MultinationalOrganisationViewModel"/> class.
        /// </summary>
        /// <param name="multinationalOrganisations">The multinational organisations to display.</param>
        public MultinationalOrganisationViewModel(IEnumerable<MultinationalOrganisationItemViewModel> multinationalOrganisations)
        {
            MultinationalOrganisations = multinationalOrganisations
                ?? throw new ArgumentNullException(nameof(multinationalOrganisations), "Cannot be null");
        }

        /// <summary>
        /// Gets the multinational organisations to display.
        /// </summary>
        public IEnumerable<MultinationalOrganisationItemViewModel> MultinationalOrganisations { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a super user.
        /// </summary>
        public bool IsSuperUser { get; set; }
    }
}