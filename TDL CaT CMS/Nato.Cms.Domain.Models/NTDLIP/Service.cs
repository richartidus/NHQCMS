namespace Nato.Cms.Domain.Models.NTDLIP
{
    /// <summary>
    /// Represents a Military service
    /// </summary>
    public class Service : DataStoreEntityBase
    {
        /// <summary>
        /// Constructor for EF;
        /// </summary>
        protected Service()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name">Name of the service</param>
        /// <param name="id">Database Id of the service</param>
        public Service(string name, int id = default(int))
            : base(id)
        {
            Name = name;
        }

        /// <summary>
        /// Name of the service
        /// </summary>
        public string Name { get; set; }
    }
}
