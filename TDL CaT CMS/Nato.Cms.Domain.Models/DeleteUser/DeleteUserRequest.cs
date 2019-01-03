using System.Collections.Generic;

namespace Nato.Cms.Domain.Models.DeleteUser
{
    /// <summary>
    /// A request object containing details on whether a <see cref="User"/> can be deleted or not.
    /// </summary>
    public class DeleteUserRequest
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserRequest"/> class.
        /// </summary>
        public DeleteUserRequest()
        {
        }

        /// <summary>
        /// Gets or sets an object containing details on which <see cref="CmsGlobalRole"/>s the <see cref="User"/> holds.
        /// </summary>
        public DeleteUserGlobalRoleRequest GlobalRoleCheck { get; set; }

        /// <summary>
        /// Gets or sets an object containing details of all the <see cref="ImsDocument"/>(s) where the <see cref="User"/> is the <see cref="ImsDocument.OriginatingUser"/>.
        /// </summary>
        public DeleteUserDocumentOriginatorRequest DocumentOriginatorCheck { get; set; }

        /// <summary>
        /// Gets or sets an object containing details of all <see cref="Branch"/>(s) where the <see cref="User"/> is the <see cref="Branch.BranchHead"/>.
        /// </summary>
        public DeleteUserHeadOfBranchRequest HeadOfBranchCheck { get; set; }

        /// <summary>
        /// Gets or sets an object containing details of all <see cref="Group"/>(s) where the <see cref="User"/> is the the last Group Manager.
        /// </summary>
        public DeleteUserLastGroupManagerRequest LastGroupManagerCheck { get; set; }

        /// <summary>
        /// Gets or sets an object containing details of all <see cref="Group"/>(s) where the <see cref="User"/> is the last Head of Delegation.
        /// </summary>
        public DeleteUserLastHeadOfDelegationRequest LastHeadOfDelegationCheck { get; set; }

        /// <summary>
        /// Gets or sets an object containing details of all <see cref="Meeting"/>s where the <see cref="User"/> is on the list of <see cref="Meeting.Attendees"/>.
        /// </summary>
        public DeleteUserMeetingAttendeeRequest MeetingAttendeeCheck { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="User"/> the delete request object is for.
        /// </summary>
        public User User { get; set; }

        /// <summary>
        /// Gets a value indicating whether all the check request IsValid properties return true.
        /// </summary>
        public bool IsValid
        {
            get
            {
                var checksToValidate = new List<bool>()
                {
                    GlobalRoleCheck.IsValid,
                    DocumentOriginatorCheck.IsValid,
                    HeadOfBranchCheck.IsValid,
                    LastHeadOfDelegationCheck.IsValid
                };

                return checksToValidate.TrueForAll(check => check);
            }
        }
    }
}
