using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Nato.Cms.Models.Domain.ViewModels;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// This Model extends the AgendaItem Model as functionality is added to the model in the Report.
    /// </summary>
    public class ReportAgendaItem : DataStoreEntityBase<ReportAgendaItem, int>
    {
        protected ReportAgendaItem() { }

        public ReportAgendaItem (int Id = default(int)) : base(Id) { }

        /// <summary>
        /// This indicates that the item in question is not to be carried into the next Meeting Agenda, though
        /// the item will still appear on the view in the Report (but shown as striked through).
        /// </summary>
        public bool IsDeleted { get; set; }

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
                    throw new ArgumentNullException("Section Header null");

                if (String.IsNullOrWhiteSpace(value)) // Check If the string is being accessed without first being set.
                    throw new ArgumentException("Section Header Blank");

                value = value.Trim();      // Get rid of the white space from the start and end of the input data.

                m_Name = value;            // If all is good, return the value.
            }
        }

        /// <summary>
        /// The reiterative position of a Section Header when displayed on the view.
        /// </summary>
        public int Position { get; set; }

        /// <summary>
        /// The FK relating to a Section Header.
        /// </summary>
        [ForeignKey("Report_Section_Header")]
        public int ReportSectionHeaderId { get; set; }

        /// <summary>
        /// An Agenda Item has many Section Headers.
        /// </summary>
        public virtual ReportSectionHeader Report_Section_Header { get; set; }

        
        ///// Methods and members for accessing data: /////

        /// <summary>
        /// An Agenda Item can have many Report References.
        /// </summary>
        public virtual ICollection<ReportReference> ReportReferences { get; set; }

        /// <summary>
        /// An Agenda Item can have many Report Actions.
        /// </summary>
        public virtual ICollection<ReportAction> ReportActions { get; set; }

        /// <summary>
        /// Get Report References for a given Report Agenda Item.
        /// </summary>
        /// <param name="reportAgendaItem">The Id of the Report Agenda Item that you want to return a Reference for.</param>
        /// <returns>A list of Report References for a given Report Agenda Item.</returns>
        public IEnumerable<ReportReference> GetReportReferencesBasedOnReportAgendaItem(int reportAgendaItem)
        {
            var reportReference = ReportReferences.Where(reportReferences => reportReferences.ReportAgendaItemId == reportAgendaItem);
            if (reportReference.Count() <= uint.MinValue)
            {
                throw new ArgumentException("No Report References were found for Id " + reportAgendaItem);
            }
            return reportReference;
        }

        /// <summary>
        /// Get Report Actions for a given Report Agenda Item.
        /// </summary>
        /// <param name="reportAgendaItem">The Id of the Report Agenda Item to get Report Actions for.</param>
        /// <returns>A Report Action for a given Report Agenda Item.</returns>
        public IEnumerable<ReportAction> GetReportActionsBasedOnReportAgendaItem(int reportAgendaItem)
        {
            var reportAction = ReportActions.Where(reportActions => reportActions.ReportAgendaItemId == reportAgendaItem);
            if (reportAction.Count() <= uint.MinValue)
            {
                throw new ArgumentException("No Report Actions were found for Id " + reportAgendaItem);
            }
            return reportAction;
        }

        /// <summary>
        /// Creates an entire 
        /// </summary>
        /// <param name="reportAgendaItemsViewModel"></param>
        /// <returns></returns>
        public ICollection<ReportAgendaItem> CreateReportAgendaItems(IEnumerable<ReportAgendaItemViewModel> reportAgendaItemsViewModel)
        {
            var reportReference = new ReportReference();
            var reportAction = new ReportAction();
            var reportAgendaItems = new List<ReportAgendaItem>();
            foreach (var item in reportAgendaItemsViewModel)
            {
                var agendaItem = new ReportAgendaItem
                {
                    Name = item.Name,
                    Position = item.Position,
                    ReportReferences = reportReference.CreateReportReferences(item.ReportReference),
                    ReportActions = reportAction.CreateReportActions(item.ReportActions)
                };
                reportAgendaItems.Add(agendaItem);
            }
            return reportAgendaItems;
        }
    }
}