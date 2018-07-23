using System.Linq;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Services.DGWM;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Base class which with common logic for IMS document view model
    /// </summary>
    public abstract class ImsDocumentViewModelBuilderBase : DocumentViewModelBuilderBase
    {
        /// <summary>
        /// Document property as an IMS document
        /// </summary>
        private ImsDocument ImsDocument
        {
            get { return Document as ImsDocument; }
        }

        /// <summary>
        /// View model propert as an IMS document view model
        /// </summary>
        private ImsDocumentViewModelBase ImsViewModel
        {
            get { return ViewModel as ImsDocumentViewModelBase; }
        }

        /// <summary>
        /// Adds AC322 view model specific data to the view model
        /// </summary>
        public override void AddConcretePropertiesToViewModel()
        {
            ImsViewModel.ActionOfficers = ImsDocument.ActionOfficers.Select(actionOfficer => actionOfficer.ToString());
            ImsViewModel.ActionType = ImsDocument.ActionType;

            if (ImsDocument.ActionType != ImsDocumentActionType.None)
            {
                ImsViewModel.EndOfCommentOrSilence =
                    ImsDocument.EndOfCommentOrSilence.Value.ToString("dd MMM yyyy hh:mm");
            }

            var checkedOutCmsUser = _documentRevisionService.DraftCheckedOutTo(ImsDocument.GetLatestCreatedRevision());
            ImsViewModel.IsCheckedOutToUser = checkedOutCmsUser != null && checkedOutCmsUser.Id == User.Id;

            ImsViewModel.CanCloseCommentPeriodOrSilenceProcedure = CanCloseCommentPeriodOrSilenceProcedure(ImsDocument.ActionOfficers, User) && ImsDocument.ActionType != ImsDocumentActionType.None;

            ImsViewModel.ActionSheetRequired = ImsDocument.ActionSheetRequired;
            ImsViewModel.FrenchTranslationRequired = ImsDocument.FrenchTranslationRequired;
            ImsViewModel.Remarks = ImsDocument.Remarks;
            ImsViewModel.Addressee = ImsDocument.Addressee;
            ImsViewModel.Workflow = UnitOfWork.GetRepository<DgwmWorkflow>()
                .Get(w => w.Document.Id == ImsDocument.Id && w.State != DgwmWorkflowState.Closed)
                .FirstOrDefault();

            if (ImsViewModel.Workflow != null)
            {
                var workflowProcess = new DgwmWorkflowProcess(ImsViewModel.Workflow);
                var currentReviewer = workflowProcess.GetCurrentViewLine();
                if (currentReviewer != null)
                {
                    ImsViewModel.UserReviewing = currentReviewer.Reviewer != null
                        ? UserHelper.GetFullUserName(currentReviewer.Reviewer)
                        : null;
                }
                else
                {
                    ImsViewModel.UserReviewing = null;
                }
            }

            AddAdditionalConcretePropertiesToViewModel();
        }

        /// <summary>
        /// Returns the document number.
        /// </summary>
        /// <returns>The document number for the <see cref="Document"/>.</returns>
        public override string GetDocumentNumber()
        {
            return ImsDocument.DocumentNumber;
        }

        /// <summary>
        /// Retrieve the <see cref="DocumentOwner"/> for the <see cref="Domain.Models.Document"/> the view model is for.
        /// </summary>
        /// <returns>The <see cref="DocumentOwner"/>. for the <see cref="Domain.Models.Document"/> the view model is for.</returns>
        protected override DocumentOwner GetDocumentOwner()
        {
            return User.GetUserOwner();
        }

        /// <summary>
        /// Opportunity for inheritors to add additional properties common to that IMS document type
        /// </summary>
        protected abstract void AddAdditionalConcretePropertiesToViewModel();

        /// <summary>
        /// Method for finding out if the given <see cref="User"/> is an action officer for the <see cref="Document"/>.
        /// </summary>
        /// <param name="officers">The action officers to check.</param>
        /// <returns>True or false.</returns>
        protected bool CanCloseCommentPeriodOrSilenceProcedure(ICollection<User> officers)
        {
            var returnResult = false;

            foreach (var officer in officers)
            {
                if (officer == User)
                {
                    returnResult = true;
                }
            }

            return returnResult;
        }
    }
}
