using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Domain.Models.NTDLIP
{
    /// <summary>
    /// Represents a Data Link
    /// </summary>
    public class DataLink : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DataLink"/> class.
        /// </summary>
        /// <param name="name">Name of the DataLink</param>
        /// <param name="category">Category of the Data Link</param>
        /// <param name="id">Database Id</param>
        public DataLink(string name, DataLinkCategory category, int id = default(int))
            : base(id)
        {
            Name = name;
            Category = category;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataLink"/> class.
        /// </summary>
        protected DataLink()
        {
        }

        /// <summary>
        /// Gets or sets the name of the <see cref="DataLink"/>.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Category of the <see cref="DataLink"/>.
        /// </summary>
        public DataLinkCategory Category { get; set; }

        /// <summary>
        /// Gets or sets CategoryId of the <see cref="DataLink"/>.
        /// </summary>
        [ForeignKey("Category")]
        public int? CategoryId { get; set; }
    }
}
