using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// A proposed change to a configuration item
    /// </summary>
    public class ChangeProposal : Document
    {
        private ICollection<CommentSheet> m_CommentSheets = new List<CommentSheet>();

        /// <summary>
        /// 
        /// </summary>
        public int Number { get; private set; }

        /// <summary>
        /// The number for the change proposal. 
        /// </summary>
        /// <remarks>This is stored rather than derived each time  as this portion of the cp can never change</remarks>
        public string LongNumber { get; private set; }
    
        /// <summary>
        /// Change proposed is mandatory for implementation by National and NATO systems
        /// </summary>
        public bool CoordinatedImplementationRequired { get; set; }

        /// <summary>
        /// When the proposed change would need to be implemented by 
        /// </summary>
        public DateTime? NatoEffectiveDate { get; set; }

        /// <summary>
        /// The edition of the configuration item being targeted
        /// </summary>
        public virtual ConfigurationItemEdition TargetEdition { get; set; }

        /// <summary>
        /// Unique identifier for the document
        /// </summary>
        public override string DocumentNumber
        {
            get { return string.Format("{0}-R{1}", LongNumber, GetLatestRevision().RevisionNumber); }
        }

        /// <summary>
        /// The configuration item the change proposal is being raised against
        /// </summary>
        public virtual ConfigurationItem ConfigurationItem { get; private set; }

        /// <summary>
        /// The edition of the configuration item the change proposal was added into
        /// </summary>
        public virtual ConfigurationItemEdition EditionIncorporatedIn { get; set; }

        public virtual ICollection<CommentSheet> CommentSheets {
            get { return m_CommentSheets; }
            private set { m_CommentSheets = value; }
        } 
    
        /// <summary>
        /// EF Constructor
        /// </summary>
        protected ChangeProposal() { }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="longNumber"></param>
        /// <param name="originator"></param>
        /// <param name="configurationItem"></param>
        /// <param name="number"></param>
        /// <param name="type"></param>
        /// <param name="id"></param>
        public ChangeProposal(string longNumber,DocumentOwner originator,  ConfigurationItem configurationItem, int number,CapabilityTeamDocumentType type, int id = default(int))
            : base(originator,type, id)
        {
            LongNumber = longNumber;
            ConfigurationItem = configurationItem;
            Number = number;
        }



        
    }
}
