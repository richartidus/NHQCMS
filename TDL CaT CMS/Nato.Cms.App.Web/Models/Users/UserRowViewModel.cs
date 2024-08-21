using System;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.Users
{
    /// <summary>
    /// View model for a <see cref="User"/> being displayed in a table row.
    /// </summary>
    public class UserRowViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserRowViewModel"/> class.
        /// </summary>
        /// <param name="user"><see cref="User"/> being represented by the model.</param>
        public UserRowViewModel(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }

            Id = user.Id;
            Nation = user.Nationality.Name;
            Delegation = user.TryGetDefaultDelegation() != null ? user.TryGetDefaultDelegation().Name : string.Empty;
            Status = EnumHelper.GetValueDisplayName<Statuses>(user.Status);
            Name = user.DisplayName;
            Email = user.Email;
            Phone = user.Phone;
            Organisation = user.Organisation;
            Position = user.Position;
        }

        /// <summary>
        /// Gets the <see cref="DataStoreEntityBase.Id"/>.
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Gets the <see cref="User.DisplayName"/>.
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Gets the <see cref="NatoWorkingStructure.Name"/> of the <see cref="User.Nationality"/>.
        /// </summary>
        public string Nation { get; private set; }

        /// <summary>
        /// Gets the <see cref="NatoWorkingStructure.Name"/> of the <see cref="User.Delegation"/>.
        /// </summary>
        public string Delegation { get; private set; }

/// <summary>
/// Gets the <see cref="User.Status"/>.
/// </summary>
public string Status { get; private set; }

        /// <summary>
        /// Gets the <see cref="User.Organisation"/>.
        /// </summary>
        public string Organisation { get; private set; }

        /// <summary>
        /// Gets the <see cref="User.Position"/>.
        /// </summary>
        public string Position { get; private set; }

        /// <summary>
        /// Gets the <see cref="User.Email"/>.
        /// </summary>
        public string Email { get; private set; }

        /// <summary>
        /// Gets the <see cref="User.Phone"/>.
        /// </summary>
        public string Phone { get; private set; }
    }
}
