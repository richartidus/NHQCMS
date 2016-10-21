using System;
using Microsoft.SharePoint.Client;
using Nato.Cms.SharePoint;

namespace Nato.Cms.Domain.Services.SharePointServices
{
    /// <summary>
    /// Service for dealing
    /// </summary>
    public class SharePointCalendarService : ISharePointCalendarService
    {
        /// <summary>
        /// The name of the calendar <see cref="List"/> within SharePoint.
        /// </summary>
        private const string ListName = "Calendar";

        /// <summary>
        /// The Id of the feature containing the calendar <see cref="List"/> definition.
        /// </summary>
        private const string CalendarListFeatureId = "00bfea71-ec85-4903-972d-ebe475780106";

        /// <summary>
        /// The ID of the calendar list definition template.
        /// </summary>
        private const int CalendarListTemplateType = 106;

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
            var rootWeb = _sharePointWebService.GetRootWeb();
            if (_sharePointWebService.ListExistsInWeb(rootWeb, ListName) == false)
            {
                var listCreationInformation = new ListCreationInformation
                {
                    Title = ListName,
                    Url = SharePointHelper.GetUrlOfString(ListName),
                    TemplateFeatureId = Guid.Parse(CalendarListFeatureId),
                    TemplateType = CalendarListTemplateType
                };
                _sharePointWebService.CreateList(rootWeb, listCreationInformation);
            }
        }
    }
}
