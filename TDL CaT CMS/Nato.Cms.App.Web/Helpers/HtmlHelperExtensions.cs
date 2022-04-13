using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Microsoft.Ajax.Utilities;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// BootstrapHtml
    /// </summary>
    public static class HtmlHelperExtensions
    {
        /// <summary>
        /// Simple Bootstrap powered drop down list.
        /// </summary>
        /// <typeparam name="TModel">TModel</typeparam>
        /// <param name="helper">helper</param>
        /// <param name="fieldName">Id of field</param>
        /// <param name="selectList">A list of items to display</param>
        /// <param name="selectedItem">The selected item</param>
        /// <returns>HTML for the simple bootstrap power drop down list</returns>
        public static MvcHtmlString BootstrapDropDownListFor<TModel>(this HtmlHelper<TModel> helper, string fieldName, IEnumerable<SelectListItem> selectList, string selectedItem)
        {
            var button = new TagBuilder("button")
            {
                Attributes =
                {
                    { "id", fieldName + "-dropdown" },
                    { "type", "button" },
                    { "data-toggle", "dropdown" }
                }
            };

            button.AddCssClass("btn");
            button.AddCssClass("btn-default");
            button.AddCssClass("dropdown-toggle");
            button.AddCssClass("form-control");

            string defaultButtonText = string.Empty;

            if (selectedItem != string.Empty)
            {

                defaultButtonText = selectList
                    .Where(item => item.Value == selectedItem)
                    .Select(item => item.Text)
                    .FirstOrDefault();
            }

            button.InnerHtml += " " + BuildButtonText(fieldName, defaultButtonText);
            button.InnerHtml += " " + BuildCaret();

            var wrapper = new TagBuilder("div");
            wrapper.AddCssClass("dropdown");

            wrapper.InnerHtml += button;
            wrapper.InnerHtml += BuildDropdown(fieldName, selectList);

            return new MvcHtmlString(wrapper.ToString());
        }

        private static string BuildButtonText(string id, string defaultButtonText)
        {
            var buttonText = new TagBuilder("span")
            {
                Attributes =
                {
                    { "id", id + "-dropdown-text" },
                    { "style", "float: left;" }
                }
            };

            buttonText.SetInnerText(defaultButtonText);

            return buttonText.ToString();
        }

        private static string BuildCaret()
        {
            var caret = new TagBuilder("span")
            {
                Attributes =
                {
                    { "style", "float: right; margin-top: 0.5em" }
                }
            };

            caret.AddCssClass("caret");

            return caret.ToString();
        }

        private static string BuildDropdown(string id, IEnumerable<SelectListItem> items)
        {
            var list = new TagBuilder("ul")
            {
                Attributes =
            {
                { "class", "dropdown-menu" },
                { "role", "menu" },
                { "aria-labelledby", id + "-dropdown" }
            }
            };

            items.ForEach(x => list.InnerHtml += BuildListRow(x, id));

            return list.ToString();
        }

        private static string BuildListRow(SelectListItem item, string id)
        {
            var listItem = new TagBuilder("li");
            bool disabled = true;

            if (item.Text.StartsWith("<D>"))
            {
                listItem.Attributes.Add("role", "separator");
                listItem.AddCssClass("divider");
                listItem.AddCssClass("disabled");

                item.Text = item.Text.Substring(3);
            }
            else if (item.Text.StartsWith("<H>"))
            {
                listItem.AddCssClass("dropdown-header");
                listItem.AddCssClass("disabled");

                item.Text = item.Text.Substring(3);
            }
            else if (item.Text.StartsWith("<S>"))
            {
                listItem.AddCssClass("dropdown-subheader");
                listItem.AddCssClass("disabled");

                item.Text = item.Text.Substring(3);
            }
            else
            {
                listItem.Attributes.Add("role", "presentation");
                listItem.AddCssClass("dropdown-item");
                disabled = false;
            }

            var anchor = new TagBuilder("a")
            {
                Attributes =
                {
                    { "role", "menuitem" },
                    { "tabindex", "-1" },
                    { "itemValue", item.Value }
                }
            };

            if (disabled)
            {
                anchor.Attributes.Add(new KeyValuePair<string, string>("onclick", "event.stopPropagation();"));
            }
            else
            {
                anchor.Attributes.Add(new KeyValuePair<string, string>("onclick", "document.getElementById('" + id + "-dropdown-text').innerText = this.innerText; document.getElementById('" + id + "').value = this.getAttribute('itemValue');"));
                anchor.Attributes.Add(new KeyValuePair<string, string>("style", "cursor: pointer;"));
            }

            anchor.SetInnerText(item.Text);

            listItem.InnerHtml = anchor.ToString();

            return listItem.ToString();
        }
    }
}