using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// This view model relates to the <paramref name="AgendaController"/>.
    /// Any views that stem from this Controller can use this view model as a means
    /// to transferring data from the system to the Views DOM.
    /// </summary>
    public class AgendaViewModel
    {
        /// <summary>
        /// The number of the meeting relating to the Agenda being edited.
        /// </summary>
        public int Meeting_Number { get; set; }

        public List<SectionHeaderItems> Section_Header_Items { get; set; }
    }
}