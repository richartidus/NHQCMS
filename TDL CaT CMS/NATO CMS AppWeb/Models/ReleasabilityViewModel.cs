using Nato.Cms.Models.Domain;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for the Releasability model
    /// </summary>
    public class ReleasabilityViewModel
    {
        /// <summary>
        /// The ID of the Releasability.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The name of the Releasability.
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// List of communities. This is not stored in the actual model.
        /// </summary>
        public List<CheckableListTableViewModel> CommunitiesList { get; set; }

        /// <summary>
        /// List of nations. This is not stored in the actual model.
        /// </summary>
        public List<LinkedCheckableListTableViewModel> NationsList { get; set; }

        public ReleasabilityViewModel()
        {
            CommunitiesList = new List<CheckableListTableViewModel>();
            NationsList = new List<LinkedCheckableListTableViewModel>();
        }
    }
}