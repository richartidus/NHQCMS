using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain.NTDLIP
{
    /// <summary>
    /// Represents a Data Link
    /// </summary>
    public class DataLink : DataStoreEntityBase<DataLink, int>
    {
        /// <summary>
        /// Name of the Data Link
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// DataLink category
        /// </summary>
        public DataLinkCategory Category { get; set; }
        
        /// <summary>
        /// Id used by EF
        /// </summary>
        [ForeignKey("Category")]
        public int? CategoryId { get; set; }

        /// <summary>
        /// Constructor for EF
        /// </summary>
        protected DataLink() { }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name">Name of the DataLink</param>
        /// <param name="category">Category of the Data Link</param>
        /// <param name="id">Database Id</param>
        public DataLink(string name, DataLinkCategory category, int id = default(int)) : base(id)
        {
            Name = name;
            Category = category;
        }

        
    }
}
