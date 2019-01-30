using System;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Entity to store details about <see cref="User"/>'s <see cref="UserSession"/> state.
    /// </summary>
    public class UserSession : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserSession"/> class.
        /// </summary>
        public UserSession()
            : base()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="User"/> in the session.
        /// </summary>
        public virtual User User { get; set; }

        /// <summary>
        /// Gets or sets when <see cref="User"/> logged in.
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// Gets or sets when <see cref="UserSession"/> was updated.
        /// </summary>
        public DateTime UpdatedDate { get; set; }
    }
}
