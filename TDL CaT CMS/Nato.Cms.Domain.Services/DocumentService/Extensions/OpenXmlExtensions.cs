using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;

namespace Nato.Cms.Domain.Services.DocumentService.Extensions
{
    static class OpenXmlExtensions
    {
        /// <summary>
        /// Finds an Custom XML Part in an OpenXML document by its root namespace.
        /// </summary>
        /// <param name="customXmlParts">Collection of CustomXmlPart to search in.</param>
        /// <param name="namespaceUri">The root XML namespace to find.</param>
        /// <returns>Custom XML Part that contains the passed root namespace.</returns>
        /// <exception cref="CustomXmlPartNotFoundException">Thrown if the Custom XML Part cannot be found.</exception>
        public static CustomXmlPart GetCustomXmlPartByNamespace(this IEnumerable<CustomXmlPart> customXmlParts, string namespaceUri)
        {
            foreach (var xmlPart in customXmlParts)
            {
                using (var xmlPartStream = xmlPart.GetStream(FileMode.Open, FileAccess.Read))
                {
                    var xDocument = XDocument.Load(xmlPartStream);

                    if (xDocument.Root != null && xDocument.Root.Name.Namespace == namespaceUri)
                    {
                        return xmlPart;
                    }
                }
            }

            throw new CustomXmlPartNotFoundException(string.Format(
                "The root namespace {0} could not be found in any of the passed Custom XML Parts.", namespaceUri));
        }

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
