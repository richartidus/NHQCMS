using Nato.Cms.Models.Domain.ViewModels;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace Nato.Cms.Models.Domain.ViewModels
{
    /// <summary>
    /// The Report View Model exists for those times when a new Report is created.
    /// This is passed to the "Create New Report" method in the <see cref="Report"/> model.
    /// </summary>
    public class ReportViewModel
    {
        /// <summary>
        /// Id of a Report.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// This Report will belong to the following Meeting.
        /// </summary>
        [Required]
        public int MeetingId { get; set; }

        /// <summary>
        /// The Group e.g. TDL CaT.
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// The Report Section Headers all belong to a meeting. Thus, all the Section Headers
        /// for a particular Agenda Meeting will end up in here.
        /// </summary>
        public IEnumerable<ReportSectionHeaderViewModel> ReportSectionHeaders { get; set; }
    }
}