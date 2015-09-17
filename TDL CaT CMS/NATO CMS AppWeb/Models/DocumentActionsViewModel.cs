using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Nato.Cms.App.Web.Models
{
    public class DocumentActionsViewModel
    {
        public string Title { get; set; }

        public string SubTitle { get; set; }

        public bool Strike { get; set; }

        public string FreeText { get; set; }

        public string Status { get; set; }
    }
}
