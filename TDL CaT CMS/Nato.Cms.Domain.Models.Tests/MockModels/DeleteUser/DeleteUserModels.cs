using System.Collections.Generic;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.Domain.Models.Tests.MockModels.DeleteUser
{
    /// <summary>
    /// Gets mock delete user models for use in tests.
    /// </summary>
    public static class DeleteUserModels
    {
        /// <summary>
        /// Gets a <see cref="DeleteUserChecksViewModel"/> for use in tests.
        /// </summary>
        /// <param name="validToBeDeleted">Parameter to specify whether to return a validToBeDeleted model or not.</param>
        /// <returns>A <see cref="DeleteUserChecksViewModel"/> for use in tests.</returns>
        public static DeleteUserChecksViewModel GetDeleteUserChecksViewModel(bool validToBeDeleted = true)
        {
            var returnResult = default(DeleteUserChecksViewModel);
            if (validToBeDeleted)
            {
                returnResult = new DeleteUserChecksViewModel()
                {
                    DocumentOriginatorViewModel = GetDocumentOriginatorViewModel(),
                    GlobalRoleHolderViewModel = GetGlobalRoleHolderViewModel(),
                    HeadOfBranchViewModel = GetHeadOfBranchViewModel(),
                    UserId = 1
                };
            }
            else
            {
                returnResult = new DeleteUserChecksViewModel()
                {
                    DocumentOriginatorViewModel = GetDocumentOriginatorViewModel(false),
                    GlobalRoleHolderViewModel = GetGlobalRoleHolderViewModel(false),
                    HeadOfBranchViewModel = GetHeadOfBranchViewModel(),
                    UserId = 1
                };
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserGlobalRoleHolderViewModel"/> for use in tests.
        /// </summary>
        /// <param name="validToBeDeleted">Parameter to specify whether to return a validToBeDeleted model or not.</param>
        /// <returns>A <see cref="DeleteUserGlobalRoleHolderViewModel"/> for use in tests.</returns>
        public static DeleteUserGlobalRoleHolderViewModel GetGlobalRoleHolderViewModel(bool validToBeDeleted = true)
        {
            var returnResult = default(DeleteUserGlobalRoleHolderViewModel);
            if (validToBeDeleted)
            {
                returnResult = new DeleteUserGlobalRoleHolderViewModel()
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
                returnResult = new DeleteUserGlobalRoleHolderViewModel()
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
        /// Gets a <see cref="DeleteUserDocumentOriginatorViewModel"/> for use in tests.
        /// </summary>
        /// <param name="validToBeDeleted">Parameter to specify whether to return a validToBeDeleted model or not.</param>
        /// <returns>A <see cref="DeleteUserDocumentOriginatorViewModel"/> for use in tests.</returns>
        public static DeleteUserDocumentOriginatorViewModel GetDocumentOriginatorViewModel(bool validToBeDeleted = true)
        {
            var returnResult = default(DeleteUserDocumentOriginatorViewModel);
            if (validToBeDeleted)
            {
                returnResult = new DeleteUserDocumentOriginatorViewModel()
                {
                    Documents = new List<DeleteUserDocumentOriginatorItemViewModel>(),
                    UserId = 1
                };
            }
            else
            {
                returnResult = new DeleteUserDocumentOriginatorViewModel()
                {
                    Documents = new List<DeleteUserDocumentOriginatorItemViewModel>()
                    {
                        new DeleteUserDocumentOriginatorItemViewModel(DocumentModels.GetValidImsmDocument(1)),
                        new DeleteUserDocumentOriginatorItemViewModel(DocumentModels.GetValidImsmDocument(2)),
                        new DeleteUserDocumentOriginatorItemViewModel(DocumentModels.GetValidImsmDocument(3))
                    },
                    UserId = 1
                };
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserRequest"/> for use in tests.
        /// </summary>
        /// <param name="validToBeDeleted">Parameter to specify whether to return a validToBeDeleted model or not.</param>
        /// <returns>A <see cref="DeleteUserRequest"/> for use in tests.</returns>
        public static DeleteUserRequest GetDeleteUserRequest(bool validToBeDeleted = true)
        {
            var returnResult = default(DeleteUserRequest);
            if (validToBeDeleted)
            {
                returnResult = new DeleteUserRequest()
                {
                    DocumentOriginatorCheck = GetDocumentOriginatorRequest(),
                    GlobalRoleCheck = GetGlobalRoleRequest(),
                    HeadOfBranchCheck = GetHeadOfBranchRequest(),
                    LastGroupManagerCheck = GetLastGroupManagerRequest(),
                    LastHeadOfDelegationCheck = GetLastHeadOfDelegationRequest(),
                    User = UserModels.GetValidUserWithAccount(1),
                    MeetingAttendeeCheck = GetMeetingAttendeeRequest()
                };
            }
            else
            {
                returnResult = new DeleteUserRequest()
                {
                    DocumentOriginatorCheck = GetDocumentOriginatorRequest(false),
                    GlobalRoleCheck = GetGlobalRoleRequest(false),
                    HeadOfBranchCheck = GetHeadOfBranchRequest(),
                    LastGroupManagerCheck = GetLastGroupManagerRequest(),
                    LastHeadOfDelegationCheck = GetLastHeadOfDelegationRequest(),
                    User = UserModels.GetValidUserWithAccount(1),
                    MeetingAttendeeCheck = GetMeetingAttendeeRequest()
                };
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserGlobalRoleRequest"/> for use in tests.
        /// </summary>
        /// <param name="validToBeDeleted">Parameter to specify whether to return a validToBeDeleted model or not.</param>
        /// <returns>A <see cref="DeleteUserGlobalRoleRequest"/> for use in tests.</returns>
        public static DeleteUserGlobalRoleRequest GetGlobalRoleRequest(bool validToBeDeleted = true)
        {
            var returnResult = default(DeleteUserGlobalRoleRequest);
            if (validToBeDeleted)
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
        /// <param name="validToBeDeleted">Parameter to specify whether to return a validToBeDeleted model or not.</param>
        /// <returns>A <see cref="DeleteUserDocumentOriginatorRequest"/> for use in tests.</returns>
        public static DeleteUserDocumentOriginatorRequest GetDocumentOriginatorRequest(bool validToBeDeleted = true)
        {
            var returnResult = default(DeleteUserDocumentOriginatorRequest);
            if (validToBeDeleted)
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
        /// Gets a <see cref="DeleteUserHeadOfBranchRequest"/> to be used in tests.
        /// </summary>
        /// <param name="validToBeDeleted">Parameter to specify wwhether to return a validToBeDeleted model or not.</param>
        /// <returns>A <see cref="DeleteUserDocumentOriginatorRequest"/> for use in tests.</returns>
        public static DeleteUserHeadOfBranchRequest GetHeadOfBranchRequest(bool validToBeDeleted = true)
        {
            var returnResult = new DeleteUserHeadOfBranchRequest();
            if (validToBeDeleted)
            {
                returnResult = new DeleteUserHeadOfBranchRequest()
                {
                    BranchesUserIsHeadOf = new List<Branch>(),
                    UserId = 1
                };
            }
            else
            {
                returnResult = new DeleteUserHeadOfBranchRequest()
                {
                    BranchesUserIsHeadOf = new List<Branch>()
                    {
                        new Branch()
                        {
                            Name = "N3C",
                            BranchHead = UserModels.GetValidUserWithAccount(2)
                        }
                    },
                    UserId = 1
                };
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserHeadOfBranchViewModel"/> to be used in tests.
        /// </summary>
        /// <param name="validToBeDeleted">Parameter to specify wwhether to return a validToBeDeleted model or not.</param>
        /// <returns>A <see cref="DeleteUserHeadOfBranchViewModel"/> to be used in test.</returns>
        public static DeleteUserHeadOfBranchViewModel GetHeadOfBranchViewModel(bool validToBeDeleted = true)
        {
            var returnResult = new DeleteUserHeadOfBranchViewModel();
            if (validToBeDeleted)
            {
                returnResult = new DeleteUserHeadOfBranchViewModel()
                {
                    Branches = new List<DeleteUserHeadOfBranchItemViewModel>(),
                    UserId = 1
                };
            }
            else
            {
                returnResult = new DeleteUserHeadOfBranchViewModel()
                {
                    Branches = new List<DeleteUserHeadOfBranchItemViewModel>()
                    {
                        new DeleteUserHeadOfBranchItemViewModel(new Branch()
                        {
                            Name = "N3C",
                            BranchHead = UserModels.GetValidUserWithAccount(2)
                        }),
                        new DeleteUserHeadOfBranchItemViewModel(new Branch()
                        {
                            Name = "N3B",
                            BranchHead = UserModels.GetValidUserWithAccount(2)
                        }),
                        new DeleteUserHeadOfBranchItemViewModel(new Branch()
                        {
                            Name = "N3C",
                            BranchHead = UserModels.GetValidUserWithAccount(2)
                        })
                    },
                    UserId = 1
                };
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserLastGroupManagerRequest"/> to be used in tests.
        /// </summary>
        /// <param name="validToBeDeleted">Parameter to specify whether to return a valid to be deleted model or not.</param>
        /// <returns>A <see cref="DeleteUserDocumentOriginatorRequest"/> for use in tests.</returns>
        public static DeleteUserLastGroupManagerRequest GetLastGroupManagerRequest(bool validToBeDeleted = true)
        {
            var returnResult = new DeleteUserLastGroupManagerRequest();
            if (validToBeDeleted)
            {
                returnResult = new DeleteUserLastGroupManagerRequest()
                {
                    GroupsUserIsLastGroupManagerOf = new List<Group>(),
                    UserId = 1,
                };
            }
            else
            {
                returnResult = new DeleteUserLastGroupManagerRequest()
                {
                    GroupsUserIsLastGroupManagerOf = new List<Group>()
                    {
                        GroupModels.GetValidGroup()
                    },
                    UserId = 1
                };
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserLastHeadOfDelegationRequest"/> to be used in tests.
        /// </summary>
        /// <param name="validToBeDeleted">Parameter to specify whether to return a valid to be deleted model or not.</param>
        /// <returns>A <see cref="DeleteUserLastHeadOfDelegationRequest"/> for use in tests.</returns>
        public static DeleteUserLastHeadOfDelegationRequest GetLastHeadOfDelegationRequest(bool validToBeDeleted = true)
        {
            var returnResult = new DeleteUserLastHeadOfDelegationRequest();
            if (validToBeDeleted)
            {
                returnResult = new DeleteUserLastHeadOfDelegationRequest()
                {
                    GroupsUserIsLastHeadOfDelegationOf = new List<Group>(),
                    UserId = 1,
                };
            }
            else
            {
                returnResult = new DeleteUserLastHeadOfDelegationRequest()
                {
                    GroupsUserIsLastHeadOfDelegationOf = new List<Group>()
                    {
                        GroupModels.GetValidGroup()
                    },
                    UserId = 1
                };
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserMeetingAttendeeRequest"/> to be used in tests.
        /// </summary>
        /// <param name="noMeetings">Parameter to specify whether to return empty list of <see cref="Meeting"/>s or not.</param>
        /// <returns>A <see cref="DeleteUserMeetingAttendeeRequest"/> for use in tests.</returns>
        public static DeleteUserMeetingAttendeeRequest GetMeetingAttendeeRequest(bool noMeetings = true)
        {
            var returnResult = new DeleteUserMeetingAttendeeRequest();
            if (noMeetings)
            {
                returnResult = new DeleteUserMeetingAttendeeRequest()
                {
                    ActiveMeetingsUserIsAttending = new List<Meeting>(),
                    UserId = 1
                };
            }
            else
            {
                returnResult = new DeleteUserMeetingAttendeeRequest()
                {
                    ActiveMeetingsUserIsAttending = new List<Meeting>()
                    {
                        MeetingModels.GetValidMeeting()
                    },

                    UserId = 1
                };
            }

            return returnResult;
        }
    }
}
