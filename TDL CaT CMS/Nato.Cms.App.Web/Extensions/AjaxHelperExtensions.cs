using System.Web.Mvc;
using System.Web.Mvc.Ajax;

namespace Nato.Cms.App.Web.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="AjaxHelper"/> (@Ajax in Razor).
    /// </summary>
    public static class AjaxHelperExtensions
    {
        /// <summary>
        /// Creates a link which loads a modal via AJAX.
        /// </summary>
        /// <param name="ajaxHelper"><see cref="AjaxHelper"/> being extended.</param>
        /// <param name="linkText">Text to display to the user.</param>
        /// <param name="modalTitle">Title for the modal.</param>
        /// <param name="actionName">Action to retrieve the modal from.</param>
        /// <param name="controllerName">Controller to retrieve the modal from.</param>
        /// <param name="routeValues">Routing values to provided to the action.</param>
        /// <param name="htmlAttributes">Attributes to add to the anchor element.</param>
        /// <param name="modalSize">The size of the modal. Applies corresponding CSS class to the dialog.</param>
        /// <returns>Anchor link which will load and show the modal.</returns>
        public static MvcHtmlString ModalLink(
            this AjaxHelper ajaxHelper,
            string linkText,
            string modalTitle,
            string actionName,
            string controllerName,
            object routeValues,
            object htmlAttributes,
            AjaxModalSize modalSize = AjaxModalSize.Medium)
        {
            return ajaxHelper.ActionLink(
                linkText,
                actionName,
                controllerName,
                routeValues,
                new AjaxOptions
                {
                    InsertionMode = InsertionMode.Replace,
                    UpdateTargetId = "ajaxModalContent", // Element ID that will be updated once the AJAX is loaded.
                    OnBegin = $"ajaxModalHelpers.onBegin(xhr, \"{modalTitle}\", \"{modalSize.GetCssClass()}\")", // JS method that will show the loading modal.
                    OnFailure = "ajaxModalHelpers.onFailure" // JS method that will be used to show errors.
                },
                htmlAttributes);
        }
    }
}
