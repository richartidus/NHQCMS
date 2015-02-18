using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// This is the business object "Meeting Report".
    /// A Meeting Report contains:
    ///     Section Headers <see cref="ReportSectionHeaders"/>,
    ///     Agenda Items <see cref="ReportAgendaItems"/>,
    ///         Agenda References <see cref="ReportReferneces"/> and
    ///         Agenda Actions <see cref="ReportActions"/>.
    /// A Report contains Section Headers with all other aspects of a Report
    /// being contained within each of these Section Headers.
    /// IMPORTANT: Use the <see cref="GetSectionHeaderBasedOnMeeting"/> method to access and 
    /// modify the data within a Report. For Example, to access a Report Reference:
    /// </summary>
    public class Report : DataStoreEntityBase<Report, int>
    {
        protected Report() { }

        /// <summary>
        /// The FK relating to a Meeting.
        /// </summary>
        [ForeignKey("Meeting")]
        public int MeetingId { get; set; }

        /// <summary>
        /// A Meeting has one Report, a Report belongs to one Meeting.
        /// </summary>
        public virtual Meeting Meeting { get; set; }

        /// <summary>
        /// A meeting can have many Section Headers. This is also needed for the 
        /// <see cref="GetSectionHeaderBasedOnMeeting"/> method.
        /// </summary>
        public virtual IEnumerable<ReportSectionHeader> ReportSectionHeader { get; set; }

        
        // Methods for accessing data:

        /// <summary>
        /// 
        /// </summary>
        /// <param name="meetingId"></param>
        /// <returns></returns>
        public ReportSectionHeader GetSectionHeadersBasedOnMeeting(int meetingId)
        {
            return ReportSectionHeader.FirstOrDefault(reportSectionHeader => reportSectionHeader.MeetingId == meetingId);
        }
    }
}
