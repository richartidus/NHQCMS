using System;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.DocumentService.Ac322AttachmentConversion
{
    /// <summary>
    /// Prepares a <see cref="WordprocessingDocument"/> to be used in an <see cref="AltChunk"/> within another
    /// document.
    /// </summary>
    internal class OpenXmlContentConverter : IDocumentContentAltChunkConverter
    {
        /// <summary>
        /// <see cref="WordprocessingDocument"/> that has been opened as part of
        /// <see cref="ConvertToAltChunkStream(Stream)"/>.
        /// </summary>
        private WordprocessingDocument _wordprocessingDocument;

        /// <summary>
        /// Gets the <see cref="Document"/> property of <see cref="_wordprocessingDocument"/>.
        /// </summary>
        private DocumentFormat.OpenXml.Wordprocessing.Document Document
        {
            get { return _wordprocessingDocument.MainDocumentPart.Document; }
        }

        /// <summary>
        /// Prepare a <see cref="WordprocessingDocument"/> to be used in an <see cref="AltChunk"/> within another
        /// document.
        /// </summary>
        /// <param name="stream"><see cref="Stream"/> containing <see cref="WordprocessingDocument"/>.</param>
        /// <returns><see cref="Stream"/> to be used in another documents as a <see cref="AltChunk"/>.</returns>
        public Stream ConvertToAltChunkStream(Stream stream)
        {
            _wordprocessingDocument = WordprocessingDocument.Open(stream, true);

            RemoveSections();
            RemoveHeadersAndFooters();
            DifferentiateStyleNames();

            _wordprocessingDocument.Close();

            return stream;
        }

        /// <summary>
        /// Removes sections from <see cref="_wordprocessingDocument"/>.
        /// </summary>
        /// <remarks>
        /// This is required since sections are used to determine page numbers in the different attachments of a merged
        /// <see cref="Ac322Document"/>. Keeping them would cause page numbering to reset on the wrong pages.
        /// </remarks>
        private void RemoveSections()
        {
            // Sections are defined using SectionProperties in OpenXML. Find all of them in the document and remove.
            foreach (var sectionProperties in Document.Descendants<SectionProperties>())
            {
                sectionProperties.Remove();
            }
        }

        /// <summary>
        /// Removes headers and footers from <see cref="_wordprocessingDocument"/>.
        /// </summary>
        /// <remarks>Remove headers and footers since they are not part of the document content.</remarks>
        private void RemoveHeadersAndFooters()
        {
            // Delete all header and footer parts.
            _wordprocessingDocument.MainDocumentPart.DeleteParts(_wordprocessingDocument.MainDocumentPart.HeaderParts);
            _wordprocessingDocument.MainDocumentPart.DeleteParts(_wordprocessingDocument.MainDocumentPart.FooterParts);

            // Remove all references to the deleted headers.
            foreach (var headerReference in Document.Descendants<HeaderReference>())
            {
                headerReference.Remove();
            }

            // Remove all references to the deleted footers.
            foreach (var footerReference in Document.Descendants<FooterReference>())
            {
                footerReference.Remove();
            }
        }

        /// <summary>
        /// Changes style names to be unique to prevent conflicts with styles in other documents.
        /// </summary>
        private void DifferentiateStyleNames()
        {
            var allStyles = _wordprocessingDocument.MainDocumentPart.StyleDefinitionsPart.Styles.Elements<Style>();

            foreach (var style in allStyles)
            {
                // Generate a unique ID for the style.
                var newStyleId = $"style-{Guid.NewGuid()}";

                // Update inheriting styles to use new ID.
                foreach (var inheritingStyle in allStyles.GetBasedOn(style))
                {
                    inheritingStyle.BasedOn.Val = newStyleId;
                }

                // Update paragraphs to use new ID.
                UpdateParagraphStyles(style.StyleId, newStyleId);

                // Remove default flag to prevent conflicts with other documents.
                if (style.IsDefaultParagraphStyle())
                {
                    style.Default = false;

                    // Paragraphs with no style need to be updated since there is no longer a default style.
                    UpdateUnstyledParagraphs(newStyleId);
                }

                // Update style itself to use new ID.
                style.StyleId = newStyleId;

                // Update style name to be unique if it has one.
                if (style.StyleName != null)
                {
                    style.StyleName = new StyleName { Val = $"Attachment Style {Guid.NewGuid()}" };
                }
            }
        }

        /// <summary>
        /// Updates existing <see cref="ParagraphStyleId"/> elements to use a different ID.
        /// </summary>
        /// <param name="currentStyleId">Current ID of the style being changed.</param>
        /// <param name="newStyleId">New ID of the style being changed.</param>
        private void UpdateParagraphStyles(string currentStyleId, string newStyleId)
        {
            var elementsUsingStyle = Document
                .Descendants<ParagraphStyleId>()
                .Where(element => element.Val == currentStyleId);

            foreach (var elementUsingStyle in elementsUsingStyle)
            {
                elementUsingStyle.Val = newStyleId;
            }
        }

        /// <summary>
        /// Updates <see cref="Paragraph"/> elements that currently have no style to have a style.
        /// </summary>
        /// <param name="styleId">ID of the <see cref="Style"/> to apply to paragraphs with no style.</param>
        private void UpdateUnstyledParagraphs(string styleId)
        {
            foreach (var unstyledParagraph in Document.Descendants<Paragraph>().GetUnstyled())
            {
                // Ensure properties exist to put the new style in.
                if (unstyledParagraph.ParagraphProperties == null)
                {
                    unstyledParagraph.ParagraphProperties = new ParagraphProperties();
                }

                // Sets the paragraph style.
                unstyledParagraph.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId { Val = styleId };
            }
        }
    }
}
