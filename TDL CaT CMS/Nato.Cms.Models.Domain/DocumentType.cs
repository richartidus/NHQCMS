namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Abstract class that
    /// </summary>
    public abstract class DocumentType : DataStoreEntityBase
    {
        /// <summary>
        /// Constructor for EF
        /// </summary>
        protected DocumentType()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name">Name of the type</param>
        /// <param name="isDeprecated">Whether document type is deprecated</param>
        protected DocumentType(string name, bool isDeprecated)
        {
            Name = name;
            IsDeprecated = isDeprecated;
        }

        /// <summary>
        /// Name of the document type
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Marks whether the document type is deprecated and new documents of this type can be submitted
        /// </summary>
        public bool IsDeprecated { get; private set; }

        /// <summary>
        /// Whether the system can create new documents of this type.
        /// </summary>
        public bool CanCreate { get; set; }

        /// <summary>
        /// Group type that documents of this type can be submitted to
        /// </summary>
        public GroupType? GroupTypeSubmissibleTo { get; private set; }
    }
}
