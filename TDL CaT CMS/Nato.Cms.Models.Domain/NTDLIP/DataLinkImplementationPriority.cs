namespace Nato.Cms.Models.Domain.NTDLIP
{
    /// <summary>
    /// Represents that priority of a data link implementation
    /// </summary>
    public class DataLinkImplementationPriority:DataStoreEntityBase<DataLinkImplementationPriority,int>
    {
        /// <summary>
        /// Name of the priority
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Constructor for EF
        /// </summary>
        protected DataLinkImplementationPriority() { }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name">Name of the priority</param>
        /// <param name="id">Database Id of the priority</param>
        public DataLinkImplementationPriority(string name, int id = default(int)) : base(id)
        {
            Name = name;
        }
    }
}
