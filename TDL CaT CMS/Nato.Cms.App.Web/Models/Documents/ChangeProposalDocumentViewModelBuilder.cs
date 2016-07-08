using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.PermissionService;

namespace Nato.Cms.App.Web.Models.Documents
{
    public class ChangeProposalDocumentViewModelBuilder : DocumentViewModelBuilderBase
    {
        public override string ViewName
        {
            get { return "ChangeProposal"; }
        }

        private ChangeProposal m_changePropsal
        {
            get { return m_Document as ChangeProposal; }
        }

        private ChangeProposalViewModel m_changeProposalView
        {
            get { return m_ViewModel as ChangeProposalViewModel; }
        }

        public override DocumentViewModel ConstructViewModel()
        {
            return new ChangeProposalViewModel();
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
            var accountForUser = m_User.Accounts.SingleOrDefault(account => account.Group.Id == m_Document.SubmittedTo().Id);
            if (accountForUser != null)
            {
                var permissionChecker = new PermissionChecker(m_unitOfWork.GetRepository<GlobalPermission>(), m_unitOfWork.GetRepository<AccountPermission>());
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

            if (m_changeProposalView.Comments.Any(
                comment =>
                    comment.LatestRevision.Status == RevisionStatus.Draft ||
                    comment.LatestRevision.Status == RevisionStatus.ApprovalPending))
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
                    && comment.UserCanWorkWithDrafts(m_User))
                {
                    var commentViewModel = new CommentSheetViewModel()
                    {
                        Id = comment.Id,
                        MeetingNumber = comment.GetUnpublishedRevision().Meeting.Number,
                        Originator = comment.Originator.Abbreviation,
                        AcceptedDate =
                            comment.GetLatestPublishedRevision() != null ? comment.GetLatestPublishedRevision().ApprovedDate : null,

                        // should so approved date of latest published revision. However, if a comment that never been published show blank
                        Title = comment.DocumentNumber,
                        LatestRevision = comment.GetUnpublishedRevision(),
                        LatestPublishedRevison = comment.GetLatestPublishedRevision()
                    };

                    if (comment.GetUnpublishedRevision().DraftFile != null)
                    {
                        commentViewModel.FileId = comment.GetUnpublishedRevision().DraftFile.Id;
                    }

                    comments.Add(commentViewModel);
                }
                else if (comment.GetLatestPublishedRevision() != null
                         && comment.GetLatestPublishedRevision().Status == RevisionStatus.Approved)
                {
                    var commentViewModel = new CommentSheetViewModel()
                    {
                        Id = comment.Id,
                        MeetingNumber = comment.GetLatestPublishedRevision().Meeting.Number,
                        Originator = comment.Originator.Abbreviation,
                        AcceptedDate = comment.GetLatestPublishedRevision().ApprovedDate,
                        Title = comment.DocumentNumber,
                        LatestRevision = comment.GetLatestPublishedRevision(),
                        LatestPublishedRevison = comment.GetLatestPublishedRevision()
                    };

                    if (comment.GetLatestPublishedRevision().PublishedFile != null)
                    {
                        commentViewModel.FileId = comment.GetLatestPublishedRevision().PublishedFile.Id;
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
