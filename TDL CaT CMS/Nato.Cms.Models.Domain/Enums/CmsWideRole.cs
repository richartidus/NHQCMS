using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain.Enums
{
    /// <summary>
    /// The possible roles that a user can have, in a cms-wide scope.
    /// </summary>
    public enum CmsWideRole
    {
        [Display(Name = "Deputy Director")]
        DeputyDirector = 0,

        /// <summary>
        /// Only one user can be associated to this role
        /// </summary>
        [Display(Name = "National Co Vice Chairman")]
        NationalCoViceChairman = 1,

        /// <summary>
        /// Only one user can be associated to this role
        /// </summary>
        [Display(Name = "Director")]
        Director = 2,

        /// <summary>
        /// Allows multiple users to have the role
        /// </summary>
        [Display(Name = "iHub Publishing")]
        iHubPublishing = 3
    };
}
