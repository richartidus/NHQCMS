using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.Documents
{
    public class ChangeProposalDocumentViewModelBuilder:DocumentViewModelBuilderBase
    {
        public override string ViewName
        {
            get { return "ChangeProposal"; }
        }

        private ChangeProposal m_changePropsal { get { return m_Document as ChangeProposal; } }
        private ChangeProposalViewModel m_changeProposalView { get { return m_ViewModel as ChangeProposalViewModel; } }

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
           
        }

        private void AddMultiDocumentGroupInformationToViewModel()
        {
            var mlCommments =
                ConvertCommentSheetsToViewModels(m_changePropsal.ChangeProposalGroup.CommentSheets);

            var mlComponents = m_changePropsal.ChangeProposalGroup.ChangeProposals.Where(cp => cp.Id != m_changePropsal.Id)
                .Select(cp =>
                    new MultiDocumentComponentsViewModel()
                    {
                        Id = cp.Id,
                        ChangeProposalNumberLongNumber = cp.DocumentNumber
                    }
                );

            m_changeProposalView.MultiDocumentGroup = new MultiDocumentViewModel();
            m_changeProposalView.MultiDocumentGroup.Comments = mlCommments;
            m_changeProposalView.MultiDocumentGroup.Components = mlComponents;
        }

        private void AddMovementsToViewModel()
        {
            var movements = ConvertMovementsToViewModels(m_changePropsal);

            m_changeProposalView.Movements = movements;
        }

        private void AddCommentSheetsToViewModel()
        {
            var comments = ConvertCommentSheetsToViewModels(m_changePropsal.CommentSheets);

            m_changeProposalView.Comments =
                comments.OrderByDescending(c => c.MeetingNumber).ThenByDescending(c => c.AcceptedDate).ThenBy(c => c.Originator);
        }

        private List<MovementViewModel> ConvertMovementsToViewModels(ChangeProposal changeProposal)
        {
            var movements =
                changeProposal.Movements.OrderBy(m => m.MovedTime)
                    .ThenBy(m => m.Section.MovementOrder)
                    .Select(movement => new MovementViewModel()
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
                if (comment.GetLatestPublishedRevision() != null 
                    && comment.GetLatestPublishedRevision().Status == RevisionStatus.Approved)
                {
                    var commentViewModel = new CommentSheetViewModel()
                    {
                        MeetingNumber = comment.GetLatestPublishedRevision().Meeting.Number,
                        Originator = comment.Originator.Abbreviation,
                        AcceptedDate = comment.GetLatestPublishedRevision().ApprovedDate,
                        Title = comment.DocumentNumber,
                        LatestRevisionStatus = comment.GetLatestPublishedRevision().Status
                    };

                    if (comment.GetLatestPublishedRevision().File != null)
                    {
                        commentViewModel.FileId = comment.GetLatestPublishedRevision().File.Id;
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