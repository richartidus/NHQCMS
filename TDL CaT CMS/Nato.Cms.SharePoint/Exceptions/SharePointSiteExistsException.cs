using System;

namespace Nato.Cms.SharePoint.Exceptions
{
    /// <summary>
    /// Exception thrown when a SharePoint site already exists.
    /// </summary>
    public class SharePointSiteExistsException : Exception
    {
        public SharePointSiteExistsException(string message)
            : base(message)
        {
        }
    }
}
