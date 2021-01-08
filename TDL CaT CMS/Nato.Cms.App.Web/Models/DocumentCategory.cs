namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Model for a Document Category.
    /// </summary>
    public class DocumentCategory
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentCategory"/> class.
        /// </summary>
        public DocumentCategory(int id, string name)
        {
            Id = id;
            Name = name;
        }

        /// <summary>
        /// Gets or sets the Id
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets th Name
        /// </summary>
        public string Name { get; set; }
    }
}