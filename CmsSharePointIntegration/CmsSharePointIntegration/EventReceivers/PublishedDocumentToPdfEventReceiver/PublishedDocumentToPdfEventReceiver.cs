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
    /// List Item Events
    /// </summary>
    public class PublishedDocumentToPdfEventReceiver : SPItemEventReceiver
    {
        /// <summary>
        /// An item was added.
        /// </summary>
        public override void ItemAdded(SPItemEventProperties properties)
        {
            base.ItemAdded(properties);

            var itemFile = properties.ListItem.File;
            if(SpFileDocumentConverter.ValidateSharePointFile(itemFile)){
                var userToken = properties.OriginatingUserToken;
                var fileConverter = new SpFileDocumentConverter(itemFile, properties.OriginatingUserToken);

                var pdfStream = fileConverter.ConvertToPdf();
            }
        }

        
    }
}