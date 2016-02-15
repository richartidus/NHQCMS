using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for the Remove Group page.
    /// </summary>
    public class RemoveGroupViewModel
    {
        /// <summary>
        /// Creates a RemoveGroupViewModel. Parameterless constructor used via model binding.
        /// </summary>
        public RemoveGroupViewModel()
        {
        }

        /// <summary>
        /// Creates a RemoveGroupViewModel.
        /// </summary>
        /// <param name="id">The ID of the group being left.</param>
        /// <param name="name">The display name of the group being left.</param>
        public RemoveGroupViewModel(int id, string name)
        {
            Id = id;
            Name = name;
        }

        /// <summary>
        /// The ID of the group.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// The name of the group.
        /// </summary>
        public string Name { get; set; }
    }
}
