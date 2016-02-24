using System;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Extensions for MVCs HtmlHelper class.
    /// </summary>
    public static class HtmlHelperExtensions
    {
        /// <summary>
        /// Converts a C# enum to a JavaScript variable and returns it within a HTML script tag.
        /// Taken from: http://stackoverflow.com/questions/5177755/how-to-get-get-a-c-sharp-enumeration-in-javascript
        /// </summary>
        /// <typeparam name="T">The enum to be converted.</typeparam>
        /// <param name="helper">The instance of the HtmlHelper.</param>
        /// <returns>String with a script tag containing the JavaScript variable.</returns>
        public static HtmlString GetEnums<T>(this HtmlHelper helper)
            where T : struct
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("<script type=\"text/javascript\">");
            sb.AppendLine("if(!window.Enum) Enum = {};");
            var enumeration = Activator.CreateInstance(typeof(T));
            var enums = typeof(T).GetFields().ToDictionary(x => x.Name, x => x.GetValue(enumeration));
            sb.AppendLine("Enum." + typeof(T).Name + " = " + Json.Encode(enums) + " ;");
            sb.AppendLine("</script>");
            return new HtmlString(sb.ToString());
        }
    }
}
