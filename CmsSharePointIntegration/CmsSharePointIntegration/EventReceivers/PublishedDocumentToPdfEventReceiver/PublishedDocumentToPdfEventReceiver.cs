using System;
using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;
using Microsoft.Office.Word.Server.Conversions;
using System.IO;
using SharePointTemplates.Services;

namespace SharePointTemplates.PublishedDocumentToPdfEventReceiver
{
    /// <summary>
    /// Event handler that converts supported files to a PDF when uploaded to a Published Revisions library.
    /// </summary>
    public class PublishedDocumentToPdfEventReceiver : SPItemEventReceiver
    {
        /// <summary>
        /// Called when an item has been added to a Published Revisions library.
        /// </summary>
        public override void ItemAdded(SPItemEventProperties properties)
        {
            base.ItemAdded(properties);
            
            var itemFile = properties.ListItem.File;
            if (SpFileDocumentConverter.CanConvertFile(itemFile))
            {
                var userToken = properties.OriginatingUserToken;
                var fileConverter = new SpFileDocumentConverter(itemFile, properties.OriginatingUserToken);

                var pdfStream = fileConverter.ConvertToPdf();
                var pdfUrl = fileConverter.GenerateUrlForPdf();

                properties.List.RootFolder.Files.Add(pdfUrl, pdfStream);
                properties.ListItem.Delete();
            }
        }
    }
}