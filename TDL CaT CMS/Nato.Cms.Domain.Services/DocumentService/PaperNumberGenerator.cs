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
    public class PaperNumberGenerator : CapabilityTeamDocumentNumberGenerator
    {
        /// <summary>
        /// Paper type being generated
        /// </summary>
        private PaperDocumentType m_paperType;

        /// <summary>
        /// Generator of document numbers for Capability Team papers
        /// </summary>
        /// <param name="unitOfWork">Data store to use for queries</param>
        public PaperNumberGenerator(UnitOfWork unitOfWork) : base(unitOfWork)
        {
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
    }
}
