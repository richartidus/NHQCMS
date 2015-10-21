using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Nato.Cms.App.Web.Models
{
    public class HeadingViewModel
    {
        public string Heading { get; set; }

        public IEnumerable<SubHeadingViewModel> SubHeading { get; set; }

        public bool Strike { get; set; }

        public string FreeText { get; set; }
    }
}
