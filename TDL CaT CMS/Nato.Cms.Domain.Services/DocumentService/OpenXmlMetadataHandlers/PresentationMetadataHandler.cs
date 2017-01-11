using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.DocumentService.Exceptions.OpenXml;
using Nato.Cms.Domain.Services.DocumentService.Extensions.OpenXml;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Adapters;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers
{
    /// <summary>
    /// Handler for updating metadata in a Presentation document.
    /// </summary>
    internal class PresentationMetadataHandler : OpenXmlPackageMetadataHandler<PresentationDocument>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PresentationMetadataHandler"/> class.
        /// </summary>
        /// <param name="stream">Steam containing a presentation.</param>
        /// <param name="file">SharePoint <see cref="File"/> associated with the presentation.</param>
        public PresentationMetadataHandler(IOpenXmlMetadataAdapter<PresentationDocument> metadataAdapter)
            : base(metadataAdapter)
        {
        }

        /// <summary>
        /// Gets the OpenXML presentation containing the metadata to update.
        /// </summary>
        public PresentationDocument PresentationDocument { get; }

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
                    documentNumber = MetadataAdapter.GetServerProperty("DocumentNumber");
                }

                return documentNumber;
            }

            set
            {
                // Store value in text boxes in the presentation and in SharePoint metadata.
                PresentationDocument.SetValueOfShapesByName("Document Number", value);
                MetadataAdapter.SetServerProperty("DocumentNumber", value);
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
                MetadataAdapter.SetServerProperty("DocumentDate", value.ToString("s") + "Z");
            }
        }
    }
}