using CodeKicker.BBCode;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Models.Domain;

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
            string parsedCode = string.Empty;
            if (bbCode != null)
            {
                bbCode = bbCode.Replace("\r\n", "[br]");
                var parser = new BBCodeParser(
                    new[]
                    {
                        new BBTag("b", "<b>", "</b>"), 
                        new BBTag("br", "<br/>", string.Empty), 
                        new BBTag("i", "<span style=\"font-style:italic;\">", "</span>"), 
                        new BBTag("u", "<span style=\"text-decoration:underline;\">", "</span>"), 
                        new BBTag("code", "<pre class=\"prettyprint\">", "</pre>"), 
                        new BBTag("img", "<img src=\"${content}\" />", string.Empty, false, true), 
                        new BBTag("quote", "<blockquote>", "</blockquote>"), 
                        new BBTag("list", "<ul>", "</ul>"), 
                        new BBTag("*", "<li>", "</li>", true, false), 
                        new BBTag(
                            "url", 
                            "<a href=\"${href}\">", 
                            "</a>", 
                            new BBAttribute("href", string.Empty), 
                            new BBAttribute("href", "href")), 
                    });

                parsedCode = parser.ToHtml(bbCode);
            }

            return parsedCode;
        }

        public static HomeGroupViewModel ConvertToViewModel(HomeGroupModel homeModel)
        {
            var viewModel = new HomeGroupViewModel()
            {
                Id = homeModel.Id, 
                GroupId = homeModel.GroupId, 
                GroupName = (homeModel.Group == null) ? string.Empty : homeModel.Group.Name, 
                WelcomeMessage = homeModel.WelcomeMessage, 
                WelcomeMessageHeader = homeModel.WelcomeMessageHeader, 
                IsCapabilityTeam = homeModel.Group is CapabilityTeam
            };

            foreach (var link in homeModel.QuickLinks)
            {
                viewModel.QuickLinks.Add(
                    new HomeGroupLinkViewModel()
                    {
                        Id = link.Id, 
                        RedirectLink = link.RedirectLink, 
                        DisplayText = link.DisplayText, 
                        GroupID = homeModel.GroupId
                    });
            }

            return viewModel;
        }
    }
}
