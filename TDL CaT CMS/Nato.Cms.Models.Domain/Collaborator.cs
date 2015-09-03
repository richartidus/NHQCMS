using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Collaborator working on a document
    /// </summary>
    public class Collaborator:DataStoreEntityBase
    {
        /// <summary>
        /// The user participating in the collaboration
        /// </summary>
        public virtual User User { get; private set; }

        /// <summary>
        /// Collaboration rights of the collaborator
        /// </summary>
        public CollaborationRight CollaborationRight { get; private set; }

        /// <summary>
        /// EF constructor
        /// </summary>
        protected Collaborator()
        {
            
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="user">User participating in the collaboration</param>
        /// <param name="collaborationRight">Rights of the collaborator</param>
        public Collaborator(User user, CollaborationRight collaborationRight)
        {
            User = user;
            CollaborationRight = collaborationRight;
        }


    }
}
