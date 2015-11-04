using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService
{

    /// <summary>
    /// Generates document numbers for document types submitted to capability teams
    /// </summary>
    public abstract class CapabilityTeamDocumentNumberGenerator
    {
        /// <summary>
        /// Meeting the document will be submitted to
        /// </summary>
        protected Meeting m_meeting;

        /// <summary>
        /// Originator of the document
        /// </summary>
        protected DocumentOwner m_originator;

        /// <summary>
        /// Data store to use for queries
        /// </summary>
        private readonly UnitOfWork m_unitOfWork;

        /// <summary>
        /// Generates document numbers for document types submitted to capability teams
        /// </summary>
        /// <param name="unitOfWork">unit of work to be used by the generator</param>
        protected CapabilityTeamDocumentNumberGenerator(UnitOfWork unitOfWork)
        {
            m_unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the meeting to generate a number for
        /// </summary>
        /// <param name="meeting">Meeting document will be submitted to</param>
        /// <returns>This number generator</returns>
        public CapabilityTeamDocumentNumberGenerator SetMeeting(Meeting meeting)
        {
            m_meeting = meeting;

            return this;
        }

        /// <summary>
        /// The originator of the document
        /// </summary>
        /// <param name="originator">Originator of the document</param>
        /// <returns>This number generator</returns>
        public CapabilityTeamDocumentNumberGenerator SetOriginator(DocumentOwner originator)
        {
            m_originator = originator;

            return this;
        }

        /// <summary>
        /// Gets a repository for requested type
        /// </summary>
        /// <typeparam name="TEntity">Database entity for document type</typeparam>
        /// <returns>Repository</returns>
        protected GenericRepository<TEntity> GetRepository<TEntity>() where TEntity : DataStoreEntityBase
        {
            return m_unitOfWork.GetRepository<TEntity>();
        }
    }
}