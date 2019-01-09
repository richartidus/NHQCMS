using System.ComponentModel.DataAnnotations;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Users
{
    /// <summary>
    /// View model for checks to see if a <see cref="User"/> can be deleted.
    /// </summary>
    public class DeleteUserChecksViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserChecksViewModel"/> class.
        /// </summary>
        /// <param name="user">The <see cref="User"/> being deleted.</param>
        public DeleteUserChecksViewModel(User user)
        {
            user.EnsureNotNull(nameof(user));

            UserId = user.Id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserChecksViewModel"/> class.
        /// </summary>
        public DeleteUserChecksViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/> to delete.
        /// </summary>
        [Required]
        public int? UserId { get; set; }
    }
}