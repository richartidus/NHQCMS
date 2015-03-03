using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for the NATO agency object
    /// </summary>
    public class NatoAgencyViewModel
    {

        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public int SeniorBodyId { get; set; }

        public string SeniorBodyName { get; set; }
  
    }

    
}
