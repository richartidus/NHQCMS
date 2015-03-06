using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// This is the business object "Meeting Report".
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
        public virtual ICollection<ReportSectionHeader> ReportSectionHeaders { get; set; }

        public IEnumerable<ReportSectionHeader> PopulateSectionHeaders(IEnumerable<SectionHeader> agendaSectionHeaders)
        {
            var sectionHeaders = new List<ReportSectionHeader>();
            foreach (var sectionHeader in agendaSectionHeaders)
            {
                sectionHeaders.Add(
                    new ReportSectionHeader
                    {
                        Name = sectionHeader.Name,
                        Position = sectionHeader.Position,
                        ReportId = this.Id
                    });
            }
            return sectionHeaders;
        }
    }
}
