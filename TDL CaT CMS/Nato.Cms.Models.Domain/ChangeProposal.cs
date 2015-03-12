using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// A proposed change to a configuration item
    /// </summary>
    public class ChangeProposal : Document
    {
        /// <summary>
        /// 
        /// </summary>
        public int Number { get; private set; }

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
        /// The configuration item the change proposal is being raised against
        /// </summary>
        public virtual ConfigurationItem ConfigurationItem { get; private set; }
    

        /// <summary>
        /// EF Constructor
        /// </summary>
        protected ChangeProposal() { }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="originator"></param>
        /// <param name="configurationItem"></param>
        /// <param name="targetEdition"></param>
        /// <param name="number"></param>
        /// <param name="id"></param>
        public ChangeProposal(DocumentOwner originator,  ConfigurationItem configurationItem, int number,CapabilityTeamDocumentType type, int id = default(int))
            : base(originator,type, id)
        {
            ConfigurationItem = configurationItem;
            Number = number;
        }


    }
}
