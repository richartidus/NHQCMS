using System;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View Model for the Agenda Item model.
    /// </summary>
    public class GetAgendaItemsViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int Position { get; set; }

        public bool Use_Next_Agenda { get; set; }
    }
}
