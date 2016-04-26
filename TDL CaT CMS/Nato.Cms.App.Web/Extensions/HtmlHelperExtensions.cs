using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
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
    }
}