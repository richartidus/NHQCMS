using System;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Contains specifications for Nato working structures that unit tests can test against.
    /// </summary>
    /// <typeparam name="TNatoWorkingStructure">The type of NATO working structure that the specification is for.</typeparam>
    public class NatoWorkingStructureSpecification<TNatoWorkingStructure>
    {
        /// <summary>
        /// Gets or sets a factory method that returns a newly constructed valid example of the participating entity
        /// </summary>
        public Func<TNatoWorkingStructure> NatoWorkingStructureExampleFactoryMethod { get; set; }

        /// <summary>
        /// Gets or sets a list of valid names
        /// </summary>
        public string[] ValidNameExamples { get; set; }

        /// <summary>
        /// Gets or sets the examples of invalid names
        /// </summary>
        public string[] InvalidNameExamples { get; set; }
    }
}
