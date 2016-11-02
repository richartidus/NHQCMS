using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;
using Nato.Cms.SharePoint;
using Nato.Cms.SharePoint.Extensions;
using CmsUser = Nato.Cms.Domain.Models.User;

namespace Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Handlers
{
    /// <summary>
    /// Service for dealing with SharePoint calendars.
    /// </summary>
    public class SharePointCalendarHandler : ICalendarHandler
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
        /// Unit of work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfwork;

        /// <summary>
        /// Initializes a new instance of the <see cref="SharePointCalendarHandler"/> class.
        /// </summary>
        /// <param name="sharePointWebService">The service for interacting with SharePoint webs.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public SharePointCalendarHandler(ISharePointWebService sharePointWebService, UnitOfWork unitOfWork)
        {
            if (sharePointWebService == null)
            {
                throw new ArgumentNullException(nameof(sharePointWebService), "SharePoint Web Service cannot be null.");
            }

            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Unit of Work cannot be null.");
            }

            _sharePointWebService = sharePointWebService;
            _unitOfwork = unitOfWork;

            CreateCalendar();
        }

        /// <summary>
        /// Create a calendar event, using the data structure provided.
        /// </summary>
        /// <param name="calendarEvent">Calendar event structure.</param>
        /// <exception cref="ModelInvalidException">Thrown if the model provided is invalid.</exception>
        public void CreateEvent(ICalendarEvent calendarEvent)
        {
            var rootWeb = _sharePointWebService.GetRootWeb();
            var list = _sharePointWebService.GetListByName(rootWeb, ListName);
            var listCreationInformation = new ListItemCreationInformation() { };
            var listItem = list.AddItem(listCreationInformation);

            listItem["Title"] = calendarEvent.Title;
            listItem["Location"] = calendarEvent.Location;
            listItem["EventDate"] = calendarEvent.StartTime.DateTime;
            listItem["EndDate"] = calendarEvent.EndTime.DateTime;
            listItem["Category"] = calendarEvent.EventType.ToString();
            listItem["Description"] = calendarEvent.Description;

            _sharePointWebService.AddListItem(listItem);
        }

        /// <summary>
        /// Retrieve the <see cref="ICalendarEvent"/> contained within the SharePoint.
        /// </summary>
        /// <returns>The <see cref="ICalendarEvent"/>s contained within the SharePoint.</returns>
        public IEnumerable<ICalendarEvent> GetEvents()
        {
            var events = new List<ICalendarEvent>();
            var builder = new SharePointCalendarEventBuilder(_unitOfwork);
            var rootWeb = _sharePointWebService.GetRootWeb();
            var list = _sharePointWebService.GetListByName(rootWeb, ListName);
            var listItems = _sharePointWebService.GetListItemsInList(list, new CamlQuery());

            foreach (var item in listItems)
            {
                var sharePointEvent = builder.WithListItem(item).Build();
                events.Add(sharePointEvent);
            }

            return events;
        }

        /// <summary>
        /// Create a SharePoint Calendar.
        /// </summary>
        private void CreateCalendar()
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
