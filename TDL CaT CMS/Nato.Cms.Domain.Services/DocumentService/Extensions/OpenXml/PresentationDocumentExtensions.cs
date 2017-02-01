using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Presentation;
using Nato.Cms.Domain.Services.DocumentService.Exceptions.OpenXml;
using BlipFill = DocumentFormat.OpenXml.Drawing.BlipFill;
using Shape = DocumentFormat.OpenXml.Presentation.Shape;
using ShapeProperties = DocumentFormat.OpenXml.Presentation.ShapeProperties;
using Text = DocumentFormat.OpenXml.Drawing.Text;

namespace Nato.Cms.Domain.Services.DocumentService.Extensions.OpenXml
{
    /// <summary>
    /// Extension methods for <see cref="PresentationDocument"/> and child elements.
    /// </summary>
    internal static class PresentationDocumentExtensions
    {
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
        public static Slide GetSlideByName(this PresentationDocument presentationDocument, string slideName)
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
        /// Gets a Shape by the Shape's name.
        /// </summary>
        /// <param name="slide">The slide to find the shape in.</param>
        /// <param name="shapeName">The name of the shape to find.</param>
        /// <returns>The requested shape.</returns>
        /// <exception cref="ShapeNotFoundException">
        /// Thrown if the shape cannot be found or if more than one instance exists.
        /// </exception>
        public static Shape GetShapeByName(this OpenXmlPartRootElement slide, string shapeName)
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
        /// Replaces the text within all shapes matching a name.
        /// </summary>
        /// <param name="presentationDocument">Presentation to change.</param>
        /// <param name="shapeName">Name of the shapes to set the text in.</param>
        /// <param name="newText">Text to use in matching shapes.</param>
        public static void SetValueOfShapesByName(
            this PresentationDocument presentationDocument,
            string shapeName,
            string newText)
        {
            foreach (var matchingShape in presentationDocument.GetShapesWithName(shapeName))
            {
                // Make a copy of any current styles so they can be re-applied later.
                var runProperties = matchingShape
                    .TextBody
                    .Descendants<RunProperties>()
                    .FirstOrDefault()
                    ?.CloneNode(true);

                matchingShape.TextBody.RemoveAllChildren<Paragraph>();
                var valueRun = new Run(runProperties, new Text(newText));
                matchingShape.TextBody.AppendChild(new Paragraph(valueRun));
            }
        }

        /// <summary>
        /// Sets the fill of a Shape to a picture.
        /// </summary>
        /// <param name="shape">The shape to set the fill of.</param>
        /// <param name="containingPart">The OpenXML part containing the shape.</param>
        /// <param name="imageStream">The stream of the image to use as the fill.</param>
        public static void FillUsingImage(this Shape shape, OpenXmlPart containingPart, Stream imageStream)
        {
            var imagePart = containingPart.CreateImagePartFromStream(imageStream);

            var shapeProperties = shape.GetFirstChild<ShapeProperties>();
            var solidFill = shapeProperties.GetFirstChild<SolidFill>();

            var blip = new Blip { Embed = containingPart.GetIdOfPart(imagePart) };
            var blipFill = new BlipFill(blip, GetStretchFillProperty()) { Dpi = 0U, RotateWithShape = true };
            shapeProperties.InsertBefore(blipFill, solidFill);

            solidFill.Remove();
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
            allSlides.AddRange(presentationPart.SlideParts.Select(slidePart =>
                slidePart.Slide));
            allSlides.AddRange(presentationPart.SlideMasterParts.Select(slideMasterPart =>
                slideMasterPart.SlideMaster));

            return allSlides;
        }

        /// <summary>
        /// Gets a Stretch element that will stretch an image to fill the shape it is in.
        /// </summary>
        /// <returns>A Stretch element to fill the containing shape.</returns>
        private static Stretch GetStretchFillProperty()
        {
            return new Stretch { FillRectangle = new FillRectangle() };
        }
    }
}
