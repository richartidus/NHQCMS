using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Base class from which change proposal document groups can inherit from 
    /// </summary>
    public abstract class ChangeProposalGroupBase:DataStoreEntityBase<int>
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
        public ICollection<ChangeProposal> ChangeProposals
        {
            get { return m_changeProposals; }
            private set { m_changeProposals = value; }
        }

        /// <summary>
        /// Comments made against whole group of documents
        /// </summary>
        public ICollection<CommentSheet> CommentSheets
        {
            get { return m_commentSheets; }
            private set { m_commentSheets = value; }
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
