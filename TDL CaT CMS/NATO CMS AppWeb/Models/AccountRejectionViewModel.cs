using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for rejecting an Account.
    /// </summary>
    public class AccountRejectionViewModel
    {
        /// <summary>
        /// The account that is being rejected.
        /// </summary>
        public Account Account { get; set; }

        /// <summary>
        /// The ID of the account to be rejected.
        /// </summary>
        [Required]
        public int AccountId { get; set; }

        /// <summary>
        /// The reason the account is being rejected.
        /// </summary>
        [DisplayName("Reason for Rejection")]
        [Required]
        public string Reason { get; set; }
    }
}