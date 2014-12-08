using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.App.Web.Services
{
    public interface IFormsAuthenticationService
    {
        void SignOut();
        void RedirectToLoginPage();
    }
}
