using Nato.Cms.Models.Domain.ViewModels;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Object representation of an Acton for the Report.
    /// A ReportAction belongs to an Agenda Item.
    /// </summary>
    public class ReportAction : DataStoreEntityBase<ReportAction, int>
    {
        protected ReportAction() { }

        public ReportAction(int Id = default(int)) : base(Id) { }

        /// <summary>
        /// The order in which the action should appear relative to the other Action items.
        /// </summary>
        public int Position { get; set; }

        /// <summary>
        /// Long description of the action as shown on the view.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Foreign key - Action belongs to a Report Agenda Item.
        /// </summary>
        [ForeignKey("ReportAgendaItem")]
        public int ReportAgendaItemId { get; set; }

        /// <summary>
        /// Object link for <see cref="ReportAgendaItemId"/>
        /// </summary>
        public virtual ReportAgendaItem ReportAgendaItem { get; set; }

        /// Methods for modifying a Report Reference ///

        public ICollection<ReportAction> CreateReportActions(IEnumerable<ReportActionsViewModel> reportActionsViewModel)
        {
            var reportActions = new List<ReportAction>();
            foreach (var item in reportActionsViewModel)
            {
                var reportAction = new ReportAction
                {
                    Position = item.Order,
                    Description = item.Description
                };
                reportActions.Add(reportAction);
            }
            return reportActions;
        }
    }
}
