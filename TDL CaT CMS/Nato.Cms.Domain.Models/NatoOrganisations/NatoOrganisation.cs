namespace Nato.Cms.Domain.Models.NatoOrganisations
{
    /// <summary>
    /// Represents an organisation that operates within NATO.
    /// </summary>
    public abstract class NatoOrganisation : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NatoOrganisation"/> class.
        /// </summary>
        /// <param name="id">Data store ID for the entity.</param>
        protected NatoOrganisation(int id)
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoOrganisation"/> class.
        /// </summary>
        /// <remarks>
        /// Constructor used for lazy loading from EF.
        /// </remarks>
        protected NatoOrganisation()
        {
        }
    }
}
