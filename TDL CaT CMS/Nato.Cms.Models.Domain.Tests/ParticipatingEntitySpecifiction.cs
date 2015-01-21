using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Contains the specification for particpating entity type used by the partcipating entity test class base.
    /// </summary>
    public class ParticipatingEntitySpecifiction<TParticipatingEntity> where TParticipatingEntity:ParticipatingEntity
    {

        /// <summary>
        /// A factory method that returns a newly constructed valid example of the partcipating entity
        /// </summary>
        public Func<TParticipatingEntity> PartcipatingEntityExampleFactoryMethod { get; set; } 
        
        /// <summary>
        /// List of valid names for the participating entity type
        /// </summary>
        public string[] ValidNameExamples { get; set; }

        /// <summary>
        /// Examples of invalid names
        /// </summary>
        public string[] InvalidNameExamples { get; set; }

        /// <summary>
        /// Valid abbreviations for the partcipating entity
        /// </summary>
        public string[] ValidAbbreviationExamples { get; set; }

        /// <summary>
        /// Examples of invalid abbreviations for the partcipating entity
        /// </summary>
        public string[] InvalidAbbreviationExamples { get; set; }
    }
    
}
