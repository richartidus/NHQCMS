using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;

namespace Nato.Cms.Domain.Services.DocumentService.Extensions.OpenXml
{
    /// <summary>
    /// Extension methods for common <see cref="DocumentFormat.OpenXml"/> elements.
    /// </summary>
    internal static class OpenXmlExtensions
    {
        /// <summary>
        /// Finds an Custom XML Part in an OpenXML document by its root namespace.
        /// </summary>
        /// <param name="customXmlParts">Collection of CustomXmlPart to search in.</param>
        /// <param name="namespaceUri">The root XML namespace to find.</param>
        /// <returns>Custom XML Part that contains the passed root namespace.</returns>
        /// <exception cref="CustomXmlPartNotFoundException">Thrown if the Custom XML Part cannot be found.</exception>
        public static CustomXmlPart GetCustomXmlPartByNamespace(
            this IEnumerable<CustomXmlPart> customXmlParts,
            string namespaceUri)
        {
            foreach (var xmlPart in customXmlParts)
            {
                using (var xmlPartStream = xmlPart.GetStream(FileMode.Open, FileAccess.Read))
                {
                    var xmlDocument = XDocument.Load(xmlPartStream);

                    if (xmlDocument.Root != null && xmlDocument.Root.Name.Namespace == namespaceUri)
                    {
                        return xmlPart;
                    }
                }
            }

            throw new CustomXmlPartNotFoundException(
                string.Format(
                    "The root namespace {0} could not be found in any of the passed Custom XML Parts.",
                    namespaceUri));
        }

        /// <summary>
        /// Creates an ImagePart from a Stream.
        /// </summary>
        /// <param name="containingPart">The OpenXmlPartContainer to store the ImagePart in.</param>
        /// <param name="imageStream">The stream containing the image to use.</param>
        /// <returns>The created ImagePart.</returns>
        public static ImagePart CreateImagePartFromStream(this OpenXmlPartContainer containingPart, Stream imageStream)
        {
            var imageMimeType = GetMimeTypeFromImageStream(imageStream);
            var imagePart = containingPart.AddNewPart<ImagePart>(imageMimeType, null);
            imagePart.FeedData(imageStream);

            return imagePart;
        }

        /// <summary>
        /// Gets the MIME type of a stream containing an image.
        /// </summary>
        /// <param name="imageStream">The stream containing the image.</param>
        /// <returns>The MIME type of the image.</returns>
        private static string GetMimeTypeFromImageStream(Stream imageStream)
        {
            var imageMimeType = default(string);

            var oldStreamPosition = imageStream.Position;
            imageStream.Position = 0;

            using (var image = Image.FromStream(imageStream))
            {
                imageMimeType = image.GetMimeType();
            }

            imageStream.Position = oldStreamPosition;

            return imageMimeType;
        }
    }
}
