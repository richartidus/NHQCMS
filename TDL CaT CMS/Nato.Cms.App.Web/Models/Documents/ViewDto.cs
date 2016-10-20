namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Represents a view to be constructed.
    /// </summary>
    public struct ViewDto
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ViewDto"/> struct.
        /// </summary>
        /// <param name="viewName">The name of the view to be constructed.</param>
        /// <param name="model">The model for the view.</param>
        public ViewDto(string viewName, object model = null)
        {
            ViewName = viewName;
            Model = model;
        }

        /// <summary>
        /// Gets the name of the view to be constructed.
        /// </summary>
        public string ViewName { get; private set; }

        /// <summary>
        /// Gets the model that the view will be constructed with.
        /// </summary>
        public object Model { get;  private set; }
    }
}