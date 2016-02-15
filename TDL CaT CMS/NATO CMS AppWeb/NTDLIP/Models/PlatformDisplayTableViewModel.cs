using System.ComponentModel;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    public class PlatformDisplayTableViewModel
    {
        public int PlatformId { get; set; }

        public string Nation { get; set; }

        public string Service { get; set; }

        public string Platform { get; set; }

        public string Version { get; set; }

        public string Role { get; set; }

        [DisplayName("Retirement Year")]
        public string RetirementYear { get; set; }
    }
}
