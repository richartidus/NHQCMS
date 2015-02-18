using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// This Model extends the SectionHeader Model as functionality is added to the model in the Report.
    /// </summary>
    public class ReportSectionHeader : DataStoreEntityBase<ReportSectionHeader, int>
    {
        /// <summary>
        /// This indicates that the item in question is not to be carried into the next Meeting Agenda, though
        /// the item will still appear on the view in the Report (but shown as striked through).
        /// </summary>
        public bool IsDeleted { get; set; }

        /// <summary>
        /// Overloaded when we want to update an existing entity in the database.
        /// </summary>
        /// <param name="Id">The Id of the entity that we want to update within the database.</param>
        public ReportSectionHeader(int Id = default(int)) : base(Id) { }

        /// <summary>
        /// Member variable for <see cref="Name"/>
        /// </summary>
        private string m_Name = string.Empty;

        /// <summary>
        /// The name of the Section Header(s) as visible in the drop down menu on the view.
        /// Throws: 
        ///         ArgumentNullException on null values of m_Name.
        ///         ArgumentException on empty string values of m_Name.
        /// </summary>
        public string Name
        {
            get
            {
                return m_Name;             // Fetch the private member and return it.
            }
            set
            {
                if (value == null)         // Make sure that we are actually being passed a value.
                    throw new ArgumentNullException("Section Header Null");

                if (string.IsNullOrWhiteSpace(value)) // Check If the string is being accessed without first being set.
                    throw new ArgumentException("Section Header Blank");

                value = value.Trim();      // Get rid of the white space from the start and end of the input data.

                m_Name = value;            // If all is good, return the value.
            }
        }

        /// <summary>
        /// The relative position that the <see cref="Name"/> will appear in the drop down list on the view.
        /// </summary>
        public int Position { get; set; }

        /// <summary>
        /// If true, then the item is to be used in the next Agenda.
        /// </summary>
        public bool Use_Next_Agenda { get; set; }

        /// <summary>
        /// The PK of the meeting.
        /// </summary>
        [ForeignKey("Meeting")]
        public int MeetingId { get; set; }

        /// <summary>
        /// A Meeting can have many section headers. A Section Header belongs to one Meeting.
        /// </summary>
        public virtual Meeting Meeting { get; set; }




        /// <summary>
        /// Required to return an Agenda Item that belongs to a Section Header.
        /// </summary>
        public List<ReportAgendaItem> ReportAgendaItems { get; set; }

        /// <summary>
        /// Gets the Report version of an Agenda Item belonging to a Section Header.
        /// </summary>
        /// <param name="id">The Id of the Agenda Item required</param>
        /// <returns>An Agenda Item which has the ability to return Report References and Report Actions.</returns>
        public ReportAgendaItem GetReportAgendaItem(int id)
        {
            return ReportAgendaItems.FirstOrDefault(ai => ai.Id == id);
        }
    }
}