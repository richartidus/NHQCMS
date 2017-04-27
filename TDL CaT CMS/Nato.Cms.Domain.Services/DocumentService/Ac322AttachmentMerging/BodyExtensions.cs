using System.Linq;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Nato.Cms.Domain.Services.DocumentService.Ac322AttachmentMerging
{
    /// <summary>
    /// Extension methods for <see cref="Body"/>.
    /// </summary>
    internal static class BodyExtensions
    {
        /// <summary>
        /// Moves the Document Final Section Properties from a <see cref="Body"/> to a child of the last
        /// <see cref="Paragraph"/>.
        /// </summary>
        /// <param name="body">Body to move section properties within.</param>
        /// <remarks>
        /// The final <see cref="SectionProperties"/> in a <see cref="WordprocessingDocument"/> exists in the body
        /// instead of in a paragraph. This method moves the properties from the body to the paragraph so other chunks
        /// can be inserted after it. See §17.6.17 of the OpenXML specification for more.
        /// </remarks>
        public static void MoveDocumentFinalSectionPropertiesToChildOfLastParagraph(this Body body)
        {
            // Gets the sections properties from the body.
            var bodySectionProperties = body.Elements<SectionProperties>().Single();

            // Get the last paragraph of the body and ensures it has properties to assign against.
            var lastParagraph = body.Elements<Paragraph>().Last();
            if (lastParagraph.ParagraphProperties == null)
            {
                lastParagraph.ParagraphProperties = new ParagraphProperties();
            }

            // Add a copy of the section properties from the body to the last paragraph.
            lastParagraph.ParagraphProperties.SectionProperties =
                bodySectionProperties.CloneNode(true) as SectionProperties;

            // Delete the section properties from the body.
            bodySectionProperties.Remove();
        }
    }
}
