namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a section that a document can be placed in.
    /// </summary>
    public class Section : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Section"/> class.
        /// </summary>
        /// <param name="name">The name of the section.</param>
        /// <param name="order">The order that the section is in.</param>
        /// <param name="revisable">Whether the section is revisable.</param>
        /// <param name="allowVote">Whether the section allows voting.</param>
        /// <param name="voteFrom">Boolean value representing the <see cref="VoteFrom"/> property.</param>
        /// <param name="id">The id of the section.</param>
        public Section(string name, int order, bool revisable, bool allowVote, bool voteFrom, int id = default(int))
            : base(id)
        {
            Name = name;
            MovementOrder = order;
            Active = true;
            AllowRevisions = revisable;
            AllowVote = allowVote;
            VoteFrom = voteFrom;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Section"/> class.
        /// </summary>
        protected Section()
        {
        }

        /// <summary>
        /// Gets the name of the section.
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the section is active.
        /// </summary>
        public bool Active { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the section allows voting.
        /// </summary>
        public bool AllowVote { get; private set; }

        /// <summary>
        /// Gets the order of the <see cref="Section"/> within the <see cref="Movement"/>.
        /// </summary>
        public int MovementOrder { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the section allows revisions.
        /// </summary>
        public bool AllowRevisions { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the section can be voted from.
        /// </summary>
        public bool VoteFrom { get; private set; }

        /// <summary>
        /// Change the order of the <see cref="Section"/> within the <see cref="Movement"/>.
        /// </summary>
        /// <param name="order">The new order of the <see cref="Section"/> within the <see cref="Movement"/>.</param>
        public void ChangeOrder(int order)
        {
            MovementOrder = order;
        }

        /// <summary>
        /// Change the <see cref="AllowRevisions"/> property to allow revisions.
        /// </summary>
        /// <param name="status">Boolean value to change the <see cref="AllowRevisions"/> property.</param>
        public void ChangeAllowRevision(bool status)
        {
            AllowRevisions = status;
        }

        /// <summary>
        /// Change the <see cref="AllowVote"/>  property to allow voting.
        /// </summary>
        /// <param name="status">Boolean value to change the <see cref="AllowVote"/> property.</param>
        public void ChangeVoteStatus(bool status)
        {
            AllowVote = status;
        }
    }
}
