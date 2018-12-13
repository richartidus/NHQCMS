using System;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.OfficeSymbols
{
    /// <summary>
    /// View model for viewing office symbols.
    /// </summary>
    public class OfficeSymbolViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OfficeSymbolViewModel"/> class.
        /// </summary>
        /// <param name="officeSymbols">The office symbols to display.</param>
        public OfficeSymbolViewModel(IEnumerable<OfficeSymbolItemViewModel> officeSymbols)
        {
            OfficeSymbols = officeSymbols
                ?? throw new ArgumentNullException(nameof(officeSymbols), "Cannot be null");
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OfficeSymbolViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public OfficeSymbolViewModel()
        {
        }

        /// <summary>
        /// Gets the office symbols to display.
        /// </summary>
        public IEnumerable<OfficeSymbolItemViewModel> OfficeSymbols { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a super user.
        /// </summary>
        public bool IsSuperUser { get; set; }
    }
}