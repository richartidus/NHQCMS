using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Responsible for representing an Agenda within a meeting.
    /// </summary>
    public class Agenda : DataStoreEntityBase<Agenda, int>
    {
        /// <summary>
        /// The Agenda (a meeting has an Agenda) will hold a list of Section Headers.
        /// These will be foreign keys to the Section Headers.
        /// </summary>
        [ForeignKey("SectionHeaderIds")]
        public IEnumerable<Int32> Section_Header_Ids { get; private set; }

        #region object links
        public virtual SectionHeader SectionHeaderIds { get; set; }
        #endregion
    }
}
