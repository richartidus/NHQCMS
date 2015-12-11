using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Archiving;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord
{
    /// <summary>
    /// Class for creating Change Proposal numbers and submission Paragraphs
    /// Works with either a single or multi-link <see cref="ChangeProposal"/>
    /// </summary>
    public class MovementRecordParagraphWriter
    {
        /// <summary>
        /// Local store of the <see cref="ChangeProposal"/> <see cref="Revision"/>
        /// </summary>
        private Revision m_changeProposalRevision;

        /// <summary>
        /// Change proposal as derived from the Change Proposal Revision
        /// </summary>
        private ChangeProposal m_changeProposal;

        /// <summary>
        /// Reference to the Word document (used for adding hyper links into the document)
        /// </summary>
        private WordprocessingDocumentFacade m_wordDocument;

        /// <summary>
        /// If True, then the Paragraph is created with a hyper link (e.g. is part of the .zip folder)
        /// </summary>
        private bool m_withLinks = false;

        /// <summary>
        /// Set the <see cref="ChangeProposal"/> to write the Paragraph for
        /// </summary>
        /// <param name="changeProposal">Either a Multi-Link or Single Link Document</param>
        /// <returns>This object</returns>
        public MovementRecordParagraphWriter ChangeProposal(Revision changeProposalRevision)
        {
            if (!(changeProposalRevision.Document is ChangeProposal))
            {
                throw new ArgumentException("Revision must be a Change Proposal");
            }
            m_changeProposalRevision = changeProposalRevision;
            m_changeProposal = (ChangeProposal)changeProposalRevision.Document;

            return this;
        }

        /// <summary>
        /// Set whether to create the Paragraph with a Hyper link or not.
        /// </summary>
        /// <param name="withLinks">True for Hyper links</param>
        /// <returns>This object</returns>
        public MovementRecordParagraphWriter WithLinks(bool withLinks)
        {
            m_withLinks = withLinks;

            return this;
        }

        /// <summary>
        /// Adds a reference to the Word document for the Movement Record
        /// </summary>
        /// <param name="wordDocument">The Word document that the Paragraph is being created in</param>
        /// <returns>This object</returns>
        public MovementRecordParagraphWriter WordDocument(WordprocessingDocumentFacade wordDocument)
        {
            m_wordDocument = wordDocument;

            return this;
        }

        public Paragraph GetParagraph()
        {
            var returnValue = default(Paragraph);

            string hyperlinkLocation = DetermineHyperlinkLocation();

            var fileUri = new Uri(string.Format("{0}", hyperlinkLocation), UriKind.RelativeOrAbsolute);
            var hlRelationship = m_wordDocument.AddHyperLinkRelationshipToDocument(fileUri, true, "mr" + m_changeProposal.Id.ToString());

            var text = new Text(m_changeProposalRevision.Document.DocumentNumber);
            var run = new Run();
            var runProperties = new RunProperties();
            var runFont = new RunFonts() { Ascii = "Arial", HighAnsi = "Arial" };
            var color = new Color() { Val = "242990" };

            var fontSize = new FontSize() { Val = "20" };
            runProperties.Append(fontSize);


            runProperties.Append(runFont);

            if (m_withLinks && m_changeProposalRevision.File != null)
            {
                runProperties.Append(color);
            }

            run.Append(runProperties);

            runProperties.Append(text);

            if (m_withLinks && m_changeProposalRevision.File != null)
            {
                var actionItemLink = new Hyperlink(run)
                {
                    Id = hlRelationship.Id,
                };

                var referenceLink = new Hyperlink(actionItemLink)
                {
                    Id = hlRelationship.Id
                };

                returnValue = new Paragraph(referenceLink);
            }
            else
            {
                returnValue = new Paragraph(run);
            }

            return returnValue;
        }

        /// <summary>
        /// Determines where
        /// </summary>
        /// <returns></returns>
        private string DetermineHyperlinkLocation()
        {
            if (m_changeProposalRevision.File != null)
            {
                var documentLocation = MeetingZipDirectoryStructure.SubmissionDirectory_SlDlcps;

                if (m_changeProposal.IsMultiDocumentChangeProposal)
                {
                    documentLocation = MeetingZipDirectoryStructure.SubmissionDirectory_MLDlcps;
                }

                return string.Format(@"../../{0}/{1}", documentLocation, m_changeProposalRevision.File.FullFileName);
            }
            else
            {
                return string.Empty;
            }
        }
    }
}
