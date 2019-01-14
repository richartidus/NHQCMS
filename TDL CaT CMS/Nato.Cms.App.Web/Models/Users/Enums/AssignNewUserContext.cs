using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Enums;
using BranchEntity = Nato.Cms.Domain.Models.Branch;

namespace Nato.Cms.App.Web.Models.Users.Enums
{
    /// <summary>
    /// Enum for the different contexts of assigning a new <see cref="User"/>.
    /// </summary>
    public enum AssignNewUserContext
    {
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
        NewiHubPublisher = 5,

        /// <summary>
        /// For assigning a new <see cref="ImsDocument.OriginatingUser"/>.
        /// </summary>
        [Display(Name = "Document Originator")]
        NewDocumentOriginator = 6,

        /// <summary>
        /// For assigning a new <see cref="BranchEntity.BranchHead"/>.
        /// </summary>
        [Display(Name = "Branch Head")]
        NewBranchHead = 7,

        /// <summary>
        /// For assigning a new <see cref="AccountRole.GroupManager"/>.
        /// </summary>
        [Display(Name = "Group Manager")]
        NewGroupManager = 8,

        /// <summary>
        /// For assigning a new <see cref="AccountRole.HeadOfDelegation"/>.
        /// </summary>
        [Display(Name = "Head of Delegation")]
        NewHeadOfDelegation = 9,

        /// <summary>
        /// For assigning a new <see cref="DocumentCollaboration.OriginatorUser"/>.
        /// </summary>
        [Display(Name = "Collaboration Originator")]
        NewOriginatorOfCollaboration = 10
    }
}