using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Presentation;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Domain.Services.DocumentService.Exceptions.OpenXml;
using BlipFill = DocumentFormat.OpenXml.Drawing.BlipFill;
using Paragraph = DocumentFormat.OpenXml.Drawing.Paragraph;
using Run = DocumentFormat.OpenXml.Drawing.Run;
using Shape = DocumentFormat.OpenXml.Presentation.Shape;
using ShapeProperties = DocumentFormat.OpenXml.Presentation.ShapeProperties;
using Tag = DocumentFormat.OpenXml.Wordprocessing.Tag;
using Text = DocumentFormat.OpenXml.Spreadsheet.Text;

namespace Nato.Cms.Domain.Services.DocumentService.Extensions
{
    /// <summary>
    /// Extension methods for the OpenXML SDK.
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
                    var xDocument = XDocument.Load(xmlPartStream);

                    if (xDocument.Root != null && xDocument.Root.Name.Namespace == namespaceUri)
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

        /// <summary>
        /// Gets the slide master of a presentation containing only one slide master.
        /// </summary>
        /// <param name="presentationDocument">The presentation to get the slide master of.</param>
        /// <returns>The slide master.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown if a slide master does not exist or if more than one slide master exists.
        /// </exception>
        public static SlideMaster GetSingleSlideMaster(this PresentationDocument presentationDocument)
        {
            return presentationDocument
                .PresentationPart
                .SlideMasterParts
                .Single()
                .SlideMaster;
        }

        /// <summary>
        /// Gets a slide by its name.
        /// </summary>
        /// <param name="presentationDocument">The presentation to get the slide from.</param>
        /// <param name="slideName">Name of the slide in the presentation.</param>
        /// <returns>The requested slide.</returns>
        /// <exception cref="SlideNotFoundException">
        /// Thrown if slide name doesn't exist or exists more than once.
        /// </exception>
        /// <remarks>
        /// This method will only get slides in the presentation. It will not include master slides etc.
        /// </remarks>
        public static Slide GetSlideByName(
            this PresentationDocument presentationDocument,
            string slideName)
        {
            var matchingSlidePart = presentationDocument
                .PresentationPart
                .SlideParts
                .SingleOrDefault(slidePart => slidePart.Slide.CommonSlideData.Name == slideName);

            if (matchingSlidePart == null)
            {
                throw new SlideNotFoundException();
            }

            return matchingSlidePart.Slide;
        }

        /// <summary>
        /// Gets all <see cref="Shape"/> elements with a matching name within a <see cref="PresentationDocument"/>.
        /// </summary>
        /// <param name="presentationDocument">Presentation to find shapes in.</param>
        /// <param name="shapeName">Name of the shapes to find.</param>
        /// <returns>Enumerable of found shapes.</returns>
        public static IEnumerable<Shape> GetShapesWithName(
            this PresentationDocument presentationDocument,
            string shapeName)
        {
            var matchingShapes = new List<Shape>();

            foreach (var slide in presentationDocument.GetAllSlides())
            {
                matchingShapes.AddRange(slide
                    .Descendants<Shape>()
                    .Where(shape => shape.NonVisualShapeProperties.NonVisualDrawingProperties.Name == shapeName));
            }

            return matchingShapes;
        }

        /// <summary>
        /// Gets a Shape by the Shape's name.
        /// </summary>
        /// <param name="slide">The slide to find the shape in.</param>
        /// <param name="shapeName">The name of the shape to find.</param>
        /// <returns>The requested shape.</returns>
        /// <exception cref="ShapeNotFoundException">
        /// Thrown if the shape cannot be found or if more than one instance exists.
        /// </exception>
        public static Shape GetShapeByName(
            this OpenXmlPartRootElement slide,
            string shapeName)
        {
            var matchingShape = slide
                .Descendants<Shape>()
                .SingleOrDefault(shape => shape.NonVisualShapeProperties.NonVisualDrawingProperties.Name == shapeName);

            if (matchingShape == null)
            {
                throw new ShapeNotFoundException();
            }

            return matchingShape;
        }

