using Nato.Cms.Models.Domain.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// This is the business object "Meeting Report".
    /// A Meeting Report contains:
    ///     Section Headers <see cref="ReportSectionHeaders"/>,
    ///     Agenda Items <see cref="ReportAgendaItems"/>,
    ///         Agenda References <see cref="ReportReferneces"/> and
    ///         Agenda Actions <see cref="ReportAction"/>.
    /// A Report contains Section Headers with all other aspects of a Report
    /// being contained within each of these Section Headers.
    /// IMPORTANT: Use the <see cref="GetSectionHeaderBasedOnMeeting"/> method to access and 
    /// modify the data within a Report.
    /// </summary>
    public class Report : DataStoreEntityBase<Report, int>
    {
        protected Report() { }

        /// <summary>
        /// Used for creating a Report object.
        /// </summary>
        /// <param name="Id"></param>
        public Report(int Id = default(int)) : base(Id) { }

        /// <summary>
        /// When supplied a reportViewModel, creates a Report 
        /// </summary>
        public Report(ReportViewModel reportViewModel)
        {
            BuildReport(reportViewModel);
        }

        /// <summary>
        /// The FK relating to a Meeting.
        /// </summary>
        [ForeignKey("Meeting")]
        public int MeetingId { get; set; }

        /// <summary>
        /// A Meeting has one Report, a Report belongs to one Meeting.
        /// </summary>
        public virtual Meeting Meeting { get; set; }

        
        ///// Methods and members for accessing data: /////

        /// <summary>
        /// A meeting can have many Section Headers. This is also needed for the 
        /// <see cref="GetSectionHeaderBasedOnMeeting"/> method.
        /// </summary>
        public virtual ICollection<ReportSectionHeader> ReportSectionHeader { get; set; }

        /// <summary>
        /// Returns all the Section Headers that belong to a specific meeting.
        /// </summary>
        /// <param name="meetingId">The Id of the meeting that the Report belongs to.</param>
        /// <returns>A list of all the Report Section Headers for a given Report.</returns>
        public IEnumerable<ReportSectionHeader> GetSectionHeadersBasedOnReport(int reportId)
        {
            var reportSectionHeaderList = ReportSectionHeader
                .Where(reportSectionHeader => reportSectionHeader.ReportId == reportId);
            if (reportSectionHeaderList.Count() <= uint.MinValue)
            {
                throw new ArgumentException("No Report Section Headers Found For Id " + reportId);
            }
            return reportSectionHeaderList;
        }

        public IEnumerable<ReportSectionHeader> GetReportSectionHeaders()
        {
            var reportSectionHeaders = new List<ReportSectionHeader>();
            if (ReportSectionHeader != null)
            {
                reportSectionHeaders = ReportSectionHeader.ToList();
            }
            return reportSectionHeaders;
        }

        /// <summary>
        /// Calling this method creates a Report based on a <see cref="ReportViewModel"/>.
        /// </summary>
        /// <param name="reportViewModel">Contains all the information for the report.</param>
        /// <returns>A new report object with the View Model data.</returns>
        private void BuildReport(ReportViewModel reportViewModel)
        {
            var reportSectionHeader = new ReportSectionHeader();
            MeetingId = reportViewModel.MeetingId;
            if (reportViewModel.ReportSectionHeaders != null)
            {
                ReportSectionHeader = reportSectionHeader.CreateReportSectionHeaders(reportViewModel.ReportSectionHeaders);
            }
        }
    }
}
