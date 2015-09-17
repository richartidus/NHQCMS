using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.Editors
{
    public class CheckableTableRowViewModel
    {
        public List<CheckableTableItemViewModel> Items { get; set; }

        public CheckableTableRowViewModel()
        {
            Items = new List<CheckableTableItemViewModel>();
        }
    }
}