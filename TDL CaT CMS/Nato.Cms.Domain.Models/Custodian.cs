using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Custodians are entities who are reponsible for <see cref="ConfigurationItem"/>s within the CMS.
    /// </summary>
    public abstract class Custodian : DocumentOwner
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Custodian"/> class.
        /// </summary>
        /// <remarks>
        /// Constructor used for loading from EF. Cannot be private or lazy loading breaks.
        /// </remarks>
        protected Custodian()
        {
        }

        public int UserId { get; set; }

        public string Fullname { get; set; }
    }
}
