using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public class ClassificationViewModel
    {
        /// <summary>
        /// The ID of the Classification.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The name of the Classification.
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// Whether items in the Classification can be transmitted over the internet.
        /// </summary>
        [Required]
        [DisplayName("Internet Transmissible")]
        public bool InternetTransmissible { get; set; }
    }
}