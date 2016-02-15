using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for displaying configuration item edition information
    /// </summary>
    public class ConfigurationItemEditionViewModel
    {

        /// <summary>
        /// Id of the configuration item
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Id of the configuration item this edition is for
        /// </summary>
        public int ConfigurationItemId { get; set; }

        /// <summary>
        /// Name of the edition
        /// </summary>
        [Required]
        public string Name { get; set; }

    }
}