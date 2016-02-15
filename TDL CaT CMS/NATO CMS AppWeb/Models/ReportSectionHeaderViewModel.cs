using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// This View-Model is used when transferring data from one model to another.
    /// Specifically, an Agenda Meeting to a Meeting Report.
    /// 
    /// This View-Model is contained within the <see cref="ReportViewModel"/>.
    /// </summary>
    public class ReportSectionHeaderViewModel
    {
        /// <summary>
        /// The Id of a given Section Header.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The main title of the document for example: 
        ///     1. Meeting Introduction
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The retaliative position within a list on the view that this item should appear.
        /// </summary>
        public int Position { get; set; }

        /// <summary>
        /// A Section Header belongs to a Report, thus when adding a new section header to the 
        /// Report, we need to identify which Report the section header belongs to.
        /// </summary>
        public int ReportId { get; set; }

        /// <summary>
        /// Marks this element and child elements as "Deleted".
        /// </summary>
        public bool IsDeleted { get; set; }

        /// <summary>
        /// Whether or not the Agenda Item should be added to the next agenda.
        /// </summary>
        public bool NextAgenda { get; set; }

        /// <summary>
        /// A list of all the Agenda Items that belong to this given Section Header.
        /// </summary>
        public IEnumerable<ReportAgendaItemViewModel> ReportAgendaItem { get; set; }
    }
}
