using System.ComponentModel;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.App.Web.Models.ActionItems
{
    public class RecordActionItemPartialItemViewModel
    {
        public RecordActionItemPartialItemViewModel(RecordActionItem recordActionItem)
        {
            Id = recordActionItem.Id;
            Number = recordActionItem.FormattedNumber;
            Action = recordActionItem.Action;
            Deadline = recordActionItem.Deadline.ToString();
            SilentProcedure = recordActionItem.SilentProcedure;
            Status = recordActionItem.Status;
        }

        public int Id { get; set; }

        public string Number { get; set; }

        public string Action { get; set; }

        public string Deadline { get; set; }

        [DisplayName("Silent Procedure")]
        public bool SilentProcedure { get; set; }

        public Domain.Models.Enums.ActionItemStatus Status { get; set; }
    }
}