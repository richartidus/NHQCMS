using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model representing the index page of a <see cref="VotingPeriod"/>.
    /// </summary>
    public class VotingPeriodIndexViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="VotingPeriodIndexViewModel"/> class.
        /// </summary>
        public VotingPeriodIndexViewModel()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VotingPeriodIndexViewModel"/> class.
        /// </summary>
        /// <param name="group">Group to construct the view model with.</param>
        public VotingPeriodIndexViewModel(Group group)
        {
            GroupName = group.Name;
            Meeting = group.HasCurrentMeeting ? group.CurrentMeeting : null;
            GroupId = group.Id;
            HasMeeting = group.HasCurrentMeeting;
        }

        /// <summary>
        /// Gets or sets the Meeting that the <see cref="VotingPeriod"/> was for.
        /// </summary>
        public Meeting Meeting { get; set; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="VotingPeriod"/> is set to a <see cref="Meeting"/>.
        /// </summary>
        public bool HasMeeting { get; private set; }

        /// <summary>
        /// Gets or sets the name of the <see cref="Group"/> that the <see cref="VotingPeriod"/> belongs to.
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="Group"/> that the <see cref="VotingPeriod"/> is for.
        /// </summary>
        public int GroupId { get; set; }
    }
}
