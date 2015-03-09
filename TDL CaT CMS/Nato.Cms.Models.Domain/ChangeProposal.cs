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
        /// EF Constructor
        /// </summary>
        protected ChangeProposal() { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="configurationItemId"></param>
        /// <param name="number"></param>
        /// <param name="docTypeId"></param>
        /// <param name="nationId"></param>
        /// <param name="id"></param>
        public ChangeProposal(int configurationItemId,int number,int docTypeId,int nationId,int id = default(int)):base (docTypeId,nationId,id)
        {
            ConfigurationItemId = configurationItemId;
            Number = number;
        }

        /// <summary>
        /// EF foreign key
        /// </summary>
        [ForeignKey("ConfigurationItem")]
        public int ConfigurationItemId { get; private set; }
    }
}
