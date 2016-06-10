using System.Linq;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;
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
        private ImsDocument m_imsDocument
        {
            get { return m_Document as ImsDocument; }
        }

        /// <summary>
        /// View model propert as an IMS document view model
        /// </summary>
        private ImsDocumentViewModelBase m_imsViewModel
        {
            get { return m_ViewModel as ImsDocumentViewModelBase; }
        }

        /// <summary>
        /// Opportunity for inheritors to add additional properties common to that IMS document type
        /// </summary>
        protected abstract void AddAdditionalConcretePropertiesToViewModel();

        /// <summary>
        /// Adds AC322 view model specific data to the view model
        /// </summary>
        public override void AddConcretePropertiesToViewModel()
        {
            m_imsViewModel.ActionOfficers = m_imsDocument.ActionOfficers.Select(actionOfficer => actionOfficer.ToString());
            m_imsViewModel.ActionType = m_imsDocument.ActionType;

            if (m_imsDocument.ActionType != ImsDocumentActionType.None)
            {
                m_imsViewModel.EndOfCommentOrSilence =
                    m_imsDocument.EndOfCommentOrSilence.Value.ToString("dd MMM yyyy hh:mm");
            }

            m_imsViewModel.ActionSheetRequired = m_imsDocument.ActionSheetRequired;
            m_imsViewModel.FrenchTranslationRequired = m_imsDocument.FrenchTranslationRequired;
            m_imsViewModel.Remarks = m_imsDocument.Remarks;
            m_imsViewModel.Addressee = m_imsDocument.Addressee;
            m_imsViewModel.Workflow = m_unitOfWork.GetRepository<DgwmWorkflow>()
                .Get(w => w.Document.Id == m_imsDocument.Id && w.State != DgwmWorkflowState.Closed)
                .FirstOrDefault();
            if (m_imsViewModel.Workflow != null)
            {
                var workflowProcess = new DgwmWorkflowProcess(m_imsViewModel.Workflow);
                var currentReviewer = workflowProcess.GetCurrentViewLine();
                if (currentReviewer != null)
                {
                    m_imsViewModel.UserReviewing = currentReviewer.Reviewer != null
                        ? UserHelper.GetFullUserName(currentReviewer.Reviewer)
                        : null;
                }
                else
                {
                    m_imsViewModel.UserReviewing = null;
                }
            }

            AddAdditionalConcretePropertiesToViewModel();
        }

        /// <summary>
        /// Returns the document number
        /// </summary>
        /// <returns></returns>
        public override string GetDocumentNumber()
        {
            return m_imsDocument.DocumentNumber;
        }
    }
}
