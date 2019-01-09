using System.Collections.Generic;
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
        /// <param name="validToBeDeleted">Parameter to specify whether to return a valid model or not.</param>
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
                        new DeleteUserHeadOfBranchItemViewModel(BranchModels.GetBranch(1)),
                        new DeleteUserHeadOfBranchItemViewModel(BranchModels.GetBranch(2)),
                        new DeleteUserHeadOfBranchItemViewModel(BranchModels.GetBranch(3))
                    },
                    UserId = 1
                };
            }

            return returnResult;
        }

        /// <summary>
        /// Gets a <see cref="DeleteUserDocumentCheckedOutViewModel"/> for use in tests.
        /// </summary>
        /// <param name="validToBeDeleted">Parameter to specify whether to return a valid model or not.</param>
        /// <returns>A <see cref="DeleteUserDocumentCheckedOutViewModel"/> for use in tests.</returns>
        public static DeleteUserDocumentCheckedOutViewModel GetDocumentCheckedOutViewModel(bool validToBeDeleted = true)
        {
            var returnResult = default(DeleteUserDocumentCheckedOutViewModel);
            if (validToBeDeleted)
            {
                returnResult = new DeleteUserDocumentCheckedOutViewModel()
                {
                    Documents = new List<DeleteUserDocumentCheckedOutItemViewModel>(),
                    UserId = 1
                };
            }
            else
            {
                returnResult = new DeleteUserDocumentCheckedOutViewModel()
                {
                    Documents = new List<DeleteUserDocumentCheckedOutItemViewModel>()
                    {
                        new DeleteUserDocumentCheckedOutItemViewModel(DocumentModels.GetValidChangeProposal(1)),
                        new DeleteUserDocumentCheckedOutItemViewModel(DocumentModels.GetValidChangeProposal(2)),
                        new DeleteUserDocumentCheckedOutItemViewModel(DocumentModels.GetValidChangeProposal(3))
                    },
                    UserId = 1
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
            var returnResult = default(DeleteUserHeadOfBranchRequest);
            if (validToBeDeleted)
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
        /// Gets a <see cref="DeleteUserDocumentCheckedOutRequest"/> to be used in tests.
        /// </summary>
        /// <param name="validToBeDeleted">Optional parameter to determine whether a valid or invalid request object gets returned.</param>
        /// <returns>A <see cref="DeleteUserDocumentCheckedOutRequest"/> for use in tests.</returns>
        public static DeleteUserDocumentCheckedOutRequest GetDocumentCheckedOutRequest(bool validToBeDeleted = true)
        {
            var returnResult = default(DeleteUserDocumentCheckedOutRequest);
            if (validToBeDeleted)
            {
                returnResult = new DeleteUserDocumentCheckedOutRequest()
                {
                    CheckedOutDocuments = new List<Document>(),
                    UserId = 1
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
                    UserId = 1
                };
            }

            return returnResult;
        }
    }
}
