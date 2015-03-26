using CodeKicker.BBCode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Helpers
{
    public static class HomeViewHelper
    {
        /// <summary>
        /// Parse BB Code into valid html
        /// </summary>
        /// <param name="bbCode">BBCode to parse</param>
        /// <returns>Valid Html, parsed from the provided BB Code</returns>
        public static string ParseBBCode(string bbCode)
        {
            bbCode = bbCode.Replace("\r\n", "[br]");
            var parser = new BBCodeParser(new[]
                {
                    new BBTag("b", "<b>", "</b>"),
                    new BBTag("br", "<br/>",""),
                    new BBTag("i", "<span style=\"font-style:italic;\">", "</span>"), 
                    new BBTag("u", "<span style=\"text-decoration:underline;\">", "</span>"), 
                    new BBTag("code", "<pre class=\"prettyprint\">", "</pre>"), 
                    new BBTag("img", "<img src=\"${content}\" />", "", false, true), 
                    new BBTag("quote", "<blockquote>", "</blockquote>"), 
                    new BBTag("list", "<ul>", "</ul>"), 
                    new BBTag("*", "<li>", "</li>", true, false), 
                    new BBTag("url", "<a href=\"${href}\">", "</a>", new BBAttribute("href", ""), new BBAttribute("href", "href")), 
                });


            return parser.ToHtml(bbCode);
        }



    }
}