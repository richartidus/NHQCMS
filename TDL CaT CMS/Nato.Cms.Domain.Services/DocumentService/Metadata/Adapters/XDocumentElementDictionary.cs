using System;
using System.IO;
using System.Xml.Linq;
using Nato.Cms.Domain.Services.DocumentService.Extensions;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters
{
    /// <summary>
    /// Class to allow manipulation of element values in an XDocument using key pairs.
    /// </summary>
    public class XDocumentElementDictionary
    {
        /// <summary>
        /// The XML document containing the elements.
        /// </summary>
        private readonly XDocument _serverPropertiesXDocument;

        /// <summary>
        /// Initializes a new instance of the <see cref="XDocumentElementDictionary"/> class.
        /// </summary>
        /// <param name="serverPropertiesXDocument">The XDocument backing store.</param>
        public XDocumentElementDictionary(XDocument serverPropertiesXDocument)
        {
            _serverPropertiesXDocument = serverPropertiesXDocument;
        }

        /// <summary>
        /// Get/set a specific elements value.
        /// </summary>
        /// <param name="elementName">The name of the element to update.</param>
        /// <returns>Value of the requested element.</returns>
        public string this[string elementName]
        {
            get
            {
                return _serverPropertiesXDocument.GetElementValue(elementName).GetWhitespaceAsNull();
            }

            set
            {
                if (value != null)
                {
                    _serverPropertiesXDocument.SetElementValue(elementName, value);
                }
                else
                {
                    _serverPropertiesXDocument.SetElementValue(elementName, string.Empty);
                }

                UpdateNilAttribute(elementName, value);
            }
        }

        /// <summary>
        /// Saves the XDocument backing store to a stream.
        /// </summary>
        /// <param name="targetStream">The stream to save the XDocument in.</param>
        public void Save(Stream targetStream)
        {
            _serverPropertiesXDocument.Save(targetStream);
            targetStream.SetLength(targetStream.Position);
        }

        /// <summary>
        /// Removes the xsi:nil attribute from an element if the value is not set to null or white space.
        /// </summary>
        /// <param name="elementName">The element being set.</param>
        /// <param name="value">The new value being set.</param>
        private void UpdateNilAttribute(string elementName, string value)
        {
            var element = _serverPropertiesXDocument.GetElementByLocalName(elementName);

            try
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    element.SetElementAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance", true);
                }
                else
                {
                    element.SetElementAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance", null);
                }
            }
            catch (InvalidOperationException)
            {
                // Not all will have nil attribute. This is expected.
            }
        }
    }
}
