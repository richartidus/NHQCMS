
namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Subtype of document which is only raised and submitted at the Capability team level.
    /// </summary>
    public abstract class CapabilityTeamDocument : Document
    {
        /// <summary>
        /// EF constructor
        /// </summary>
        protected CapabilityTeamDocument()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="originator">Originator of the document</param>
        /// <param name="type">Type of document</param>
        /// <param name="id">Id of the document</param>
        protected CapabilityTeamDocument(string documentNumberBase, DocumentOwner originator, DocumentType type, int id = default(int))
            : base(documentNumberBase, originator, type, id)
        { }

    }
}
