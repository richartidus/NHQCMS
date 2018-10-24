using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Users
{
    /// <summary>
    /// View model to delete a user.
    /// </summary>
    public class DeleteUserViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserViewModel"/> class.
        /// </summary>
        /// <param name="user">The user to build the view model with.</param>
        public DeleteUserViewModel(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "Cannot be null.");
            }

            UserId = user.Id;
            UserName = user.FullName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserViewModel"/> class.
        /// </summary>
        /// <remarks>
        /// Required for EF model binding.
        /// </remarks>
        public DeleteUserViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/> to delete.
        /// </summary>
        [Required]
        public int? UserId { get; set; }

        /// <summary>
        /// Gets or sets the name of the <see cref="User"/> being deleted.
        /// </summary>
        public string UserName { get; set; }
    }
}