using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    public class ActionItemNations : DataStoreEntityBase<int>
    {
        /// <summary>
        /// Protected constructor for EF.
        /// </summary>
        protected ActionItemNations()
        {

        }

        public ActionItemNations(int Id = default(int))
            : base(Id)
        {

        }

        /// <summary>
        /// The Id that the Meeting belongs to
        /// </summary>
        [ForeignKey("MeetingActionItem")]
        public int MeetingActionItemId { get; set; }

        /// <summary>
        /// A Foreign Key to a Document Owner (this contains the Nations).
        /// </summary>
        [ForeignKey("DocumentOwner")]
        public int NationId { get; set; }

        /// <summary>
        /// Identifies whether the nation is included (true) or excluded (false).
        /// </summary>
        public bool IsIncluded { get; set; }

        /// <summary>
        /// Object relational link to the Meeting Action Item Id Foreign Key.
        /// </summary>
        public virtual MeetingActionItem MeetingActionItem { get; set; }

        /// <summary>
        /// Object relational link to the meeting Nation Id Foreign Key.
        /// </summary>
        public virtual DocumentOwner DocumentOwner { get; set; }
    }
}
