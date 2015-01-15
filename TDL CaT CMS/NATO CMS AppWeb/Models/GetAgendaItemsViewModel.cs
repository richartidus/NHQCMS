using System;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View Model for the Agenda Item model.
    /// </summary>
    public class GetAgendaItemsViewModel
    {
        public Int32 Id { get; set; }

        public String Name { get; set; }

        public Int32 Position { get; set; }

        public Boolean Use_Next_Agenda { get; set; }
    }
}