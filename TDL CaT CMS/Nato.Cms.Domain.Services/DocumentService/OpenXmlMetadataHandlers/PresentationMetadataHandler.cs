using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.DocumentService.Exceptions.OpenXml;
using Nato.Cms.Domain.Services.DocumentService.Extensions.OpenXml;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers
{
    /// <summary>
    /// Handler for updating metadata in a Presentation document.
    /// </summary>
    internal class PresentationMetadataHandler : OpenXmlPackageMetadataHandler
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PresentationMetadataHandler"/> class.
        /// </summary>
        /// <param name="stream">Steam containing a presentation.</param>
        /// <param name="file">SharePoint <see cref="File"/> associated with the presentation.</param>
        public PresentationMetadataHandler(Stream stream, File file)
            : base(stream, file)
        {
            PresentationDocument = PresentationDocument.Open(stream, true);
        }

        /// <summary>
        /// Gets the OpenXML presentation containing the metadata to update.
        /// </summary>
        public PresentationDocument PresentationDocument { get; }

        /// <summary>
        /// Gets or sets the title of the presentation.
        /// </summary>
        public override string Title
        {
            get
            {
                var title = default(string);

                try
                {
                    // Try to get the value from the textbox in the presentation.
                    var titleSlide = PresentationDocument.GetSlideByName("Title Slide");
                    title = titleSlide.GetShapeByName("Document Title").TextBody.Descendants<Run>().FirstOrDefault()?.Text.Text;
                }
                catch (OpenXmlElementNotFoundException)
                {
                    // Couldn't find the text box in the presentation, use SharePoint server property instead.
                    title = PresentationDocument.PackageProperties.Title;
                }

                return title;
            }

            set
            {
                // Store value in text boxes in the presentation and in SharePoint metadata.
                PresentationDocument.SetValueOfShapesByName("Document Title", value);
                PresentationDocument.PackageProperties.Title = value;
            }
        }

        /// <summary>
        /// Gets or sets the Document Number of the presentation.
        /// </summary>
        public string DocumentNumber
        {
            get
            {
                var documentNumber = default(string);

                try
                {
                    // Try to get the value from the textbox in the presentation.
                    var slideMaster = PresentationDocument.GetSingleSlideMaster();
                    documentNumber = slideMaster.GetShapeByName("Document Number").TextBody.Descendants<Run>().FirstOrDefault()?.Text.Text;
                }
                catch (OpenXmlElementNotFoundException)
                {
                    // Couldn't find the text box in the presentation, use SharePoint server property instead.
                    documentNumber = ServerProperties["DocumentNumber"];
                }

                return documentNumber;
            }

            set
            {
                // Store value in text boxes in the presentation and in SharePoint metadata.
                PresentationDocument.SetValueOfShapesByName("Document Number", value);
                ServerProperties["DocumentNumber"] = value;
            }
        }

        /// <summary>
        /// Gets or sets the Document Date of the presentation.
        /// </summary>
        public override DateTime DocumentDate
        {
            get
            {
                var documentDate = default(DateTime);

                try
                {
                    // Try to get the value from the textbox in the presentation.
                    var slideMaster = PresentationDocument.GetSingleSlideMaster();
                    var documentDateString = slideMaster.GetShapeByName("Document Date").TextBody.Descendants<Run>().FirstOrDefault()?.Text.Text;
                    documentDate = DateTime.Parse(documentDateString);
                }
                catch (OpenXmlElementNotFoundException)
                {
                    // Couldn't find the text box in the presentation, use SharePoint server property instead.
                    documentDate = base.DocumentDate;
                }

                return documentDate;
            }

            set
            {
                PresentationDocument.SetValueOfShapesByName("Document Date", value.ToString("d"));
                ServerProperties["DocumentDate"] = value.ToString("s") + "Z";
            }
        }

        /// <summary>
        /// Gets <see cref="PresentationDocument"/> as a <see cref="OpenXmlPackage"/>.
        /// </summary>
        protected override OpenXmlPackage OpenXmlPackage => PresentationDocument;

        /// <summary>
        /// Gets the <see cref="CustomXmlPart"/>s associated with the presentation.
        /// </summary>
        protected override IEnumerable<CustomXmlPart> PackageCustomXmlParts
            => PresentationDocument.PresentationPart.CustomXmlParts;
    }
}