using System;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Nato.Cms.Domain.Services.DocumentService.Extensions.OpenXml
{
    /// <summary>
    /// Extension methods for <see cref="WordprocessingDocument"/> and child elements.
    /// </summary>
    internal static class WordprocessingDocumentExtensions
    {
        /// <summary>
        /// Gets the SdtBlock which contains a property with the passed tag.
        /// </summary>
        /// <param name="element">The element to find the SdtBlock within.</param>
        /// <param name="tagValue">The value of the tag to find.</param>
        /// <returns>SdtBlock containing the tag.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the tag cannot be found or if more than one instance exists.
        /// </exception>
        public static SdtBlock GetBlockContainingContentControlTag(this OpenXmlElement element, string tagValue)
        {
            return element.Descendants<SdtBlock>().Single(sdtBlock =>
                sdtBlock.Descendants<SdtProperties>().Single(sdtProperties =>
                    sdtProperties.GetFirstChild<Tag>().Val == tagValue) != null);
        }
    }
}
