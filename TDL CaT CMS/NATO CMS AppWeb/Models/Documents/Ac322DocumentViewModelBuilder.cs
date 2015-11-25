using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.DGWMWorkflow;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Builds the view model for viewing the details on an AC322 document
    /// </summary>
    public class Ac322DocumentViewModelBuilder : DocumentViewModelBuilderBase
    {
        /// <summary>
        /// Document property as an AC322 document
        /// </summary>
        private Ac322Document m_ac322Document { get { return m_Document as Ac322Document; } }

        /// <summary>
        /// View model propert as an AC322 document view model
        /// </summary>
        private Ac322ViewModel m_ac322ViewModel { get { return m_ViewModel as Ac322ViewModel; } }

        /// <summary>
        /// Name of the view to use when building displaying the document
        /// </summary>
        public override string ViewName
        {
            get { return "Ac322"; }
        }

        /// <summary>
        /// Builds the view model class
        /// </summary>
        /// <returns></returns>
        public override DocumentViewModel ConstructViewModel()
        {
            return new Ac322ViewModel();
        }

        /// <summary>
        /// Adds AC322 view model specific data to the view model
        /// </summary>
        public override void AddConcretePropertiesToViewModel()
        {
            m_ac322ViewModel.ActionOfficer = m_ac322Document.ActionOfficer.ToString();
            m_ac322ViewModel.ActionType = m_ac322Document.ActionType;

            if (m_ac322Document.ActionType != ImsDocumentActionType.None)
            {
                m_ac322ViewModel.EndOfCommentOrSilence = m_ac322Document.EndOfCommentOrSilence.Value.ToString("dd MMM yyyy hh:mm");
            }
            m_ac322ViewModel.ActionSheetRequired = m_ac322Document.ActionSheetRequired;
            m_ac322ViewModel.FrenchTranslationRequired = m_ac322Document.FrenchTranslationRequired;
            m_ac322ViewModel.Remarks = m_ac322Document.Remarks;
            m_ac322ViewModel.Addressee = m_ac322Document.Addressee;
            m_ac322ViewModel.Workflow = m_unitOfWork.GetRepository<DgwmWorkflow>()
                .Get(w => w.Document.Id == m_ac322Document.Id && w.State != DgwmWorkflowState.Closed)
                .FirstOrDefault();
            if (m_ac322ViewModel.Workflow != null)
            {
                var workflowProcess = new DgwmWorkflowProcess(m_ac322ViewModel.Workflow);
                var currentReviewer = workflowProcess.GetCurrentViewLine();
                if (currentReviewer != null)
                {
                    m_ac322ViewModel.UserReviewing = currentReviewer.Reviewer != null
                        ? UserHelper.GetFullUserName(currentReviewer.Reviewer)
                        : null;
                }
                else
                {
                    m_ac322ViewModel.UserReviewing = null;
                }
            }
        }

        /// <summary>
        /// Returns the document number
        /// </summary>
        /// <returns></returns>
        public override string GetDocumentNumber()
        {
            return m_ac322Document.DocumentNumber;
        }
    }
}