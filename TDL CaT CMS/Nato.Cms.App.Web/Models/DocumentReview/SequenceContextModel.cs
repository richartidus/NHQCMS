using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models.DocumentReview
{
    /// <summary>
    /// Model for storing information on the context of the review sequence..
    /// </summary>
    public class SequenceContextModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SequenceContextModel"/> class.
        /// </summary>
        public SequenceContextModel()
        {
        }

        /// <summary>
        /// Gets a value indicating whether the current user can choose the starting position for the review process.
        /// </summary>
        public bool CanChooseStartPoint
        {
            get
            {
                return RejectionInSequence == true
                    && NextReviewerRejector == false
                    && PreviouslyRejected == true;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the next review is the rejector.
        /// </summary>
        public bool NextReviewerRejector { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether there is a rejection in the sequence.
        /// </summary>
        public bool RejectionInSequence { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the previous review action was a rejection.
        /// </summary>
        public bool PreviouslyRejected { get; set; }

        /// <summary>
        /// Gets or sets a <see cref="SelectList"/> of users that the current reviewer can choose to start the review process from.
        /// </summary>
        public SelectList Reviewers { get; set; }
    }
}