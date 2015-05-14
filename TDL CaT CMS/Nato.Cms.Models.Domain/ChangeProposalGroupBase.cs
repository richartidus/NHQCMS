using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Base class from which change proposal document groups can inherit from 
    /// </summary>
    public abstract class ChangeProposalGroupBase:DataStoreEntityBase
    {
        private ICollection<ChangeProposal> m_changeProposals = new Collection<ChangeProposal>();
        private ICollection<CommentSheet> m_commentSheets = new Collection<CommentSheet>();

        /// <summary>
        /// Unique Number of the document group
        /// </summary>
        public int Number { get; private set; }

        /// <summary>
        /// Group that owns the group
        /// </summary>
        public virtual Group Group { get; private set; }

        /// <summary>
        /// Change proposals in group
        /// </summary>
        public virtual ICollection<ChangeProposal> ChangeProposals
        {
            get { return m_changeProposals; }
            private set { m_changeProposals = value; }
        }

        /// <summary>
        /// Comments made against whole group of documents
        /// </summary>
        public virtual ICollection<CommentSheet> CommentSheets
        {
            get { return m_commentSheets; }
            private set { m_commentSheets = value; }
        }

        /// <summary>
        /// List of Configuration Items that are a part of this document group.
        /// </summary>
        public IEnumerable<ConfigurationItem> ConfigurationItems
        {
            get
            {
                return ChangeProposals.Select(changeProposal => changeProposal.ConfigurationItem);
            }
        }

        /// <summary>
        /// Gets the title of the Change Proposal with the highest number.
        /// </summary>
        public string LatestTitle
        {
            get
            {
                var latestCp = ChangeProposals.OrderByDescending(proposal => proposal.Number).FirstOrDefault();
                return latestCp == null ? string.Empty : latestCp.Title;
            }
        }

        /// <summary>
        /// EF constructor
        /// </summary>
        protected ChangeProposalGroupBase()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="group">Group the number belongs to</param>
        /// <param name="number">Number of group</param>
        protected ChangeProposalGroupBase(Group group,int number)
        {
            Number = number;
            Group = group;
        }
    }
   
}
