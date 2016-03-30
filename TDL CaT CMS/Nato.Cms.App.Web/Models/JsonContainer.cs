namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Container for JSON results with a success/error message.
    /// </summary>
    public class JsonContainer
    {
        /// <summary>
        /// Whether the AJAX request was successfully processed or not.
        /// If set to false ErrorMessage must contain a value.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// An error message to show the user should the request fail.
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// The requested values for the clients request.
        /// </summary>
        public object Values { get; set; }
    }
}
