using System;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View Model for adding new Agenda Items.
    /// </summary>
    public class AgendaItemSaveViewModel
    {
        public Int32 AgendaItemId { get; set; }

        public Int32 SectionHeaderId { get; set; }

        public String Name { get; set; }

        public Int32 Position { get; set; }

        public Boolean Use_Next_Agenda { get; set; }
    }
}