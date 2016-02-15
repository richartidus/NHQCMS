using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Nato.Cms.App.Web.Models
{
    public class SubHeadingViewModel
    {
        public string SubHeading { get; set; }

        public IEnumerable<DocumentReferencesViewModel> References { get; set; }

        public IEnumerable<DocumentActionsViewModel> Actions { get; set; }

        public IEnumerable<DocumentActionItemsViewModel> ActionItems { get; set; }

        public bool Strike { get; set; }

        public string FreeText { get; set; }
    }
}
