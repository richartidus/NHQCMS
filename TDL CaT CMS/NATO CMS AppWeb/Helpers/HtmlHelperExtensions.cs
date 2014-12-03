using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Helpers
{
    public static class HtmlHelperExtensions
    {
        public static HtmlString GetEnums<T>(this HtmlHelper helper) where T : struct
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine("<script type=\"text/javascript\">");
            sb.AppendLine("if(!window.Enum) Enum = {};");
            var enumeration = Activator.CreateInstance(typeof(T));
            var enums = typeof(T).GetFields().ToDictionary(x => x.Name, x => x.GetValue(enumeration));
            sb.AppendLine("Enum." + typeof(T).Name + " = " + System.Web.Helpers.Json.Encode(enums) + " ;");
            sb.AppendLine("</script>");
            return new HtmlString(sb.ToString());
        }
    }
}