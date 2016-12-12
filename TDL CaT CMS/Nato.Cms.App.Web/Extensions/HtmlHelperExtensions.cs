using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using System.Web.Mvc.Html;
using System.Xml.Linq;
using Nato.Cms.App.Web.Models.Editors;

namespace Nato.Cms.App.Web.Extensions
{
    /// <summary>
    /// Extension methods for MVC's <see cref="HtmlHelper"/>.
    /// </summary>
    public static class HtmlHelperExtensions
    {
        /// <summary>
        /// Generates a drop down list with HTML data attributes.
        /// </summary>
        /// <typeparam name="TModel">Type of the view model.</typeparam>
        /// <typeparam name="TProperty">Type of the property the drop down is for.</typeparam>
        /// <param name="htmlHelper"><see cref="HtmlHelper"/> being extended.</param>
        /// <param name="expression">Expression to the property the drop down is for.</param>
        /// <param name="dataSelectListItems">Items to populate the drop down with.</param>
        /// <param name="optionLabel">Label to use as the first option in the drop down.</param>
        /// <param name="htmlAttributes">Object of HTML attributes to apply to the select element.</param>
        /// <returns>HTML containing the generated drop down.</returns>
        /// <remarks>
        /// Based on http://stackoverflow.com/a/11285916.
        /// </remarks>
        public static MvcHtmlString DataDropDownListFor<TModel, TProperty>(
            this HtmlHelper<TModel> htmlHelper,
            Expression<Func<TModel, TProperty>> expression,
            IEnumerable<DataSelectListItem> dataSelectListItems,
            string optionLabel,
            object htmlAttributes)
        {
            var fieldName = htmlHelper.ViewContext.ViewData.TemplateInfo.GetFullHtmlFieldName(
                ExpressionHelper.GetExpressionText(expression));

            // XDocument containing the <select> list.
            var selectDocument = XDocument.Parse(
                htmlHelper.DropDownList(fieldName, dataSelectListItems, optionLabel, htmlAttributes).ToString());

            var optionElements = selectDocument
                .Element("select")
                .Descendants("option")
                .Skip(1); // Skip option label.

            foreach (var optionElement in optionElements)
            {
                var associatedListItem = dataSelectListItems.Single(item => optionElement.Attribute("value").Value == item.Value);

                foreach (var attribute in associatedListItem.DataAttributes)
                {
                    optionElement.SetAttributeValue("data-" + attribute.Key, attribute.Value);
                }
            }

            return MvcHtmlString.Create(selectDocument.ToString());
        }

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

        /// <summary>
        /// Generates a drop down list which maps yes/no to boolean true/false.
        /// </summary>
        /// <typeparam name="TModel">Type of the view model.</typeparam>
        /// <param name="htmlHelper"><see cref="HtmlHelper"/> being extended.</param>
        /// <param name="expression">Expression to the property the drop down is for.</param>
        /// <param name="optionLabel">Label to use as the first option in the drop down.</param>
        /// <param name="htmlAttributes">Object of HTML attributes to apply to the select element.</param>
        /// <returns>HTML containing the generated drop down.</returns>
        public static MvcHtmlString BoolDropDownListFor<TModel>(
            this HtmlHelper<TModel> htmlHelper,
            Expression<Func<TModel, bool?>> expression,
            string optionLabel,
            object htmlAttributes)
        {
            var boolSelectListItems = new[]
            {
                new SelectListItem { Value = true.ToString(), Text = "Yes" },
                new SelectListItem { Value = false.ToString(), Text = "No" }
            };

            return htmlHelper.DropDownListFor(expression, boolSelectListItems, optionLabel, htmlAttributes);
        }
    }
}