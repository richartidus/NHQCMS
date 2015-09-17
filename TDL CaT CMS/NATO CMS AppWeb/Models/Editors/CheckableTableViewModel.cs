using System;
using System.Collections.Generic;
using System.Linq;

namespace Nato.Cms.App.Web.Models.Editors
{
    public class CheckableTableViewModel
    {
        public Dictionary<int, string> Columns { get; set; }
        public IEnumerable<CheckableTableRowViewModel> Rows { get; set; }

        public CheckableTableViewModel()
        {
            Columns = new Dictionary<int, string>();
            Rows = new List<CheckableTableRowViewModel>();
        }
    }
}