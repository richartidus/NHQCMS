namespace Nato.Cms.Domain.Models.DeleteUser.Enums
{
    /// <summary>
    /// Enum for the different delete user request types.
    /// </summary>
    public enum DeleteUserRequestType
    {
        /// <summary>
        /// For the <see cref="DeleteUserCollaborationOriginatorRequest"/>.
        /// </summary>
        CollaborationOriginator = 0,

        /// <summary>
        /// For the <see cref="DeleteUserDocumentCheckedOutRequest"/>.
        /// </summary>
        DocumentCheckedOut = 1,

        /// <summary>
        /// For the <see cref="DeleteUserDocumentOriginatorRequest"/>.
        /// </summary>
        DocumentOriginator = 2,

        /// <summary>
        /// For the <see cref="DeleteUserDocumentReviewerRequest"/>.
        /// </summary>
        DocumentReviewer = 3,

        /// <summary>
        /// For the <see cref="DeleteUserGlobalRoleRequest"/>.
        /// </summary>
        GlobalRole = 4,

        /// <summary>
        /// For the <see cref="DeleteUserHeadOfBranchRequest"/>.
        /// </summary>
        HeadOfBranch = 5,

        /// <summary>
        /// For the <see cref="DeleteUserLastGroupManagerRequest"/>.
        /// </summary>
        LastGroupManager = 6,

        /// <summary>
        /// For the <see cref="DeleteUserLastHeadOfDelegationRequest"/>.
        /// </summary>
        LastHeadOfDelegation = 7,

        /// <summary>
        /// For the <see cref="DeleteUserMeetingAttendeeRequest"/>.
        /// </summary>
        MeetingAttendee = 8,

        /// <summary>
        /// For the <see cref="DeleteUserCalendarEventsRequest"/>.
        /// </summary>
        CalendarEvents = 9
    }
}
