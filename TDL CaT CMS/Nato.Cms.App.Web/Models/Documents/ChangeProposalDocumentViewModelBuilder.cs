using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;

namespace Nato.Cms.App.Web.Models.Documents
{
    public class ChangeProposalDocumentViewModelBuilder : DocumentViewModelBuilderBase
    {
        /// <summary>
        /// Service for interacting with SharePoint files.
        /// </summary>
        private IDocumentService _sharePointDocumentSerivce;

        public override string ViewName
        {
            get { return "ChangeProposal"; }
        }

        private ChangeProposal m_changePropsal
        {
            get { return Document as ChangeProposal; }
        }

        private ChangeProposalViewModel m_changeProposalView
        {
            get { return ViewModel as ChangeProposalViewModel; }
        }

        public override DocumentViewModel ConstructViewModel()
        {
            return new ChangeProposalViewModel();
        }

        public ChangeProposalDocumentViewModelBuilder(IDocumentService sharePointDocumentService)
        {
            _sharePointDocumentSerivce = sharePointDocumentService;
        }

        public override void AddConcretePropertiesToViewModel()
        {
            m_changeProposalView.CoOrdinatedImplementationRequired = m_changePropsal.CoordinatedImplementationRequired;
            m_changeProposalView.NatoEffectiveDate = m_changePropsal.NatoEffectiveDate;
            m_changeProposalView.ConfigurationItem = m_changePropsal.ConfigurationItem.Name;

            AddCommentSheetsToViewModel();
            AddMovementsToViewModel();

            if (m_changePropsal.ChangeProposalGroup != null)
            {
                AddMultiDocumentGroupInformationToViewModel();
            }
            else
            {
                m_changeProposalView.CanConvertToMultiDocument = UserCanConvertToMultiDocument();
            }
        }

        /// <summary>
        /// Returns a boolean value as to whether the current user can add the Change Proposal to a <see cref="MultiDocumentGroup"/>.
        /// </summary>
        /// <returns>Boolean value as to whether the current user can add the Change Proposal to a <see cref="MultiDocumentGroup"/>.</returns>
        private bool UserCanConvertToMultiDocument()
        {
            bool canConvertDocument = false;
            var accountForUser = User.Accounts.SingleOrDefault(account => account.Group.Id == Document.SubmittedTo().Id);
            if (accountForUser != null)
            {
                var permissionChecker = new PermissionChecker(UnitOfWork.GetRepository<GlobalPermission>(), UnitOfWork.GetRepository<AccountPermission>());
                canConvertDocument = permissionChecker.HasPermission(accountForUser, Domain.Models.Enums.Permission.GroupsManage);
            }

            return canConvertDocument;
        }

        private void AddMultiDocumentGroupInformationToViewModel()
        {
            var mlCommments =
                ConvertCommentSheetsToViewModels(m_changePropsal.ChangeProposalGroup.CommentSheets.OrderCommentSheets());

            var mlComponents = m_changePropsal.ChangeProposalGroup.ChangeProposals.Where(
                cp => cp.Id != m_changePropsal.Id)
                .Select(
                    cp =>
                        new MultiDocumentComponentsViewModel()
                        {
                            Id = cp.Id,
                            ChangeProposalNumberLongNumber = cp.DocumentNumber
                        });

            m_changeProposalView.MultiDocumentGroup = new MultiDocumentViewModel
            {
                Id = m_changePropsal.ChangeProposalGroup.Id,
                Comments = mlCommments,
                Components = mlComponents
            };
        }

        private void AddMovementsToViewModel()
        {
            var movements = ConvertMovementsToViewModels(m_changePropsal);

            m_changeProposalView.Movements = movements;
        }

        private void AddCommentSheetsToViewModel()
        {
            m_changeProposalView.Comments =
                ConvertCommentSheetsToViewModels(m_changePropsal.CommentSheets.OrderCommentSheets());

            if (m_changeProposalView.Comments.Any(comment => comment.LatestUnpublishedRevision != null))
            {
                m_changeProposalView.HasDraftCommentSheet = true;
            }
        }

        private List<MovementViewModel> ConvertMovementsToViewModels(ChangeProposal changeProposal)
        {
            var movements =
                changeProposal.Movements.OrderBy(m => m.MovedTime)
                    .ThenBy(m => m.Section.MovementOrder)
                    .Select(
                        movement => new MovementViewModel()
                        {
                            Id = movement.Id,
                            Section = movement.Section.Name,
                            Date = movement.MovedTime,
                            Meeting = movement.Meeting.Number
                        }).ToList();
            return movements;
        }

        private List<CommentSheetViewModel> ConvertCommentSheetsToViewModels(IEnumerable<CommentSheet> commentSheets)
        {
            var comments = new List<CommentSheetViewModel>();
            foreach (var comment in commentSheets)
            {
                if (comment.GetUnpublishedRevision() != null
                    && comment.UserCanWorkWithDrafts(User))
                {
                    var commentViewModel = new CommentSheetViewModel()
                    {
                        Id = comment.Id,
                        MeetingNumber = comment.GetUnpublishedRevision().Meeting.Number,
                        Originator = comment.Originator.Abbreviation,
                        AcceptedDate =
                            comment.GetLatestPublishedRevision() != null ? comment.GetLatestPublishedRevision().ApprovedDate : null,

                        // should so approved date of latest published revision. However, if a comment that never been published show blank
                        Title = comment.DocumentNumber
                    };

                    if (comment.GetUnpublishedRevision() != null)
                    {
                        var revision = comment.GetUnpublishedRevision();
                        var revisionStatus = _sharePointDocumentSerivce.GetDraftCheckOutStatus(revision);
                        commentViewModel.LatestUnpublishedRevision = new RevisionViewModel(revision, revisionStatus);
                    }

                    if (comment.GetLatestPublishedRevision() != null)
                    {
                        commentViewModel.LatestPublishedRevison = new RevisionViewModel(comment.GetLatestPublishedRevision());
                    }

                    comments.Add(commentViewModel);
                }
                else if (comment.GetLatestPublishedRevision() != null)
                {
                    var commentViewModel = new CommentSheetViewModel()
                    {
                        Id = comment.Id,
                        MeetingNumber = comment.GetLatestPublishedRevision().Meeting.Number,
                        Originator = comment.Originator.Abbreviation,
                        AcceptedDate = comment.GetLatestPublishedRevision().ApprovedDate,
                        Title = comment.DocumentNumber
                    };

                    if (comment.GetUnpublishedRevision() != null)
                    {
                        var revision = comment.GetUnpublishedRevision();
                        var revisionStatus = _sharePointDocumentSerivce.GetDraftCheckOutStatus(revision);
                        commentViewModel.LatestUnpublishedRevision = new RevisionViewModel(revision, revisionStatus);
                    }

                    if (comment.GetLatestPublishedRevision() != null)
                    {
                        commentViewModel.LatestPublishedRevison = new RevisionViewModel(comment.GetLatestPublishedRevision());
                    }

                    comments.Add(commentViewModel);
                }
            }

            return comments;
        }

        public override string GetDocumentNumber()
        {
            return m_changePropsal.DocumentNumberBase;
        }
    }
}
