using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Abstract class that
    /// </summary>
    public abstract class DocumentType : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentType"/> class.
        /// </summary>
        /// <param name="name">Name of the type</param>
        /// <param name="isDeprecated">Whether document type is deprecated</param>
        protected DocumentType(string name, bool isDeprecated)
        {
            Name = name;
            IsDeprecated = isDeprecated;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentType"/> class.
        /// </summary>
        /// <remarks>Entity Framework constructor.</remarks>
        protected DocumentType()
        {
        }

        /// <summary>
        /// Gets the name of the document type.
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the document type is deprecated and new documents of this type can be submitted.
        /// </summary>
        public bool IsDeprecated { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the system can create new documents of this type.
        /// </summary>
        public bool CanCreate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="DocumentType"/>
        /// needs to be submitted to a <see cref="Meeting"/>.
        /// </summary>
        public bool RequiresMeeting { get; set; }

        /// <summary>
        /// Gets the group type that documents of this type can be submitted to
        /// </summary>
        public GroupType? GroupTypeSubmissibleTo { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the document type can be created by any user type.
        /// </summary>
        public bool AllowAllCreate { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Permission"/> required to create the type of document.
        /// </summary>
        public Permission CreatePermission { get; set; }
    }
}
