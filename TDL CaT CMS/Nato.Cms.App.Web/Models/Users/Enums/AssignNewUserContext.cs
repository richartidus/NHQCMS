using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Users.Enums
{
    /// <summary>
    /// Enum for the different contexts of assigning a new <see cref="User"/>.
    /// </summary>
    public enum AssignNewUserContext
    {
        /// <summary>
        /// Default value.
        /// </summary>
        Undefined = 0,

        /// <summary>
        /// For assigning a new <see cref="GlobalRole.Director"/>.
        /// </summary>
        [Display(Name = "Director")]
        NewDirector = 1,

        /// <summary>
        /// For assigning a new <see cref="GlobalRole.DeputyDirector"/>.
        /// </summary>
        [Display(Name = "Deputy Director")]
        NewDeputyDirector = 2,

        /// <summary>
        /// For assigning a new <see cref="GlobalRole.NationalCoViceChairman"/>.
        /// </summary>
        [Display(Name = "National Co Vice Chairman")]
        NewNationalCoViceChairman = 3,

        /// <summary>
        /// For assigning a new <see cref="GlobalRole.Dgims"/>.
        /// </summary>
        [Display(Name = "Dgims")]
        NewDgims = 4,

        /// <summary>
        /// For assigning a new member of <see cref="GlobalRole.iHubPublishing"/>.
        /// </summary>
        [Display(Name = "iHub Publisher")]
        NewiHubPublisher = 5
    }
}