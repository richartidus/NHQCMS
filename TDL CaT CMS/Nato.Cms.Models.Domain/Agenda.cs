using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    public class Agenda : DataStoreEntityBase<int>
    {
        /// <summary>
        /// Protected for EF sake.
        /// </summary>
        protected Agenda()
        {

        }

        /// <summary>
        /// Identifies if an Agenda Meeting is closed or not.
        /// </summary>
        public bool IsClosed { get; set; }

        /// <summary>
        /// Foreign key for the Meeting that the Agenda Meeting belongs to.
        /// </summary>
        [ForeignKey("Meeting")]
        public int MeetingId { get; set; }

        /// <summary>
        /// Link property for the Foreign Key.
        /// </summary>
        public virtual Meeting Meeting { get; set; }
    }
}
