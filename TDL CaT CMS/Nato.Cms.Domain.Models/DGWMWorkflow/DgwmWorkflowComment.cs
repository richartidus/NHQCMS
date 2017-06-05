using System;

namespace Nato.Cms.Domain.Models.DGWMWorkflow
{
    /// <summary>
    /// Class representing a comment in a Dgwm Document Review Line
    /// </summary>
    public class DgwmWorkflowComment : DataStoreEntityBase
    {
        /// <summary>
        /// Constructor for the comment, providing the content and the user that made the coment
        /// </summary>
        /// <param name="comment">Content of the comment being made</param>
        /// <param name="user">User that made the comment</param>
        public DgwmWorkflowComment(string comment, User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException("user", "User cannot be null");
            }

            if (string.IsNullOrWhiteSpace(comment))
            {
                throw new ArgumentNullException("comment", "Comment cannot be null");
            }

            Comment = comment;
            User = user;
            CommentTime = DateTime.UtcNow;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DgwmWorkflowComment"/> class.
        /// </summary>
        /// <remarks> Enttiy Framework constructor. </remarks>
        protected DgwmWorkflowComment()
        {
        }

        /// <summary>
        /// Content of the comment made
        /// </summary>
        public string Comment { get; private set; }

        /// <summary>
        /// User that made the comment
        /// </summary>
        public User User { get; private set; }

        /// <summary>
        /// Time that the comment was made
        /// </summary>
        public DateTime CommentTime { get; private set; }
    }
}
