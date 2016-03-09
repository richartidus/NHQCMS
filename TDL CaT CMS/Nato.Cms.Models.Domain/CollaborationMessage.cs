using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a message submitted by a collaboration user within a <see cref="DocumentCollaboration"/>.
    /// </summary>
    public class CollaborationMessage : DataStoreEntityBase
    {
        /// <summary>
        /// Gets or sets the content of the message submitted.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the time that the message was submitted.
        /// </summary>
        public DateTime TimeSubmitted { get; set; }

        /// <summary>
        /// Gets or sets the author of the collaboration message.
        /// </summary>
        public User Author { get; set; }
    }
}
