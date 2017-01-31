using System;
using Microsoft.SharePoint.Client;
using Nato.Cms.SharePoint;

namespace Nato.Cms.App.Web.Models.SharePointDiagnostics
{
    public class ContentTypeContainer
    {
        public SharePointType ContentTypeType { get; set; }

        public Guid WebId { get; set; }

        public Guid ListId { get; set; }

        public ContentType ContentType { get; set; }
    }
}