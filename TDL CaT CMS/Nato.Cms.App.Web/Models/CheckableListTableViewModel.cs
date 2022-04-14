using System.ComponentModel;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Represents a checkable item in a CheckableListTable EditorFor view
    /// </summary>
    [Bind(Include = "Id, Checked")]
    public class CheckableListTableViewModel
    {
        /// <summary>
        /// Member variable for <see cref="Forced"/>.
        /// </summary>
        private bool m_forced;

        /// <summary>
        /// Id number to use as the checkbox value
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Text to show next to the checkbox
        /// </summary>
        [DisplayName("Title")]
        public string Label { get; set; }

        /// <summary>
        /// Whether the checkbox is checked or not
        /// </summary>
        public bool Checked { get; set; }

        /// <summary>
        /// Whether the option is forced to be selected.
        /// Setting this to true also sets the Checked property to true.
        /// </summary>
        public bool Forced
        {
            get
            {
                return m_forced;
            }

            set
            {
                if (value)
                {
                    Checked = true;
                }

                m_forced = value;
            }
        }
    }
}
