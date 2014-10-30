using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Security;

namespace Nato.Cms.App.Web.Services
{
    public interface IMembershipService
    {
        MembershipUser GetUser(string userName);
    }
}
