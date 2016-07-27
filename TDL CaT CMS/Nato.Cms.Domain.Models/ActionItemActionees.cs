using System.ComponentModel.DataAnnotations.Schema;
﻿using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models
{
    public class ActionItemActionees : DataStoreEntityBase
    {
        /// <summary>
        /// Protected constructor for EF.
        /// </summary>
        protected ActionItemActionees()
        {
        }

        public ActionItemActionees(int Id = default(int))
            : base(Id)
        {
        }

        /// <summary>
        /// Gets or sets whether the actionee is included or exempt.
        /// </summary>
        public ActioneeInclusionType InclusionType { get; set; }

        /// <summary>
        /// Object relational link to the Meeting Action Item Id Foreign Key.
        /// </summary>
        public virtual ActionItem ActionItem { get; set; }

        /// <summary>
        /// Object relational link to the meeting Nation Id Foreign Key.
        /// </summary>
        public virtual DocumentOwner DocumentOwner { get; set; }
    }
}
