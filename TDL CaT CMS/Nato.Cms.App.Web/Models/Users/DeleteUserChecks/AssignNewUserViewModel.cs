using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Models.Editors.SearchTypeAheadEditor;
using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for assigning a new <see cref="User"/> based on the context.
    /// </summary>
    public class AssignNewUserViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AssignNewUserViewModel"/> class.
        /// </summary>
        public AssignNewUserViewModel()
        {
        }

        /// <summary>
        /// Gets or sets an Id based on the context assigning a new <see cref="User"/>.
        /// </summary>
        public int ContextId { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/> to delete.
        /// </summary>
        [Required]
        public int? UserId { get; set; }

        /// <summary>
        /// Gets or sets the the context of what the new <see cref="User"/> is being assigned to.
        /// </summary>
        [Required]
        public AssignNewUserContext? Context { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="SearchTypeAheadEditorModel"/> to select a new <see cref="User"/>.
        /// </summary>
        [Required]
        public SearchTypeAheadEditorModel NewUser { get; set; } = new SearchTypeAheadEditorModel();

        /// <summary>
        /// Gets a value indicating whether the context in which to reassign a user.
        /// </summary>
        public bool IsGlobalRole
        {
            get
            {
                var returnResult = false;

                switch (Context)
                {
                    case AssignNewUserContext.NewDirector:
                    case AssignNewUserContext.NewDeputyDirector:
                    case AssignNewUserContext.NewNationalCoViceChairman:
                    case AssignNewUserContext.NewDgims:
                    case AssignNewUserContext.NewiHubPublisher:
                        returnResult = true;
                        break;
                }

                return returnResult;
            }
        }
    }
}