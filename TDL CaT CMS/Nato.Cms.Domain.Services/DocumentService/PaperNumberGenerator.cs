using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Data;
using Nato.Cms.Data.Migrations;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Generator of document numbers for Capability Team papers
    /// </summary>
    public class PaperNumberGenerator
    {
        /// <summary>
        /// Meeting the document will be submitted to
        /// </summary>
        private Meeting m_meeting;

        /// <summary>
        /// Originator of the document
        /// </summary>
        private DocumentOwner m_originator;

        /// <summary>
        /// Paper type being generated
        /// </summary>
        private PaperDocumentType m_paperType;

        /// <summary>
        /// Data store to use for queries
        /// </summary>
        private readonly UnitOfWork m_unitOfWork;

        /// <summary>
        /// Generator of document numbers for Capability Team papers
        /// </summary>
        /// <param name="unitOfWork">Data store to use for queries</param>
        public PaperNumberGenerator(UnitOfWork unitOfWork)
        {
            m_unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the paper type to generate number for
        /// </summary>
        /// <param name="paperType">Paper type</param>
        /// <returns>This number generator</returns>
        public PaperNumberGenerator SetPaperType(PaperDocumentType paperType)
        {
            m_paperType = paperType;

            return this;
        }

        /// <summary>
        /// Sets the meeting to generate a number for
        /// </summary>
        /// <param name="meeting">Meeting document will be submitted to</param>
        /// <returns>This number generator</returns>
        public PaperNumberGenerator SetMeeting(Meeting meeting)
        {
            m_meeting = meeting;

            return this;
        }

        /// <summary>
        /// The originator of the document
        /// </summary>
        /// <param name="originator">Originator of the document</param>
        /// <returns>This number generator</returns>
        public PaperNumberGenerator SetOriginator(DocumentOwner originator)
        {
            m_originator = originator;

            return this;
        }

        /// <summary>
        /// Returns the next available document number
        /// </summary>
        /// <returns></returns>
        public string GetNumber()
        {
            var nextPaperNumber = GetNextPaperSequenceNumber();
            var documentNumberPrefix = string.Format("{0}-{1}-M{2:00}-{3}{4:00}",
                m_meeting.Group.DocumentPrefix,
                m_originator.Abbreviation,
                m_meeting.Number,
                m_paperType.PaperTypeAbbreviaton,
                nextPaperNumber);

            return documentNumberPrefix;
        }

        /// <summary>
        /// Gets the next sequence number for the specified paper type
        /// </summary>
        /// <returns>Next paper sequence</returns>
        private int GetNextPaperSequenceNumber()
        {
            var currentPaperNumber = GetRepository<Document>().Get(document =>
                document.Type.Id == m_paperType.Id
                && document.Originator.Id == m_originator.Id
                && document.Revisions.Count(revision => revision.Meeting.Id == m_meeting.Id && revision.RevisionNumber == 0) > 0)
                .Count();

            return currentPaperNumber + 1;
        }

        /// <summary>
        /// Gets a repository for requested type
        /// </summary>
        /// <typeparam name="TEntity">Database entity for document type</typeparam>
        /// <returns>Repository</returns>
        private GenericRepository<TEntity> GetRepository<TEntity>() where TEntity : DataStoreEntityBase
        {
            return m_unitOfWork.GetRepository<TEntity>();
        }
    }
}
