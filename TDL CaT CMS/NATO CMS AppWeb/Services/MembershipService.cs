using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;

namespace Nato.Cms.App.Web.Services
{
    public class MembershipService : IMembershipService
    {
        public MembershipUser GetUser(string userName)
        {
            return Membership.GetUser(userName);
        }
    }
}