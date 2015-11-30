using System;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Nato.Cms.Domain.Services.DocumentService.Extensions
{
    /// <summary>
    /// Extension methods for OpenXml objects.
    /// </summary>
    static class OpenXmlExtensions
    {
        /// <summary>
        /// Gets the SdtBlock which contains a property with the passed tag.
        /// </summary>
        /// <param name="element">The element to find the SdtBlock within.</param>
        /// <param name="tagValue">The value of the tag to find.</param>
        /// <returns>SdtBlock containing the tag.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the tag cannot be found or if more than one instance exists.</exception>
        public static SdtBlock GetBlockContainingContentControlTag(this OpenXmlElement element, string tagValue)
        {
            return element.Descendants<SdtBlock>().Single(sdtBlock =>
                sdtBlock.Descendants<SdtProperties>().Single(sdtProperties =>
                    sdtProperties.GetFirstChild<Tag>().Val == tagValue) != null);
        }
    }
}
