namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Old change proposal group type only used by TDL CaT
    /// </summary>
    public class CompanionSetChangeProposalGroup : ChangeProposalGroupBase
    {
        /// <summary>
        /// EF constructor
        /// </summary>
        protected CompanionSetChangeProposalGroup()
            : base()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="number"></param>
        public CompanionSetChangeProposalGroup(CapabilityTeam group, int number)
            : base(group, number)
        {
        }
    }
}
