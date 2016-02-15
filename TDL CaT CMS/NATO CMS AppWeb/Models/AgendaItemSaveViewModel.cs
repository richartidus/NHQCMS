using System;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View Model for adding new Agenda Items.
    /// </summary>
    public class AgendaItemSaveViewModel
    {
        public int AgendaItemId { get; set; }

        public int SectionHeaderId { get; set; }

        public string Name { get; set; }

        public int Position { get; set; }
    }
}
