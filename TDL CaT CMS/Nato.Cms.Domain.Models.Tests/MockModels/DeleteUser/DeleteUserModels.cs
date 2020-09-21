using System;
using System.Collections.Generic;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels.Collaborations;

namespace Nato.Cms.Domain.Models.Tests.MockModels.DeleteUser
{
    /// <summary>
    /// Gets mock delete user models for use in tests.
    /// </summary>
    public static class DeleteUserModels
    {
        /// <summary>
        /// Gets a <see cref="DeleteUserCalendarEventsViewModel"/> for use in tests.
        /// </summary>
        /// <param name="canBeDeleted">Parameter to specify whether to return a valid to be deleted model or not.</param>
        /// <returns>A <see cref="DeleteUserCalendarEventsViewModel"/> for use in tests.</returns>
        public static DeleteUserCalendarEventsViewModel GetCalendarEventsViewModel(bool canBeDeleted = true)
        {
            var returnResult = default(DeleteUserCalendarEventsViewModel);
            if (canBeDeleted)
            {
                returnResult = new DeleteUserCalendarEventsViewModel(GetCalendarEventsRequest(true));
            }
            else
            {
                returnResult = new DeleteUserCalendarEventsViewModel(GetCalendarEventsRequest(false));
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserGlobalRoleHolderViewModel"/> for use in tests.
        /// </summary>
        /// <param name="canBeDeleted">Parameter to specify whether to return a valid to be deleted model or not.</param>
        /// <returns>A <see cref="DeleteUserGlobalRoleHolderViewModel"/> for use in tests.</returns>
        public static DeleteUserGlobalRoleHolderViewModel GetGlobalRoleHolderViewModel(bool canBeDeleted = true)
        {
            var returnResult = default(DeleteUserGlobalRoleHolderViewModel);
            if (canBeDeleted)
            {
                returnResult = new DeleteUserGlobalRoleHolderViewModel(GetGlobalRoleRequest(true));
            }
            else
            {
                returnResult = new DeleteUserGlobalRoleHolderViewModel(GetGlobalRoleRequest(false));
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserDocumentOriginatorViewModel"/> for use in tests.
        /// </summary>
        /// <param name="canBeDeleted">Parameter to specify whether to return a valid model or not.</param>
        /// <returns>A <see cref="DeleteUserDocumentOriginatorViewModel"/> for use in tests.</returns>
        public static DeleteUserDocumentOriginatorViewModel GetDocumentOriginatorViewModel(bool canBeDeleted = true)
        {
            var returnResult = default(DeleteUserDocumentOriginatorViewModel);
            if (canBeDeleted)
            {
                returnResult = new DeleteUserDocumentOriginatorViewModel(GetDocumentOriginatorRequest(true));
            }
            else
            {
                returnResult = new DeleteUserDocumentOriginatorViewModel(GetDocumentOriginatorRequest(false));
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserHeadOfBranchViewModel"/> to be used in tests.
        /// </summary>
        /// <param name="canBeDeleted">Parameter to specify whether to return a valid to be deleted model or not.</param>
        /// <returns>A <see cref="DeleteUserHeadOfBranchViewModel"/> to be used in test.</returns>
        public static DeleteUserHeadOfBranchViewModel GetHeadOfBranchViewModel(bool canBeDeleted = true)
        {
            var returnResult = new DeleteUserHeadOfBranchViewModel();
            if (canBeDeleted)
            {
                returnResult = new DeleteUserHeadOfBranchViewModel(GetHeadOfBranchRequest(true));
            }
            else
            {
                returnResult = new DeleteUserHeadOfBranchViewModel(GetHeadOfBranchRequest(false));
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserDocumentCheckedOutViewModel"/> for use in tests.
        /// </summary>
        /// <param name="canBeDeleted">Parameter to specify whether to return a valid model or not.</param>
        /// <returns>A <see cref="DeleteUserDocumentCheckedOutViewModel"/> for use in tests.</returns>
        public static DeleteUserDocumentCheckedOutViewModel GetDocumentCheckedOutViewModel(bool canBeDeleted = true)
        {
            var returnResult = default(DeleteUserDocumentCheckedOutViewModel);
            if (canBeDeleted)
            {
                returnResult = new DeleteUserDocumentCheckedOutViewModel(GetDocumentCheckedOutRequest(true));
            }
            else
            {
                returnResult = new DeleteUserDocumentCheckedOutViewModel(GetDocumentCheckedOutRequest(false));
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserDocumentReviewerViewModel"/> for use in tests.
        /// </summary>
        /// <param name="canBeDeleted">Optional parameter to specify whether or not to return a valid <see cref="DeleteUserDocumentReviewerViewModel"/> or not.</param>
        /// <returns>A <see cref="DeleteUserDocumentReviewerViewModel"/> for use in tests.</returns>
        public static DeleteUserDocumentReviewerViewModel GetDocumentReviewerViewModel(bool canBeDeleted = true)
        {
            var returnResult = default(DeleteUserDocumentReviewerViewModel);
            if (canBeDeleted)
            {
                returnResult = new DeleteUserDocumentReviewerViewModel(GetDocumentReviewerRequest(true));
            }
            else
            {
                returnResult = new DeleteUserDocumentReviewerViewModel(GetDocumentReviewerRequest(false));
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserMeetingAttendeeViewModel"/> for use in tests.
        /// </summary>
        /// <param name="canBeDeleted">Optional parameter to specify whether to build the <see cref="DeleteUserMeetingAttendeeViewModel"/> with <see cref="Meeting"/>(s) associated.</param>
        /// <returns>A <see cref="DeleteUserMeetingAttendeeViewModel"/> for use in tests.</returns>
        public static DeleteUserMeetingAttendeeViewModel GetMeetingAttendeeViewModel(bool canBeDeleted = true)
        {
            var returnResult = default(DeleteUserMeetingAttendeeViewModel);
            if (canBeDeleted)
            {
                returnResult = new DeleteUserMeetingAttendeeViewModel(GetMeetingAttendeeRequest(true));
            }
            else
            {
                returnResult = new DeleteUserMeetingAttendeeViewModel(GetMeetingAttendeeRequest(false));
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserCalendarEventsRequest"/> for use in tests.
        /// </summary>
        /// <param name="canBeDeleted">Optional parameter to specify whether to build the <see cref="DeleteUserCalendarEventsRequest"/> with <see cref="DeleteUserCalendarEventItemRequest"/>(s) associated</param>
        /// <returns>A <see cref="DeleteUserCalendarEventsRequest"/>.</returns>
        public static DeleteUserCalendarEventsRequest GetCalendarEventsRequest(bool canBeDeleted = true)
        {
            var returnResult = default(DeleteUserCalendarEventsRequest);
            if (canBeDeleted)
            {
                returnResult = new DeleteUserCalendarEventsRequest()
                {
                    CalendarEvents = new List<DeleteUserCalendarEventItemRequest>(),
                    UserId = 1
                };
            }
            else
            {
                returnResult = new DeleteUserCalendarEventsRequest()
                {
                    CalendarEvents = new List<DeleteUserCalendarEventItemRequest>()
                    {
                        new DeleteUserCalendarEventItemRequest(),
                        new DeleteUserCalendarEventItemRequest(),
                        new DeleteUserCalendarEventItemRequest()
                    },
                    UserId = 1
                };
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserGlobalRoleRequest"/> for use in tests.
        /// </summary>
        /// <param name="canBeDeleted">Parameter to specify whether to return a valid to be deleted model or not.</param>
        /// <returns>A <see cref="DeleteUserGlobalRoleRequest"/> for use in tests.</returns>
        public static DeleteUserGlobalRoleRequest GetGlobalRoleRequest(bool canBeDeleted = true)
        {
            var returnResult = default(DeleteUserGlobalRoleRequest);
            if (canBeDeleted)
            {
                returnResult = new DeleteUserGlobalRoleRequest()
                {
                    IsDirector = false,
                    IsDeputyDirector = false,
                    IsNationalCoViceChairman = false,
                    IsDgims = false,
                    IsLastiHubPublishingMember = false,
                    UserId = 1
                };
            }
            else
            {
                returnResult = new DeleteUserGlobalRoleRequest()
                {
                    IsDirector = true,
                    IsDeputyDirector = true,
                    IsNationalCoViceChairman = true,
                    IsDgims = true,
                    IsLastiHubPublishingMember = true,
                    UserId = 1
                };
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserDocumentOriginatorRequest"/> for use in tests.
        /// </summary>
        /// <param name="canBeDeleted">Parameter to specify whether to return a valid to be deleted model or not.</param>
        /// <returns>A <see cref="DeleteUserDocumentOriginatorRequest"/> for use in tests.</returns>
        public static DeleteUserDocumentOriginatorRequest GetDocumentOriginatorRequest(bool canBeDeleted = true)
        {
            var returnResult = default(DeleteUserDocumentOriginatorRequest);
            if (canBeDeleted)
            {
                returnResult = new DeleteUserDocumentOriginatorRequest()
                {
                    OriginatorsDocuments = new List<ImsDocument>(),
                    UserId = 1
                };
            }
            else
            {
                returnResult = new DeleteUserDocumentOriginatorRequest()
                {
                    OriginatorsDocuments = new List<ImsDocument>()
                    {
                        DocumentModels.GetValidImsmDocument(1),
                        DocumentModels.GetValidImsmDocument(2),
                        DocumentModels.GetValidImsmDocument(3)
                    },
                    UserId = 1
                };
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserCollaborationOriginatorRequest"/> for use in tests.
        /// </summary>
        /// <param name="canBeDeleted">Parameter to specify whether to return a valid to be deleted model or not.</param>
        /// <returns>A <see cref="DeleteUserCollaborationOriginatorRequest"/> for use in tests.</returns>
        public static DeleteUserCollaborationOriginatorRequest GetCollaborationtOriginatorRequest(bool canBeDeleted = true)
        {
            var returnResult = default(DeleteUserCollaborationOriginatorRequest);
            if (canBeDeleted)
            {
                returnResult = new DeleteUserCollaborationOriginatorRequest()
                {
                    Collaborations = new List<DocumentCollaboration>(),
                    UserId = 1
                };
            }
            else
            {
                returnResult = new DeleteUserCollaborationOriginatorRequest()
                {
                    Collaborations = new List<DocumentCollaboration>()
                    {
                        DocumentCollaborationModels.GetCollaboration(DateTime.Now, 1),
                        DocumentCollaborationModels.GetCollaboration(DateTime.Now, 2),
                        DocumentCollaborationModels.GetCollaboration(DateTime.Now, 3)
                    },
                    UserId = 1
                };
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserHeadOfBranchRequest"/> to be used in tests.
        /// </summary>
        /// <param name="canBeDeleted">Parameter to specify whether to return a valid to be deleted model or not.</param>
        /// <returns>A <see cref="DeleteUserDocumentOriginatorRequest"/> for use in tests.</returns>
        public static DeleteUserHeadOfBranchRequest GetHeadOfBranchRequest(bool canBeDeleted = true)
        {
            var returnResult = default(DeleteUserHeadOfBranchRequest);
            if (canBeDeleted)
            {
                returnResult = new DeleteUserHeadOfBranchRequest()
                {
                    Branches = new List<Branch>(),
                    UserId = 1
                };
            }
            else
            {
                returnResult = new DeleteUserHeadOfBranchRequest()
                {
                    Branches = new List<Branch>()
                    {
                        BranchModels.GetBranch(1),
                        BranchModels.GetBranch(2),
                        BranchModels.GetBranch(3)
                    },
                    UserId = 1
                };
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserLastGroupManagerRequest"/> for use in tests.
        /// </summary>
        /// <param name="canBeDeleted">Optional parameter to determine whether a valid or invalid request object gets returned.</param>
        /// <returns>A <see cref="DeleteUserLastGroupManagerRequest"/> for use in tests.</returns>
        public static DeleteUserLastGroupManagerRequest GetLastGroupManagerRequest(bool canBeDeleted = true)
        {
            var returnResult = default(DeleteUserLastGroupManagerRequest);
            if (canBeDeleted)
            {
                returnResult = new DeleteUserLastGroupManagerRequest()
                {
                    Groups = new List<Group>(),
                    UserId = 1
                };
            }
            else
            {
                returnResult = new DeleteUserLastGroupManagerRequest()
                {
                    Groups = new List<Group>()
                    {
                        GetGroupWithLastRole(1, AccountRole.GroupManager),
                        GetGroupWithLastRole(2, AccountRole.GroupManager),
                        GetGroupWithLastRole(3, AccountRole.GroupManager)
                    },
                    UserId = 1
                };
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserLastHeadOfDelegationRequest"/> for use in tests.
        /// </summary>
        /// <param name="canBeDeleted">Optional parameter to determine whether a valid or invalid request object gets returned.</param>
        /// <returns>A <see cref="DeleteUserLastHeadOfDelegationRequest"/> for use in tests.</returns>
        public static DeleteUserLastHeadOfDelegationRequest GetLastHeadOfDelegationRequest(bool canBeDeleted = true)
        {
            var returnResult = default(DeleteUserLastHeadOfDelegationRequest);
            if (canBeDeleted)
            {
                returnResult = new DeleteUserLastHeadOfDelegationRequest()
                {
                    Groups = new List<Group>(),
                    UserId = 1
                };
            }
            else
            {
                returnResult = new DeleteUserLastHeadOfDelegationRequest()
                {
                    Groups = new List<Group>()
                    {
                        GetGroupWithLastRole(1, AccountRole.HeadOfDelegation),
                        GetGroupWithLastRole(2, AccountRole.HeadOfDelegation),
                        GetGroupWithLastRole(3, AccountRole.HeadOfDelegation)
                    },
                    UserId = 1
                };
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserDocumentCheckedOutRequest"/> to be used in tests.
        /// </summary>
        /// <param name="canBeDeleted">Optional parameter to determine whether a valid or invalid request object gets returned.</param>
        /// <returns>A <see cref="DeleteUserDocumentCheckedOutRequest"/> for use in tests.</returns>
        public static DeleteUserDocumentCheckedOutRequest GetDocumentCheckedOutRequest(bool canBeDeleted = true)
        {
            var returnResult = default(DeleteUserDocumentCheckedOutRequest);
            if (canBeDeleted)
            {
                returnResult = new DeleteUserDocumentCheckedOutRequest()
                {
                    CheckedOutDocuments = new List<Document>(),
                    UserId = 1,
                    DeleteUserBackgroundTask = new BackgroundTasks.DeleteUserBackgroundTask
                    {
                        Owner = new User
                        {
                            NatoRankTitle = new NatoRankTitle(),
                            Nationality = new NatoWorkingStructures.Nation("GBR")
                        },
                        UserPendingDeletion = new User()
                    }
                };
            }
            else
            {
                returnResult = new DeleteUserDocumentCheckedOutRequest()
                {
                    CheckedOutDocuments = new List<Document>()
                    {
                        DocumentModels.GetValidChangeProposal(1),
                        DocumentModels.GetValidChangeProposal(2),
                        DocumentModels.GetValidChangeProposal(3)
                    },
                    UserId = 1,
                    DeleteUserBackgroundTask = new BackgroundTasks.DeleteUserBackgroundTask
                    {
                        Owner = new User
                        {
                            NatoRankTitle = new NatoRankTitle(),
                            Nationality = new NatoWorkingStructures.Nation("GBR")
                        },
                        UserPendingDeletion = new User()
                    }
                };
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserDocumentReviewerRequest"/> for use in tests.
        /// </summary>
        /// <param name="canBeDeleted">Optional parameter to specify whether to return a valid to be deleted <see cref="DeleteUserDocumentReviewerRequest"/> or not.</param>
        /// <returns>A <see cref="DeleteUserDocumentReviewerRequest"/> for use in tests.</returns>
        public static DeleteUserDocumentReviewerRequest GetDocumentReviewerRequest(bool canBeDeleted = true)
        {
            var returnResult = default(DeleteUserDocumentReviewerRequest);
            if (canBeDeleted)
            {
                returnResult = new DeleteUserDocumentReviewerRequest()
                {
                    UserId = 1,
                    ReviewLines = new List<DgwmWorkflowReviewLine>()
                };
            }
            else
            {
                returnResult = new DeleteUserDocumentReviewerRequest()
                {
                    UserId = 1,
                    ReviewLines = new List<DgwmWorkflowReviewLine>()
                    {
                        DgwmWorkflowModels.GetValidDgwmWorkflowReviewLine(1),
                        DgwmWorkflowModels.GetValidDgwmWorkflowReviewLine(2),
                        DgwmWorkflowModels.GetValidDgwmWorkflowReviewLine(3)
                    },
                };
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserMeetingAttendeeRequest"/> for use in tests.
        /// </summary>
        /// <param name="withMeetings">Optional parameter to specify whether to build the <see cref="DeleteUserMeetingAttendeeRequest"/> with <see cref="Meeting"/>(s) associated.</param>
        /// <returns>A <see cref="DeleteUserMeetingAttendeeRequest"/> for use in tests.</returns>
        public static DeleteUserMeetingAttendeeRequest GetMeetingAttendeeRequest(bool withMeetings = true)
        {
            var returnResult = default(DeleteUserMeetingAttendeeRequest);
            if (withMeetings)
            {
                returnResult = new DeleteUserMeetingAttendeeRequest()
                {
                    UserId = 1,
                    ActiveMeetingsUserIsAttending = new List<Meeting>()
                    {
                        MeetingModels.GetValidMeeting(1),
                        MeetingModels.GetValidMeeting(2),
                        MeetingModels.GetValidMeeting(3)
                    }
                };
            }
            else
            {
                returnResult = new DeleteUserMeetingAttendeeRequest()
                {
                    UserId = 1,
                    ActiveMeetingsUserIsAttending = new List<Meeting>()
                };
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting a <see cref="Group"/> with only 1 account role.
        /// </summary>
        /// <param name="groupId">The Id of the <see cref="Group"/>.</param>
        /// <param name="role">The role to give the <see cref="Group"/> <see cref="User"/>.</param>
        /// <returns>A <see cref="Group"/>.</returns>
        private static Group GetGroupWithLastRole(int groupId, AccountRole role)
        {
            var group = new Group($"Group {groupId}", groupId);
            var user = UserModels.GetValidUser();
            user.Accounts.Add(AccountModels.CreateUserAccountLinkedToGroup(group, role));
            return group;
        }
    }
}
