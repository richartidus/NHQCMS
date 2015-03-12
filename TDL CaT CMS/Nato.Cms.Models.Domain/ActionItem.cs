using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    public class ActionItem : DataStoreEntityBase<int>
    {
        protected ActionItem()
        {

        }

        public ActionItem(int Id = default(int))
            : base(Id)
        {

        }

        /// <summary>
        /// An Action Item is formatted in the following way:
        ///     xx/yy where:
        ///     xx is the Meeting number.
        ///     yy is the Action Item number.
        /// </summary>
        public int ActionItemNumber { get; set; }

        /// <summary>
        /// Foreign key for a Meeting.
        /// </summary>
        [ForeignKey("Meeting")]
        public int MeetingId { get; set; }

        /// <summary>
        /// Object relational link to a meeting.
        /// </summary>
        public virtual Meeting Meeting { get; set; }

    }
}
