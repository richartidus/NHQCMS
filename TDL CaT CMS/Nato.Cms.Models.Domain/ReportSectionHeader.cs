using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Nato.Cms.Models.Domain.ViewModels;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// This Model extends the SectionHeader Model as functionality is added to the model in the Report.
    /// </summary>
    public class ReportSectionHeader : DataStoreEntityBase<ReportSectionHeader, int>
    {
        protected ReportSectionHeader() { }

        /// <summary>
        /// Overloaded when we want to update an existing entity in the database.
        /// </summary>
        /// <param name="Id">The Id of the entity that we want to update within the database.</param>
        public ReportSectionHeader (int Id = default(int)) : base(Id) { }

        /// <summary>
        /// Add many Section Headers.
        /// </summary>
        /// <param name="reportSectionHeaderViewModel"></param>
        public ReportSectionHeader(IEnumerable<ReportSectionHeaderViewModel> reportSectionHeaderViewModel)
        {
            CreateReportSectionHeaders(reportSectionHeaderViewModel);
        }

        /// <summary>
        /// Populate a single Report Section Header on construction based on the pertaining view model.
        /// </summary>
        /// <param name="reportSectionHeaderViewModel"></param>
        public ReportSectionHeader(ReportSectionHeaderViewModel reportSectionHeaderViewModel)
        {
            Name = reportSectionHeaderViewModel.Name;
            Position = reportSectionHeaderViewModel.Position;
            ReportId = reportSectionHeaderViewModel.ReportId;
        }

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
        /// The PK of the Report.
        /// </summary>
        [ForeignKey("Report")]
        public int ReportId { get; set; }

        /// <summary>
        /// A Section Header belongs to a Report. A report can have many Section Headers.
        /// </summary>
        public virtual Report Report { get; set; }

        ///// Methods and members for access data below: /////

        /// <summary>
        /// A Report Agenda Item belongs to a Report Section Header.
        /// A Section Header can have many Agenda Items.
        /// </summary>
        public virtual ICollection<ReportAgendaItem> ReportAgendaItems { get; set; }

        /// <summary>
        /// Returns all the Report Agenda Items for a given Report Section Header.
        /// </summary>
        /// <param name="sectionHeaderId">The Id of the Reports Section Header.</param>
        /// <returns>A list of Report Agenda Items for a given Report.</returns>
        public IEnumerable<ReportAgendaItem> GetReportAgendaItemBasedOnReportSectionHeader(int reportSectionHeaderId)
        {
            var reportAgendaItemList = ReportAgendaItems.Where(agenda => agenda.ReportSectionHeaderId == reportSectionHeaderId);
            if (reportAgendaItemList.Count() <= uint.MinValue)
            {
                throw new ArgumentException("No Report Agenda Items Found For Id " + reportSectionHeaderId);
            }
            return reportAgendaItemList;
        }

        public ICollection<ReportSectionHeader> CreateReportSectionHeaders(IEnumerable<ReportSectionHeaderViewModel> reportSectionHeadersViewModel)
        {
            var reportAgendaItem = new ReportAgendaItem();
            var reportSectionHeaders = new List<ReportSectionHeader>();
            foreach (var item in reportSectionHeadersViewModel)
            {
                var sectionHeader = CreateReportSectionHeader(item);
                sectionHeader.ReportAgendaItems = reportAgendaItem.CreateReportAgendaItems(item.ReportAgendaItem);
                reportSectionHeaders.Add(sectionHeader);
            }
            return reportSectionHeaders;
        }

        /// <summary>
        /// Used internally, <see cref="CreateReportSectionHeaders"/>.
        /// </summary>
        /// <param name="reportSectionHeaderViewModel"></param>
        /// <returns></returns>
        private ReportSectionHeader CreateReportSectionHeader(ReportSectionHeaderViewModel reportSectionHeaderViewModel)
        {
            return new ReportSectionHeader
            {
                ReportId = reportSectionHeaderViewModel.ReportId,
                Position = reportSectionHeaderViewModel.Position,
                Name = reportSectionHeaderViewModel.Name
            };
        }
    }
}