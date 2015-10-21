using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Nato.Cms.App.Web.Models
{
    public class DocumentReferencesViewModel
    {
        /// <summary>
        /// Revision id of the document
        /// </summary>        
        public int RevisionId { get; set; }

        public string Title { get; set; }
       
        public bool Strike { get; set; }

        public string FreeText { get; set; }
    }
}
