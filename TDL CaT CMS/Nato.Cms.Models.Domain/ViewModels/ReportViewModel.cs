using System.ComponentModel.DataAnnotations;
namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// The Report View Model exists for those times when a new Report is created.
    /// This is passed to the "Create New Report" method in the <see cref="Report"/> model.
    /// </summary>
    public class ReportViewModel
    {
        /// <summary>
        /// This Report will belong to the following Meeting.
        /// </summary>
        [Required]
        public int MeetingId { get; set; }
    }
}