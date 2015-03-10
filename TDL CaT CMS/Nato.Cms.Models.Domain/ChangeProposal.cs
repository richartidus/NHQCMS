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
        /// Configuration item the proposal is for
        /// </summary>
        public virtual ConfigurationItem ConfigurationItem { get; set; }

        /// <summary>
        /// The edition of the configuration item being targeted
        /// </summary>
        public virtual ConfigurationItemEdition TargetEdition { get; set; }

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
        public ChangeProposal(DocumentOwner originator, ConfigurationItem configurationItem, ConfigurationItemEdition targetEdition, int number, int id = default(int))
            : base(originator, id)
        {
            ConfigurationItem = configurationItem;
            TargetEdition = targetEdition;
            Number = number;
        }


    }
}
