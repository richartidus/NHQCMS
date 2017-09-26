using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Services.DocumentService.NumberGeneration
{
    /// <summary>
    /// Extension methods to allow fluent API Chaining of capability team number generator
    /// </summary>
    public static class CapabilityTeamNumberGeneratorExtensions
    {
        /// <summary>
        /// Sets the meeting to generate a number for
        /// </summary>
        /// <param name="capabilityTeamNumberGenerator">Number generator to set meeting on</param>
        /// <param name="meeting">Meeting document will be submitted to</param>
        /// <returns>This number generator</returns>
        public static T SetMeeting<T>(this T capabilityTeamNumberGenerator, Meeting meeting)
            where T : CapabilityTeamDocumentNumberGenerator
        {
            capabilityTeamNumberGenerator.Meeting = meeting;

            return capabilityTeamNumberGenerator;
        }

        /// <summary>
        /// The originator of the document
        /// </summary>
        /// <param name="capabilityTeamNumberGenerator">Number generator to set originator on</param>
        /// <param name="originator">Originator of the document</param>
        /// <returns>This number generator</returns>
        public static T SetOriginator<T>(this T capabilityTeamNumberGenerator, DocumentOwner originator)
            where T : CapabilityTeamDocumentNumberGenerator
        {
            capabilityTeamNumberGenerator.Originator = originator;

            return capabilityTeamNumberGenerator;
        }
    }
}
