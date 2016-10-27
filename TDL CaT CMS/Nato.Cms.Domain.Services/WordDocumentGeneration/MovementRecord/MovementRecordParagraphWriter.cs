using System;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Archiving;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord
{
    /// <summary>
    /// Class for creating Change Proposal numbers and submission Paragraphs
    /// Works with either a single or multi-link <see cref="ChangeProposal"/>
    /// </summary>
    public class MovementRecordParagraphWriter
    {
        /// <summary>
        /// Change proposal as derived from the Change Proposal Revision
        /// </summary>
        private ChangeProposal m_changeProposal;

        /// <summary>
        /// Local store of the <see cref="ChangeProposal"/> <see cref="Revision"/>
        /// </summary>
        private Revision m_changeProposalRevision;

        /// <summary>
        /// Comment sheet as derived from the Comment Sheet Revision
        /// </summary>
        private CommentSheet m_commentSheet;

        /// <summary>
        /// Local store for the <see cref="CommentSheet"/> <see cref="Revision"/>
        /// </summary>
        private Revision m_commentSheetRevision;

        /// <summary>
        /// If True, then the Paragraph is created with a hyper link (e.g. is part of the .zip folder)
        /// </summary>
        private bool m_withLinks = false;

        /// <summary>
        /// Reference to the Word document (used for adding hyper links into the document)
        /// </summary>
        private WordprocessingDocumentFacade m_wordDocument;

        /// <summary>
        /// Set the <see cref="ChangeProposal"/> to write the Paragraph for
        /// </summary>
        /// <param name="changeProposalRevision">Either a Multi-Link or Single Link Document</param>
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
        /// Sets the <see cref="CommentSheet"/> to write the Paragraph for
        /// </summary>
        /// <param name="commentSheetRevision">A comment sheet to either a Multi-link or Single-link Document</param>
        /// <returns>This object</returns>
        public MovementRecordParagraphWriter CommentSheet(Revision commentSheetRevision)
        {
            if (!(commentSheetRevision.Document is CommentSheet))
            {
                throw new ArgumentException("Revision must be a Comment Sheet");
            }

            m_commentSheetRevision = commentSheetRevision;
            m_commentSheet = (CommentSheet)commentSheetRevision.Document;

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

        // TODO: Refactor this
        public Paragraph GetParagraph()
        {
            var returnValue = default(Paragraph);

            var id = default(string);
            var text = default(Text);

            if (m_commentSheetRevision != null)
            {
                id = "cs" + m_commentSheet.Id.ToString();
                text = new Text(m_commentSheetRevision.Document.DocumentNumber);
            }
            else
            {
                id = "cp" + m_changeProposal.Id.ToString();
                text = new Text(m_changeProposalRevision.Document.DocumentNumber);
            }

            string hyperlinkLocation = DetermineHyperlinkLocation();

            var fileUri = new Uri(string.Format("{0}", hyperlinkLocation), UriKind.RelativeOrAbsolute);
            var hlRelationship = m_wordDocument.AddHyperLinkRelationshipToDocument(fileUri, true, id);

            var run = new Run();
            var runProperties = new RunProperties();
            var runFont = new RunFonts() { Ascii = "Arial", HighAnsi = "Arial" };
            var color = new Color() { Val = "242990" };
            var fontSize = new FontSize() { Val = "20" };

            runProperties.Append(fontSize);
            runProperties.Append(runFont);

            var shouldCreateHyperlinks = false;

            if (m_withLinks && m_changeProposalRevision != null && m_changeProposalRevision.PublishedFile != null)
            {
                runProperties.Append(color);
                shouldCreateHyperlinks = true;
            }

            if (m_withLinks && m_commentSheetRevision != null && m_commentSheetRevision.PublishedFile != null)
            {
                runProperties.Append(color);
                shouldCreateHyperlinks = true;
            }

            run.Append(runProperties);

            runProperties.Append(text);

            if (shouldCreateHyperlinks)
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

            if (m_commentSheet != null)
            {
                returnValue.ParagraphProperties = new ParagraphProperties()
                {
                    ParagraphStyleId = new ParagraphStyleId() { Val = "mrSubmission" }
                };
            }

            return returnValue;
        }

        /// <summary>
        /// Determines where the Hyper-link should point to
        /// </summary>
        /// <returns>Hyper-link including the file path (relative path)</returns>
        private string DetermineHyperlinkLocation()
        {
            var returnValue = string.Empty;

            // For Change Proposals
            if (m_changeProposalRevision != null && m_changeProposalRevision.PublishedFile != null)
            {
                var documentLocation = MeetingZipDirectoryStructure.SubmissionDirectorySingleLinkChangeProposals;
                if (m_changeProposal.IsMultiDocumentChangeProposal)
                {
                    documentLocation = MeetingZipDirectoryStructure.SubmissionDirectoryMultiLinkChangeProposals;
                }

                returnValue = string.Format(
                    @"../../{0}/{1}",
                    documentLocation,
                    m_changeProposalRevision.PublishedFile.FullFileName);
            }

            // For Comment Sheets relating to Change Proposals
            if (m_commentSheetRevision != null && m_commentSheetRevision.PublishedFile != null)
            {
                returnValue = string.Format(
                    @"../../{0}/{1}",
                    MeetingZipDirectoryStructure.SubmissionDirectoryChangeProposalCommentSheets,
                    m_commentSheetRevision.PublishedFile.FullFileName);
            }

            return returnValue;
        }
    }
}
