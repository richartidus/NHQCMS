namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a service for a military entity.
    /// </summary>
    public class MilitaryService : DataStoreEntityBase
    {
        /// <summary>
        /// Indicates the required length for the <see cref="Abbreviation"/> property.
        /// </summary>
        public const int AbbreviationLength = 2;

        /// <summary>
        /// Initializes a new instance of the <see cref="MilitaryService"/> class.
        /// </summary>
        /// <param name="id">Id of the military service.</param>
        /// <param name="name">Name of the service</param>
        /// <param name="abbreviation">Abbreviation of the service</param>
        public MilitaryService(string name, string abbreviation, int id = default(int))
            : base(id)
        {
            Name = name;
            Abbreviation = abbreviation;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MilitaryService"/> class.
        /// </summary>
        /// <remarks>Required by Entity Framework.</remarks>
        protected MilitaryService()
        {
        }

        /// <summary>
        /// Gets or sets the name of the service.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the abbreviation of the service.
        /// </summary>
        public string Abbreviation { get; set; }
    }
}
