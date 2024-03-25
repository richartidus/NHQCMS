using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.RequestAccess
{
    /// <summary>
    /// View model for the confirm user details modal.
    /// </summary>
    public class ConfirmUserDetailsViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ConfirmUserDetailsViewModel"/> class.
        /// </summary>
        /// <param name="model">The model to build this view model with.</param>
        public ConfirmUserDetailsViewModel(AccessRequestViewModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model), "Cannot be null.");
            }

            if (model.Status.HasValue)
            {
                Status = model.Status.Value;
            }

            FirstName = model.FirstName;
            LastName = model.LastName;
            Email = model.Email;
            Reason = model.Reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfirmUserDetailsViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        protected ConfirmUserDetailsViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the status of the user requesting access to the system.
        /// </summary>
        public Statuses Status { get; set; }

        /// <summary>
        /// Gets or sets the title of the user requesting access to the system.
        /// </summary>
        [Display(Name = "Title / Rank")]
        public string TitleOrRank { get; set; }

        /// <summary>
        /// Gets or sets the FirstName of the user requesting access to the system.
        /// </summary>
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the last name of the user requesting access to the system.
        /// </summary>
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the nationality of the user requesting access to the system.
        /// </summary>
        public string Nationality { get; set; }

        /// <summary>
        /// Gets or sets the delegation of the user requesting access to the system.
        /// </summary>
        public string Delegation { get; set; }

        /// <summary>
        /// Gets or sets the Organisation of the user requesting access to the system.
        /// </summary>
        public string Organisation { get; set; }

        /// <summary>
        /// Gets or sets the email address of the user requesting access to the system.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the reason that the user is requesting access to the system.
        /// </summary>
        public string Reason { get; set; }
    }
}