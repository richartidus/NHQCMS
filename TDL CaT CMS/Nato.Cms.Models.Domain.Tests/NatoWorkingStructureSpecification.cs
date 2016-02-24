using System;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Contains specifications for Nato working structures that unit tests can test against
    /// </summary>
    /// <typeparam name="TNatoWorkingStructure"></typeparam>
    public class NatoWorkingStructureSpecification<TNatoWorkingStructure>
        where TNatoWorkingStructure : NatoWorkingStructureEntity
    {
        /// <summary>
        /// A factory method that returns a newly constructed valid example of the participating entity
        /// </summary>
        public Func<TNatoWorkingStructure> NatoWorkingStructureExampleFactoryMethod { get; set; }

        /// <summary>
        /// List of valid names
        /// </summary>
        public string[] ValidNameExamples { get; set; }

        /// <summary>
        /// Examples of invalid names
        /// </summary>
        public string[] InvalidNameExamples { get; set; }
    }
}
