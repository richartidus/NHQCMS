using System.ComponentModel;

namespace Nato.Cms.App.Web.Models
{
    public class ImsHeaderLogoViewModel
    {
        /// <summary>
        /// The database ID of the header logo.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The display name of the header logo.
        /// </summary>
        [DisplayName("Display Name")]
        public string DisplayName { get; set; }
    }
}