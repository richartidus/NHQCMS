using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.App.Web.AspNetMembership
{
    public interface IUserProfile
    {
        string FirstName { get; set; }
        string LastName { get; set; }
        string CompanyName { get; set; }
        string JobTitle { get; set; }
        string PhoneNumber { get; set; }

        void Save();
    }
}
