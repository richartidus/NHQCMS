using System.Collections.Generic;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    public class MainViewModel
    {
        public SearchBarViewModel SearchModel { get; set; }
        public List<PlatformDisplayTableViewModel> TableModels { get; set; }

    }
}