using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
{
    public class AgendaActionViewModel
    {
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// The order in which the action should appear relative to the other Action items.
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// Long description of the action as shown on the view.
        /// </summary>
        public string Description { get; set; }
    }
}