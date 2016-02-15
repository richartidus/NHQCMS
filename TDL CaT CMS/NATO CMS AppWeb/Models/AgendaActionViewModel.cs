using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
{
    public class AgendaActionViewModel
    {
        /// <summary>
        /// The Id of the AgendaAction that is returned to the view.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The Id of the Agenda Item that the Agenda Action belongs to.
        /// </summary>
        [Required]
        public int Agenda_Item_Id { get; set; }

        /// <summary>
        /// The order in which the action should appear relative to the other Action items.
        /// </summary>
        [Required(ErrorMessage = "The Order is required")]
        public int Order { get; set; }

        /// <summary>
        /// Long description of the action as shown on the view.
        /// </summary>
        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }
    }
}
