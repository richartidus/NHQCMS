using Nato.Cms.Models.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a CMS wide role.
    /// </summary>
   public class CmsGlobalRole : DataStoreEntityBase
    {
       
       /// <summary>
       /// User that has been associated to the role
       /// </summary>
       public virtual User User { get; set; }

       /// <summary>
       /// ID of the user account that has been associated for the role. Used by EF for navigation.
       /// </summary>
       public int UserId { get; set; }

       /// <summary>
       /// Role that the user has been associated to
       /// </summary>
       public GlobalRole Role { get; set; }

       /// <summary>
       /// Create a new CmsWideRole, providing the user and the role that is to be associated with the user
       /// </summary>
       /// <param name="user">User that the role is to be associated to</param>
       /// <param name="role"></param>
       public CmsGlobalRole(User user, Role role) { }

       /// <summary>
       /// Creates a new CmsWideRole, using the passed database id
       /// </summary>
       /// <param name="id">The database ID for the role</param>
       public CmsGlobalRole(int id) : base(id) { }
    }
}
