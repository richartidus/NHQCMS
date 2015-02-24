using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Domain.Services
{
    public interface IUrlService
    {
        string GetAbsoluteUrl(string controller, string action, object routeValues = null);
    }
}
