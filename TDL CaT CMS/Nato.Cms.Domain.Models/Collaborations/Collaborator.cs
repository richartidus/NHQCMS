namespace Nato.Cms.Domain.Models.Collaborations
{
    /// <summary>
    /// Collaborator working on a document
    /// </summary>
    public class Collaborator : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Collaborator"/> class.
        /// </summary>
        /// <param name="user">User participating in the collaboration.</param>
        /// <param name="collaborationRight">Rights of the collaborator.</param>
        public Collaborator(User user, CollaborationRight collaborationRight)
        {
            User = user;
            CollaborationRight = collaborationRight;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Collaborator"/> class.
        /// </summary>
        /// <remarks>Constructor for EF.</remarks>
        protected Collaborator()
        {
        }

        /// <summary>
        /// Gets the user participating in the collaboration.
        /// </summary>
        public virtual User User { get; private set; }

        /// <summary>
        /// Gets the collaboration rights of the collaborator.
        /// </summary>
        public CollaborationRight CollaborationRight { get; private set; }
    }
}
