using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;

namespace Nato.Cms.App.Web.Filters
{
    public class ValidateAjaxAntiForgeryTokenAttribute : AuthorizeAttribute
    {
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            var antiForgeryHelper = new AntiForgeryHelper(filterContext.HttpContext.Request);
            antiForgeryHelper.ValidateAntiForgeryToken();

            base.OnAuthorization(filterContext);
        }
    }
}