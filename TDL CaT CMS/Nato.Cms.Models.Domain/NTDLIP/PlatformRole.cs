namespace Nato.Cms.Models.Domain.NTDLIP
{
    /// <summary>
    /// Represent a role of a platform
    /// </summary>
    public class PlatformRole : DataStoreEntityBase
    {
        /// <summary>
        /// Constructory for EF
        /// </summary>
        protected PlatformRole()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name">Name of the role</param>
        /// <param name="id">Id of the platform</param>
        public PlatformRole(string name, int id = default(int))
            : base(id)
        {
            Name = name;
        }

        /// <summary>
        /// Name of the role
        /// </summary>
        public string Name { get; set; }
    }
}
