using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for the Service model
    /// </summary>
    public class ServiceViewModel
    {
        /// <summary>
        /// Database ID for the service
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Name of the service
        /// </summary>
        [Required]
        public string Name { get; set; }
    }
}