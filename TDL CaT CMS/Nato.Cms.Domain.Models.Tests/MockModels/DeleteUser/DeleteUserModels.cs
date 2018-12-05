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
        /// <param name="valid">Parameter to specify whether to return a valid model or not.</param>
        /// <returns>A <see cref="DeleteUserChecksViewModel"/> for use in tests.</returns>
        public static DeleteUserChecksViewModel GetDeleteUserChecksViewModel(bool valid = true)
        {
            var returnResult = default(DeleteUserChecksViewModel);
            if (valid)
            {
                returnResult = new DeleteUserChecksViewModel()
                {
                    DocumentOriginatorCheckModel = GetDocumentOriginatorViewModel(),
                    GlobalRoleHolderModel = GetGlobalRoleHolderViewModel(),
                    UserId = 1
                };
            }
            else
            {
                returnResult = new DeleteUserChecksViewModel()
                {
                    DocumentOriginatorCheckModel = GetDocumentOriginatorViewModel(false),
                    GlobalRoleHolderModel = GetGlobalRoleHolderViewModel(false),
                    UserId = 1
                };
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserGlobalRoleHolderViewModel"/> for use in tests.
        /// </summary>
        /// <param name="valid">Parameter to specify whether to return a valid model or not.</param>
        /// <returns>A <see cref="DeleteUserGlobalRoleHolderViewModel"/> for use in tests.</returns>
        public static DeleteUserGlobalRoleHolderViewModel GetGlobalRoleHolderViewModel(bool valid = true)
        {
            var returnResult = default(DeleteUserGlobalRoleHolderViewModel);
            if (valid)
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
        /// <param name="valid">Parameter to specify whether to return a valid model or not.</param>
        /// <returns>A <see cref="DeleteUserDocumentOriginatorViewModel"/> for use in tests.</returns>
        public static DeleteUserDocumentOriginatorViewModel GetDocumentOriginatorViewModel(bool valid = true)
        {
            var returnResult = default(DeleteUserDocumentOriginatorViewModel);
            if (valid)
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
        /// <param name="valid">Parameter to specify whether to return a valid model or not.</param>
        /// <returns>A <see cref="DeleteUserRequest"/> for use in tests.</returns>
        public static DeleteUserRequest GetDeleteUserRequest(bool valid = true)
        {
            var returnResult = default(DeleteUserRequest);
            if (valid)
            {
                returnResult = new DeleteUserRequest()
                {
                    DocumentOriginatorCheck = GetDocumentOriginatorRequest(),
                    GlobalRoleCheck = GetGlobalRoleRequest(),
                    User = UserModels.GetValidUserWithAccount(1)
                };
            }
            else
            {
                returnResult = new DeleteUserRequest()
                {
                    DocumentOriginatorCheck = GetDocumentOriginatorRequest(false),
                    GlobalRoleCheck = GetGlobalRoleRequest(false),
                    User = UserModels.GetValidUserWithAccount(1)
                };
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserGlobalRoleRequest"/> for use in tests.
        /// </summary>
        /// <param name="valid">Parameter to specify whether to return a valid model or not.</param>
        /// <returns>A <see cref="DeleteUserGlobalRoleRequest"/> for use in tests.</returns>
        public static DeleteUserGlobalRoleRequest GetGlobalRoleRequest(bool valid = true)
        {
            var returnResult = default(DeleteUserGlobalRoleRequest);
            if (valid)
            {
                returnResult = new DeleteUserGlobalRoleRequest()
                {
                    IsDirector = false,
                    IsDeputyDirector = false,
                    IsNationalCoViceChairman = false,
                    IsDgims = false,
                    IsLastiHubPublishingMember = false,
                    User = UserModels.GetValidUserWithAccount(1)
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
                    User = UserModels.GetValidUserWithAccount(1)
                };
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserDocumentOriginatorRequest"/> for use in tests.
        /// </summary>
        /// <param name="valid">Parameter to specify whether to return a valid model or not.</param>
        /// <returns>A <see cref="DeleteUserDocumentOriginatorRequest"/> for use in tests.</returns>
        public static DeleteUserDocumentOriginatorRequest GetDocumentOriginatorRequest(bool valid = true)
        {
            var returnResult = default(DeleteUserDocumentOriginatorRequest);
            if (valid)
            {
                returnResult = new DeleteUserDocumentOriginatorRequest()
                {
                    OriginatorsDocuments = new List<ImsDocument>(),
                    User = UserModels.GetValidUserWithAccount(1)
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
                    User = DocumentModels.GetValidImsmDocument().OriginatingUser
                };
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserHeadOfBranchRequest"/> to be used in tests.
        /// </summary>
        /// <param name="validToBeDeleted">Parameter to specify wwhether to return a valid model or not.</param>
        /// <returns>A <see cref="DeleteUserDocumentOriginatorRequest"/> for use in tests.</returns>
        public static DeleteUserHeadOfBranchRequest GetHeadOfBranchRequest(bool validToBeDeleted = true)
        {
            var returnResult = new DeleteUserHeadOfBranchRequest();
            if (validToBeDeleted)
            {
                returnResult = new DeleteUserHeadOfBranchRequest()
                {
                    User = UserModels.GetValidUserWithAccount(1),
                    BranchesUserIsHeadOf = new List<Branch>()
                };
            }
            else
            {
                returnResult = new DeleteUserHeadOfBranchRequest()
                {
                    User = UserModels.GetValidUserWithAccount(1),
                    BranchesUserIsHeadOf = new List<Branch>()
                    {
                        new Branch()
                        {
                            Name = "2WC",
                            BranchHead = UserModels.GetValidUserWithAccount(1)
                        }
                    }
                };
            }
            return returnResult;
        }
    }
}
