using Nato.Cms.Domain.Models.Enums;
using System.Collections.Generic;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents nhqc3s Global Role.
    /// </summary>
    public class Nhqc3sGlobalRole : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Nhqc3sGlobalRole"/> class.
        /// </summary>
        public Nhqc3sGlobalRole()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Nhqc3sGlobalRole"/> class.
        /// </summary>
        /// <param name="id">The database ID for the role</param>
        public Nhqc3sGlobalRole(int id)
            : base(id)
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="User"/> that has been associated to the role
        /// </summary>
        public virtual User User { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/> that has been associated for the <see cref="Nhqc3sGlobalRole"/>.
        /// </summary>
        public int? UserId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="GlobalRole"/> that the user has been associated to
        /// </summary>
        public GlobalRole Role { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="ICollection{ImsDocument}"/> navigation property
        /// </summary>
        public ICollection<ImsDocument> ImsDocuments { get; set; }
    }
}
