namespace Nato.Cms.App.Web.Extensions
{
    /// <summary>
    /// Extension methods for the <see cref="AjaxModalSize"/> class.
    /// </summary>
    public static class AjaxModalSizeExtensions
    {
        /// <summary>
        /// CSS class for a small modal.
        /// </summary>
        private const string SmallCssClass = "modal-sm";

        /// <summary>
        /// CSS class for a large modal.
        /// </summary>
        private const string LargeCssClass = "modal-lg";

        /// <summary>
        /// Retrieve the corresponding CSS class size for a <see cref="AjaxModalSize"/>.
        /// </summary>
        /// <param name="modalSize">Modal size to retrieve CSS class for.</param>
        /// <returns>CSS class for the provided <see cref="AjaxModalSize"/>.</returns>
        public static string GetCssClass(this AjaxModalSize modalSize)
        {
            var modalSizeCssClass = string.Empty;

            switch (modalSize)
            {
                case AjaxModalSize.Small:
                    modalSizeCssClass = SmallCssClass;
                    break;
                case AjaxModalSize.Large:
                    modalSizeCssClass = LargeCssClass;
                    break;
            }

            return modalSizeCssClass;
        }
    }
}