using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// This view model relates to the <paramref name="AgendaController"/>.
    /// Any views that stem from this Controller can use this view model as a means
    /// to transferring data from the system to the Views DOM.
    /// It is also used by Razor to produce the ValidationMessages.
    /// </summary>
    public class AgendaViewModel
    {
        [Display(Name = "Section")]
        public IList<SectionHeader> Section_Header_Items { get; set; }

        // Only required for updating an entity.
        public Int32 Section_Header_Id { get; set; }

        [Required(ErrorMessage = "Section Header name is required")]
        public String Section_Header_Name { get; set; }

        [Required]
        public Int32 Section_Header_Position { get; set; }

        [Required]
        public Int32 Section_Header_Meeting_Id { get; set; }

        public Int32 Section_Header_Meeting_Number { get; set; }

        [Required]
        public Boolean Section_Header_Next_Agenda { get; set; }

        public int Group_Id { get; set; }
    }
}