using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.DocumentService.NumberGeneration
{
    /// <summary>
    /// Generates document numbers for document types submitted to capability teams
    /// </summary>
    public abstract class CapabilityTeamDocumentNumberGenerator : IDocumentNumberGenerator
    {
        /// <summary>
        /// Data store to use for queries
        /// </summary>
        private readonly UnitOfWork m_unitOfWork;

        /// <summary>
        /// The revision number for the document.
        /// </summary>
        protected int? _revisionNumber;

        /// <summary>
        /// Generates document numbers for document types submitted to capability teams
        /// </summary>
        /// <param name="unitOfWork">unit of work to be used by the generator</param>
        protected CapabilityTeamDocumentNumberGenerator(UnitOfWork unitOfWork)
        {
            m_unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Meeting the document will be submitted to
        /// </summary>
        public Meeting Meeting { get; set; }

        /// <summary>
        /// Originator of the document
        /// </summary>
        public DocumentOwner Originator { get; set; }

        /// <summary>
        /// Sets the revision number to generate the revision for.
        /// </summary>
        /// <typeparam name="T">Type of generator being updated.</typeparam>
        /// <param name="revisionNumber">Revision number.</param>
        /// <returns>Updated generator.</returns>
        public T SetRevisionNumber<T>(int? revisionNumber) where T : CapabilityTeamDocumentNumberGenerator
        {
            _revisionNumber = revisionNumber;

            return this as T;
        }

        /// <summary>
        /// Gets a repository for requested type
        /// </summary>
        /// <typeparam name="TEntity">Database entity for document type</typeparam>
        /// <returns>Repository</returns>
        protected GenericRepository<TEntity> GetRepository<TEntity>()
            where TEntity : DataStoreEntityBase
        {
            return m_unitOfWork.GetRepository<TEntity>();
        }

        /// <summary>
        /// Generates the number for a document.
        /// </summary>
        /// <returns>Generated number for the document.</returns>
        public abstract string GetNumber();

        /// <summary>
        /// Gets the number for a specific revision of a document.
        /// </summary>
        /// <returns>Generated number for a revision of a document.</returns>
        public abstract string GetDocumentNumberForRevision();
    }
}
