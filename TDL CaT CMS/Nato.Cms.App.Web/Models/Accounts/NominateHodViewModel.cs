using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.Accounts
{
    /// <summary>
    /// Model for selecting a candidate Head of Delegation.
    /// </summary>
    public class NominateHodViewModel
    {
        /// <summary>
        /// Gets or sets the <see cref="Account"/> identifier for the record being modified.
        /// </summary>
        public int AccountId { get; set; }

        /// <summary>
        /// Gets or sets the delegation name of the <see cref="User"/>.
        /// </summary>
        public string DelegationName { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Group"/> name of the <see cref="Account"/>.
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// Gets or sets the nation of the users delegation.
        /// </summary>
        [Display(Name = "Nominee")]
        public int NomineeId { get; set; }

        /// <summary>
        /// Gets or sets the Nationality of the <see cref="User"/>.
        /// </summary>
        public SelectList Nominees { get; set; }
    }
}