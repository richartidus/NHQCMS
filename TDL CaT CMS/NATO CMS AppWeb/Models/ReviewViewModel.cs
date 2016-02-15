using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.DGWMWorkflow;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Models
{
    public class ReviewViewModel
    {
        /// <summary>
        /// Contains a list of users who are members of the iHubPublishing
        /// </summary>
        private CmsGlobalRole m_iHubPublishinguser;

        /// <summary>
        /// The view model item to build up <see cref="GetViewModel()"/>
        /// </summary>
        private ReviewViewModel m_ReviewViewModel;

        /// <summary>
        /// Item to return when <see cref="GetViewModel"/> is called
        /// </summary>
        private List<ReviewViewModel> returnValue = new List<ReviewViewModel>();

        /// <summary>
        /// Takes the Domain Model for the DGWM Work Flow for conversion into the view model
        /// </summary>
        /// <param name="workFlows">Domain Model</param>
        /// <param name="user">User making the request</param>
        public ReviewViewModel(List<DgwmWorkflow> workFlows, User user, List<CmsGlobalRole> iHubPublishingUsers)
        {
            WorkFlows = workFlows;
            User = user;
            m_ReviewViewModel = new ReviewViewModel();
            m_iHubPublishinguser =
                iHubPublishingUsers.Where(i => i.User == user && i.Role == GlobalRole.iHubPublishing).FirstOrDefault();
            DetermineIHubWorkflow();
        }

        private ReviewViewModel()
        {
        }

        /// <summary>
        /// The document that the work flow has been created for
        /// </summary>
        public virtual ImsDocument Document { get; private set; }

        /// <summary>
        /// Current state of the Review Line
        /// </summary>
        public DgwmWorkflowReviewLineState ReviewLineState { get; private set; }

        /// <summary>
        /// Type of reviewer
        /// </summary>
        public DgwmReviewerType ReviewerType { get; set; }

        /// <summary>
        /// List of work flows for a given user
        /// </summary>
        private List<DgwmWorkflow> WorkFlows { get; set; }

        /// <summary>
        /// User who is making the request for data on the view
        /// </summary>
        private User User { get; set; }

        private void DetermineIHubWorkflow()
        {
            if (m_iHubPublishinguser != null)
            {
                foreach (var workFlow in WorkFlows)
                {
                    var reviewLine =
                        workFlow.ReviewerLines.Where(m => m.ReviewerType == DgwmReviewerType.IHubPublishing)
                            .FirstOrDefault();
                    if (reviewLine != null)
                    {
                        reviewLine.Reviewer = User;
                    }
                    else
                    {
                        throw new InvalidOperationException("Could not find the iHubPublishing Reviewer Line.");
                    }
                }
            }
        }

        /// <summary>
        /// Gets the view model for the review dashboard
        /// </summary>
        /// <returns>Returns all the review lines for all the documents for the user specified</returns>
        public IEnumerable<ReviewViewModel> GetViewModel()
        {
            foreach (var workFlow in WorkFlows)
            {
                Document = workFlow.Document;
                FindDocumentsCurrentReviewState(workFlow.ReviewerLines);
            }

            return returnValue;
        }

        /// <summary>
        /// Identify any review lines for a user and add them to the return list 
        /// </summary>
        /// <param name="documentReviewLines">Review lines in a work flow</param>
        private void FindDocumentsCurrentReviewState(ICollection<DgwmWorkflowReviewLine> documentReviewLines)
        {
            foreach (var item in documentReviewLines)
            {
                if (item.Reviewer != null && item.Reviewer.Email == User.Email)
                {
                    m_ReviewViewModel.ReviewLineState = item.ReviewLineState;
                    m_ReviewViewModel.ReviewerType = item.ReviewerType;
                    m_ReviewViewModel.Document = Document;
                    returnValue.Add(m_ReviewViewModel);
                    m_ReviewViewModel = new ReviewViewModel();
                }
            }
        }
    }
}
