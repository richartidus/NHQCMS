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
    public class CompanionSetChangeProposalGroup:ChangeProposalGroupBase
    {
        /// <summary>
        /// EF constructor
        /// </summary>
        protected CompanionSetChangeProposalGroup() : base()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="number"></param>
        public CompanionSetChangeProposalGroup(CapabilityTeam group,int number) : base(group,number) { }

    }
}
