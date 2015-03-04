using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Web.Mvc;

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
        [DisplayName("Senior Body")]
        public int SeniorBodyId { get; set; }
        
        [DisplayName("Senior Body")]
        public string SeniorBodyName { get; set; }

        public SelectList NatoBodies { get; set; }
    
  
    }

    
}