        /// <summary>
        /// Sets the fill of a Shape to a picture.
        /// </summary>
        /// <param name="shape">The shape to set the fill of.</param>
        /// <param name="containingPart">The OpenXML part containing the shape.</param>
        /// <param name="imageStream">The stream of the image to use as the fill.</param>
        public static void FillUsingImage(
            this Shape shape,
            OpenXmlPart containingPart,
            Stream imageStream)
        {
            var imagePart = CreateImagePartFromStream(containingPart, imageStream);

            var shapeProperties = shape.GetFirstChild<ShapeProperties>();
            var solidFill = shapeProperties.GetFirstChild<SolidFill>();

            var blip = new Blip { Embed = containingPart.GetIdOfPart(imagePart) };
            var blipFill = new BlipFill(blip, GetStretchFillProperty()) { Dpi = 0U, RotateWithShape = true };
            shapeProperties.InsertBefore(blipFill, solidFill);

            solidFill.Remove();
        }

        /// <summary>
        /// Replaces all instances of a string in a string table.
        /// </summary>
        /// <param name="stringTable">The string table to replace the string in.</param>
        /// <param name="oldValue">The old string value.</param>
        /// <param name="newValue">The new string value.</param>
        public static void ReplaceString(
            this SharedStringTable stringTable,
            string oldValue,
            string newValue)
        {
            var matchingTexts = stringTable
                .Descendants<Text>()
                .Where(text => text.Text == oldValue)
                .ToList();

            if (!matchingTexts.Any())
            {
                throw new InvalidOperationException(string.Format("Could not find {0} in string table.", oldValue));
            }

            foreach (var matchingText in matchingTexts)
            {
                matchingText.Text = newValue;
            }
        }

        /// <summary>
        /// Replaces the text within all shapes matching a name.
        /// </summary>
        /// <param name="presentationDocument">Presentation to change.</param>
        /// <param name="shapeName">Name of the shapes to set the text in.</param>
        /// <param name="newText">Text to use in matching shapes.</param>
        public static void SetValueOfShapesByName(this PresentationDocument presentationDocument, string shapeName, string newText)
        {
            foreach (var matchingShape in presentationDocument.GetShapesWithName(shapeName))
            {
                // Make a copy of any current styles so they can be re-applied later.
                var runProperties = matchingShape.TextBody.Descendants<DocumentFormat.OpenXml.Drawing.RunProperties>().FirstOrDefault()?.CloneNode(true);

                matchingShape.TextBody.RemoveAllChildren<Paragraph>();
                var valueRun = new Run(runProperties, new DocumentFormat.OpenXml.Drawing.Text(newText));
                matchingShape.TextBody.AppendChild(new Paragraph(valueRun));
            }
        }

        /// <summary>
        /// Creates an ImagePart from a Stream.
        /// </summary>
        /// <param name="containingPart">The OpenXmlPartContainer to store the ImagePart in.</param>
        /// <param name="imageStream">The stream containing the image to use.</param>
        /// <returns>The created ImagePart.</returns>
        private static ImagePart CreateImagePartFromStream(OpenXmlPartContainer containingPart, Stream imageStream)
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

        /// <summary>
        /// Gets a Stretch element that will stretch an image to fill the shape it is in.
        /// </summary>
        /// <returns>A Stretch element to fill the containing shape.</returns>
        private static Stretch GetStretchFillProperty()
        {
            return new Stretch { FillRectangle = new FillRectangle() };
        }

        /// <summary>
        /// Gets all slides (including master slides) in a presentation.
        /// </summary>
        /// <param name="presentationDocument">Presentation to get slides from.</param>
        /// <returns>Enumerable of all slides in a presentation.</returns>
        private static IEnumerable<OpenXmlPartRootElement> GetAllSlides(this PresentationDocument presentationDocument)
        {
            var presentationPart = presentationDocument.PresentationPart;

            var allSlides = new List<OpenXmlPartRootElement>();
            allSlides.AddRange(presentationPart.SlideParts.Select(slidePart => slidePart.Slide));
            allSlides.AddRange(presentationPart.SlideMasterParts.Select(slideMasterPart => slideMasterPart.SlideMaster));

            return allSlides;
        }
    }
}
