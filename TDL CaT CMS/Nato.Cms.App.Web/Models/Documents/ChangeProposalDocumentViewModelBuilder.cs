using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.PermissionService;

namespace Nato.Cms.App.Web.Models.Documents
{
    public class ChangeProposalDocumentViewModelBuilder : DocumentViewModelBuilderBase
    {
        /// <summary>
        /// Document revision service.
        /// </summary>
        private IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeProposalDocumentViewModelBuilder"/> class.
        /// </summary>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        public ChangeProposalDocumentViewModelBuilder(IDocumentRevisionService documentRevisionService)
        {
            _documentRevisionService = documentRevisionService;
        }

        /// <summary>
        /// Gets the name of the view that is being built.
        /// </summary>
        public override string ViewName
        {
            get { return "ChangeProposal"; }
        }

        /// <summary>
        /// Gets the Change Proposal that the view model is being built from.
        /// </summary>
        private ChangeProposal ChangeProposal
        {
            get { return Document as ChangeProposal; }
        }

        /// <summary>
        /// Gets the view model that is being constructed.
        /// </summary>
        private ChangeProposalViewModel ChangeProposalViewModel
        {
            get { return ViewModel as ChangeProposalViewModel; }
        }

        /// <summary>
        /// Construct a new <see cref="ChangeProposalViewModel"/>.
        /// </summary>
        /// <returns>A new <see cref="ChangeProposalViewModel"/>.</returns>
        public override DocumentViewModel ConstructViewModel()
        {
            return new ChangeProposalViewModel();
        }

        /// <summary>
        /// Add properties specific to implementation of the view model
        /// </summary>
        public override void AddConcretePropertiesToViewModel()
        {
            ChangeProposalViewModel.CoOrdinatedImplementationRequired = ChangeProposal.CoordinatedImplementationRequired;
            ChangeProposalViewModel.NatoEffectiveDate = ChangeProposal.NatoEffectiveDate;
            ChangeProposalViewModel.NationalCode = ChangeProposal.NationalCode;
            ChangeProposalViewModel.ConfigurationItem = ChangeProposal.ConfigurationItem.Name;
            ChangeProposalViewModel.ConfigurationItemIncorporatedEdition = ChangeProposal.EditionIncorporatedIn != null ? ChangeProposal.EditionIncorporatedIn.Name : "n/a";

            AddCommentSheetsToViewModel();
            AddMovementsToViewModel();

            if (ChangeProposal.ChangeProposalGroup != null)
            {
                AddMultiDocumentGroupInformationToViewModel();
            }
            else
            {
                ChangeProposalViewModel.CanConvertToMultiDocument = UserCanConvertToMultiDocument();
            }
        }

        /// <summary>
        /// Return the document number for the <see cref="ChangeProposal"/>.
        /// </summary>
        /// <returns>Document number for the <see cref="ChangeProposal"/>.</returns>
        public override string GetDocumentNumber()
        {
            return ChangeProposal.DocumentNumberBase;
        }

        /// <summary>
        /// Retrieve the <see cref="DocumentOwner"/> for the <see cref="Domain.Models.Document"/> the view model is for.
        /// </summary>
        /// <returns>The <see cref="DocumentOwner"/>. for the <see cref="Domain.Models.Document"/> the view model is for.</returns>
        protected override DocumentOwner GetDocumentOwner()
        {
            return User.GetDocumentOwner(Document.Group);
        }

        /// <summary>
        /// Returns a boolean value as to whether the current user can add the Change Proposal to a <see cref="MultiDocumentGroup"/>.
        /// </summary>
        /// <returns>Boolean value as to whether the current user can add the Change Proposal to a <see cref="MultiDocumentGroup"/>.</returns>
        private bool UserCanConvertToMultiDocument()
        {
            bool canConvertDocument = false;
            var accountForUser = User.Accounts.SingleOrDefault(account => account.Group.Id == Document.Group.Id);
            if (accountForUser != null)
            {
                var permissionChecker = new PermissionChecker(UnitOfWork.GetRepository<GlobalPermission>(), UnitOfWork.GetRepository<AccountPermission>());
                canConvertDocument = permissionChecker.HasPermission(accountForUser, Domain.Models.Enums.Permission.GroupsManage);
            }

            return canConvertDocument;
        }

        /// <summary>
        /// Add information regarding MultiDocument groups to the view mdoel.
        /// </summary>
        private void AddMultiDocumentGroupInformationToViewModel()
        {
            var multiLinkComments =
                ConvertCommentSheetsToViewModels(ChangeProposal.ChangeProposalGroup.CommentSheets.OrderCommentSheets());

            var multiLinkComponents = ChangeProposal.ChangeProposalGroup.ChangeProposals.Where(
                cp => cp.Id != ChangeProposal.Id)
                .Select(
                    cp =>
                        new MultiDocumentComponentsViewModel()
                        {
                            Id = cp.Id,
                            ChangeProposalNumberLongNumber = cp.DocumentNumber
                        });

            ChangeProposalViewModel.MultiDocumentGroup = new MultiDocumentViewModel
            {
                Id = ChangeProposal.ChangeProposalGroup.Id,
                Comments = multiLinkComments,
                Components = multiLinkComponents
            };
        }

        /// <summary>
        /// Add <see cref="Movement"/> entities to the view model.
        /// </summary>
        private void AddMovementsToViewModel()
        {
            var movements = ConvertMovementsToViewModels(ChangeProposal);

            ChangeProposalViewModel.Movements = movements;
        }

        /// <summary>
        /// Add <see cref="CommentSheet"/> entities to the view model.
        /// </summary>
        private void AddCommentSheetsToViewModel()
        {
            ChangeProposalViewModel.Comments =
                ConvertCommentSheetsToViewModels(ChangeProposal.CommentSheets.OrderCommentSheets());

            if (ChangeProposalViewModel.Comments.Any(comment => comment.LatestUnpublishedRevision != null))
            {
                ChangeProposalViewModel.HasDraftCommentSheet = true;
            }
        }

        /// <summary>
        /// Convert <see cref="Movement"/> entities to <see cref="MovementViewModel"/> entities.
        /// </summary>
        /// <param name="changeProposal">Change proposal to determine <see cref="Movement"/> entities from.</param>
        /// <returns>View models containing converted <see cref="Movement"/> entities.</returns>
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
                            Meeting = movement.Meeting?.Number ?? 0
                        }).ToList();
            return movements;
        }

        /// <summary>
        /// Convert <see cref="CommentSheet"/> entities to <see cref="CommentSheetViewModel"/> entities.
        /// </summary>
        /// <param name="commentSheets">Comment sheets to conver to <see cref="CommentSheetViewModel"/>.</param>
        /// <returns>Converted <see cref="CommentSheet"/> entities, in the form of <see cref="CommentSheetViewModel"/>.</returns>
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
                        var revisionCheckedOut = _documentRevisionService.DraftCheckedOut(revision);
                        commentViewModel.LatestUnpublishedRevision = new RevisionViewModel(revision, revisionCheckedOut);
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
                        var revisionCheckedOut = _documentRevisionService.DraftCheckedOut(revision);
                        commentViewModel.LatestUnpublishedRevision = new RevisionViewModel(revision, revisionCheckedOut);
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
    }
}
