using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// This Model extends the SectionHeader Model as functionality is added to the model in the Report.
    /// </summary>
    public class ReportSectionHeader : DataStoreEntityBase
    {
        /// <summary>
        /// Member variable for <see cref="Name"/>
        /// </summary>
        private string m_Name = string.Empty;

        protected ReportSectionHeader()
        {
        }

        /// <summary>
        /// Overloaded when we want to update an existing entity in the database.
        /// </summary>
        /// <param name="Id">The Id of the entity that we want to update within the database.</param>
        public ReportSectionHeader(int Id = default(int))
            : base(Id)
        {
        }

        /// <summary>
        /// This indicates that the item in question is not to be carried into the next Meeting Agenda, though
        /// the item will still appear on the view in the Report (but shown as striked through).
        /// </summary>
        public bool IsDeleted { get; set; }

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
                // Fetch the private member and return it.
                return m_Name;
            }

            set
            {
                // Make sure that we are actually being passed a value.
                if (value == null)
                {
                    throw new ArgumentNullException("Name");
                }

                // Check If the string is being accessed without first being set.
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Name");
                }

                // Get rid of the white space from the start and end of the input data.
                value = value.Trim();
                if (value.Count() > 256)
                {
                    throw new ArgumentOutOfRangeException("Name");
                }

                m_Name = value; // If all is good, return the value.
            }
        }

        /// <summary>
        /// The relative position that the <see cref="Name"/> will appear in the drop down list on the view.
        /// </summary>
        public int Position { get; set; }

        /// <summary>
        /// Free text is for storing notes for a given section.
        /// </summary>
        public string FreeText { get; set; }

        /// <summary>
        /// If this is checked, the item will be added to the next meeting agenda.
        /// </summary>
        public bool AddToNextAgenda { get; set; }

        /// <summary>
        /// The PK of the Report.
        /// </summary>
        [ForeignKey("Report")]
        public int ReportId { get; set; }

        /// <summary>
        /// A Section Header belongs to a Report. A report can have many Section Headers.
        /// </summary>
        public virtual Record Report { get; set; }

        ///// Methods and members for access data below: /////

        /// <summary>
        /// A Report Agenda Item belongs to a Report Section Header.
        /// A Section Header can have many Agenda Items.
        /// </summary>
        public virtual ICollection<ReportAgendaItem> ReportAgendaItems { get; set; }

        /// <summary>
        /// Gets a value indicating whether all <see cref="ReportAgendaItem"/>s have been discussed.
        /// </summary>
        public bool AllDiscussed => ReportAgendaItems.All(reportAgendaItem => reportAgendaItem.AllDiscussed);
    }
}
