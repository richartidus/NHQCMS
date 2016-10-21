using System;
using Microsoft.SharePoint.Client;
using Nato.Cms.SharePoint;

namespace Nato.Cms.Domain.Services.SharePointServices
{
    /// <summary>
    /// Th
    /// </summary>
    public class SharePointCalendarService : ISharePointCalendarService
    {
        /// <summary>
        /// Service for interacting with SharePoint webs.
        /// </summary>
        private readonly ISharePointWebService _sharePointWebService;

        /// <summary>
        /// Initializes a new instance of the <see cref="SharePointCalendarService"/> class.
        /// </summary>
        /// <param name="sharePointWebService">The service for interacting with SharePoint webs.</param>
        public SharePointCalendarService(ISharePointWebService sharePointWebService)
        {
            if (sharePointWebService == null)
            {
                throw new ArgumentNullException(nameof(sharePointWebService), "SharePoint Web Service cannot be null.");
            }

            _sharePointWebService = sharePointWebService;
        }

        /// <summary>
        /// Create a SharePoint Calendar.
        /// </summary>
        public void CreateCalendar()
        {
            const string listName = "Calendar";
            const string calendarListFeatureId = "00bfea71-ec85-4903-972d-ebe475780106";
            const int calendarListTemplateType = 106;

            var listCreationInformation = new ListCreationInformation
            {
                Title = listName,
                Url = SharePointHelper.GetUrlOfString(listName),
                TemplateFeatureId = Guid.Parse(calendarListFeatureId),
                TemplateType = calendarListTemplateType
            };

            var rootWeb = _sharePointWebService.GetRootWeb();
            _sharePointWebService.CreateList(rootWeb, listCreationInformation);
        }
    }
}
