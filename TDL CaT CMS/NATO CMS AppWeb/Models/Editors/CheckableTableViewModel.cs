using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.Editors
{
    public class CheckableTableViewModel
    {
        public Dictionary<int, string> Columns { get; set; }
        public Dictionary<int, string> Rows { get; set; }

        public List<CheckableTableItemViewModel> Values { get; set; }

        public CheckableTableViewModel()
        {
            Columns = new Dictionary<int, string>();
            Rows = new Dictionary<int, string>();

            Values = new List<CheckableTableItemViewModel>();
        }
    }
}