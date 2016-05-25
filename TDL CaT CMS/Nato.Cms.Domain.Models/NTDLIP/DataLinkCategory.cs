namespace Nato.Cms.Domain.Models.NTDLIP
{
    /// <summary>
    /// Represents a category of data link
    /// </summary>
    public class DataLinkCategory : DataStoreEntityBase
    {
        /// <summary>
        /// Constructor for use by EF
        /// </summary>
        protected DataLinkCategory()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name">Name of the category</param>
        /// <param name="id">Database Id of the category</param>
        public DataLinkCategory(string name, int id = default(int))
            : base(id)
        {
            Name = name;
        }

        /// <summary>
        /// Name of the category
        /// </summary>
        public string Name { get; set; }
    }
}
