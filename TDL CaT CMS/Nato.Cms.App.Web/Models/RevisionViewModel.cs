using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for <see cref="Revision"/>.
    /// </summary>
    public class RevisionViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RevisionViewModel"/> class.
        /// </summary>
        /// <param name="revision">Domain object to create view model for.</param>
        /// <param name="checkedOut">The status of the file.</param>
        public RevisionViewModel(Revision revision, bool checkedOutTo = false)
        {
            if (revision == null)
            {
                throw new ArgumentNullException(nameof(revision));
            }

            Id = revision.Id;
            RevisionNumber = revision.RevisionNumber;
            DocumentNumber = revision.DocumentNumber;
            MeetingNumber = GetMeetingNumber(revision);
            ApprovedDate = revision.ApprovedDate;
            Status = revision.Status;
            DocumentNumberForRevision = revision.DraftFile.Name;
            DraftCheckedOut = checkedOutTo;
            HasPublishedOriginalFile = revision.PublishedOriginalFile != null;
        }

        /// <summary>
        /// Gets the database ID for the <see cref="Revision"/>.
        /// </summary>
        public int Id { get; }

        /// <summary>
        /// Gets the number of the <see cref="Revision"/>.
        /// </summary>
        [DisplayName("Revision Number")]
        public int RevisionNumber { get; }

        /// <summary>
        /// Gets the document number of the revision.
        /// </summary>
        public string DocumentNumber;

        /// <summary>
        /// Gets a value indicating whether the draft is checked out.
        /// </summary>
        public bool DraftCheckedOut { get; }

        /// <summary>
        /// Gets the number of the <see cref="Meeting"/> the <see cref="Revision"/> was raised at.
        /// </summary>
        /// <remarks>
        /// If the <see cref="Revision"/> belongs to an <see cref="ImsDocument"/> this will be set
        /// to the default value of an <see cref="int"/>.
        /// </remarks>
        [DisplayName("Meeting")]
        public string MeetingNumber { get; }

        /// <summary>
        /// Gets the date the <see cref="Revision"/> was approved.
        /// </summary>
        /// <remarks>
        /// Null if not approved.
        /// </remarks>
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime? ApprovedDate { get; }

        /// <summary>
        /// Gets the full document number for this <see cref="Revision"/>.
        /// </summary>
        public string DocumentNumberForRevision { get; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="Revision"/> has a published original file.
        /// </summary>
        /// <remarks>
        /// This is true if the <see cref="Revision"/> has a published <see cref="File"/> which has been converted
        /// from another file type (e.g. DOCX to PDF).
        /// </remarks>
        public bool HasPublishedOriginalFile { get; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="Revision"/> was added at the meeting
        /// that is creating this view model.
        /// </summary>
        public bool AddedAtThisMeeting { get; set; }

        /// <summary>
        /// Gets the <see cref="RevisionStatus"/> that the <see cref="Revision"/> is currently in.
        /// </summary>
        public RevisionStatus Status { get; }

        /// <summary>
        /// Gets or sets a value indicating whether to show the Collaboration History button.
        /// </summary>
        /// <remarks>
        /// The button is shown depending on if the revision had any collaborations and if
        /// the viewing user has access to the history.
        /// </remarks>
        public bool ShowCollaborationHistoryButton { get; set; }

        /// <summary>
        /// Retrieve the <see cref="Meeting"/> number for the <see cref="Revision"/>.
        /// </summary>
        /// <param name="revision">Revision to retrieve the <see cref="Meeting"/> number for.</param>
        /// <returns>The returned meeting number.</returns>
        private string GetMeetingNumber(Revision revision)
        {
            string meetingNumber = "N/A";
            if (revision.Document is CapabilityTeamDocument)
            {
                meetingNumber = revision.Meeting.Number.ToString();
            }

            return meetingNumber;
        }
    }
}
