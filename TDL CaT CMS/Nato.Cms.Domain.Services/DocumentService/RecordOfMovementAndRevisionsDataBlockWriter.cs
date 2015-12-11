using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.SharePoint.Client;
using Nato.Cms.Data.Migrations;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Responsible for taking a Change Proposal and returning a list of strings that represent the a line in the 
    /// Record Of Movements and Revisions block that appears in word
    /// </summary>
    public class RecordOfMovementAndRevisionsDataBlockWriter
    {

        /// <summary>
        /// Change proposal being processed
        /// </summary>
        private ChangeProposal m_changeProposal { get; set; }

        /// <summary>
        /// Record of movements and revisions data block lines that have been generated
        /// </summary>
        private List<string> m_dataBlock { get; set; }

        /// <summary>
        /// Determines the contents that should appear in the Record of Movements and Revisions block and returns it as an enumerable of strings
        /// Each entry represents a new line in the block
        /// </summary>
        /// <param name="changeProposal">Change proposal to write block for</param>
        /// <returns>List of string representing each line</returns>
        public IEnumerable<string> WriteDataBlock(ChangeProposal changeProposal)
        {
            m_dataBlock = new List<string>();

            m_changeProposal = changeProposal;

            if (m_changeProposal.OnlyContainsDrafts)
            {
                WriteDataBlockForDraftRevisionZeroChangeProposal();
            }

            return m_dataBlock;
        }

        /// <summary>
        /// Writes the data block for a change proposal that is at revision 0 and hasn't been published yet
        /// </summary>
        /// <param name="changeProposal"></param>
        /// <param name="dataBlock"></param>
        private void WriteDataBlockForDraftRevisionZeroChangeProposal()
        {
            var revision = m_changeProposal.GetUnpublishedRevision();
            m_dataBlock.Add(string.Format("M{0} R{1},", revision.Meeting.Number, revision.RevisionNumber));
        }

    }
}
