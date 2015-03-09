using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Old change proposal group type only used by TDL CaT
    /// </summary>
    public class CoordinatedChangeProposalGroup:ChangeProposalGroupBase
    {
        /// <summary>
        /// EF constructor
        /// </summary>
        protected CoordinatedChangeProposalGroup() : this(0)
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="groupNumber"></param>
        public CoordinatedChangeProposalGroup(int groupNumber) : base(groupNumber) { }

    }
}
