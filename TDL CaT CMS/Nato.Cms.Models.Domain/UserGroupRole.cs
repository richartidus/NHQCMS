using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents the group that a user belongs to and their role within the group.
    /// </summary>
    public class UserGroupRole : DataStoreEntityBase<UserGroupRole, int>
    {
        /// <summary>
        /// The possible roles a user can have in a group.
        /// </summary>
        public enum Roles
        {
            Member,
            Manager,
            HeadOfDelegation
        };

        /// <summary>
        /// Member variable for <see cref="Role"/> property.
        /// </summary>
        private Roles m_Role = default(Roles);

        /// <summary>
        /// The user that belongs to the group.
        /// </summary>
        public virtual User User { get; set; }

        /// <summary>
        /// The group the user belongs to.
        /// </summary>
        public virtual Group Group { get; set; }

        /// <summary>
        /// The role of the user within the group.
        /// </summary>
        public Roles Role
        {
            get
            {
                return m_Role;
            }
            set
            {
                m_Role = value;
            }
        }
    }
}
