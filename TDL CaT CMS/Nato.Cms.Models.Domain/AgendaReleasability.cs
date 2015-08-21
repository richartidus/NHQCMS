using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// The user must choose a releasability  before the agenda is agreed.
    /// </summary>
    public class AgendaReleasability : DataStoreEntityBase
    {
        /// <summary>
        /// This releasability is then used for agenda, record of meeting, action item list, and movement record.
        /// These all relate back to a meeting.
        /// </summary>
        public Meeting Meeting { get; set; }

        /// <summary>
        /// The Classification that has been given to this item.
        /// </summary>
        public Classification Classification { get; set; }
    }
}
