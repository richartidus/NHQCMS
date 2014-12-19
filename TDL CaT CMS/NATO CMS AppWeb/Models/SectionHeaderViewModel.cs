using System;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// The view model for the Agenda Controller.
    /// Keeping in line with the Single Responsibility, we place the data annotations here 
    /// for the guarded input on the view.
    /// </summary>
    public class SectionHeaderViewModel
    {
        [Required]
        public String Name { get; set; }

        [Required]
        public Int32 Position { get; set; }

        public Boolean Next_Agenda { get; set; }
    }
}