using System;
using System.Collections.Generic;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.SupportStaffs
{
    /// <summary>
    /// View model for viewing <see cref="SupportStaff"/>s.
    /// </summary>
    public class SupportStaffViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SupportStaffViewModel"/> class.
        /// </summary>
        /// <param name="supportStaffs">The <see cref="SupportStaff"/>s to display.</param>
        public SupportStaffViewModel(IEnumerable<SupportStaffItemViewModel> supportStaffs)
        {
            SupportStaffs = supportStaffs
                ?? throw new ArgumentNullException(nameof(supportStaffs), "Cannot be null");
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SupportStaffViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public SupportStaffViewModel()
        {
        }

        /// <summary>
        /// Gets the <see cref="SupportStaff"/>s to display.
        /// </summary>
        public IEnumerable<SupportStaffItemViewModel> SupportStaffs { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a super user.
        /// </summary>
        public bool IsSuperUser { get; set; }
    }
}