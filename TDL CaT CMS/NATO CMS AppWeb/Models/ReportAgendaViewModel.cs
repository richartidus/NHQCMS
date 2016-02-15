using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// This View-Model is used when transferring data from one model to another.
    /// Specifically, An Agenda Meeting to a Meeting Report.
    /// 
    /// This View-Model is contained within the <see cref="ReportSectionHeaderViewModel"/>.
    /// </summary>
    public class ReportAgendaItemViewModel
    {
        /// <summary>
        /// The Id of the Report Agenda Item.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The Sub-Title of the document, for example:
        ///     1.1. Agreement of the 11th TDL CaT Meeting Agenda
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The retaliative position within a list on the view that this item should appear.
        /// </summary>
        public int Position { get; set; }

        /// <summary>
        /// The Id that the Agenda Item belongs to.
        /// </summary>
        public int SectionHeaderId { get; set; }

        /// <summary>
        /// Passes the Deleted item through to the view.
        /// </summary>
        public bool IsDeleted { get; set; }

        /// <summary>
        /// A bit to determine whether or not the Section Header is added to the Next Agenda.
        /// </summary>
        public bool NextAgenda { get; set; }

        /// <summary>
        /// A list of all the Report References that belong to this given Agenda Item.
        /// </summary>
        public IEnumerable<ReportReferencesViewModel> ReportReference { get; set; }

        /// <summary>
        /// A list of all the Report Actions that belong to this given Agenda Item.
        /// </summary>
        public IEnumerable<ReportActionsViewModel> ReportActions { get; set; }
    }
}
