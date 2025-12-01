using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Builders;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.CamlQueries;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Exceptions;
using Nato.Cms.SharePoint;
using System;
using System.Collections.Generic;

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
        /// Event builder to construct new <see cref="SharePointCalendarEvent"/> entities.
        /// </summary>
        private readonly SharePointCalendarEventBuilder _eventBuilder;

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

            _eventBuilder = new SharePointCalendarEventBuilder(unitOfWork);
            _sharePointWebService = sharePointWebService;
            _unitOfwork = unitOfWork;

            //CreateCalendar();
        }

        /// <summary>
        /// Create a calendar event, using the data structure provided.
        /// </summary>
        /// <param name="calendarEvent">Calendar event structure.</param>
        public void CreateEvent(ICalendarEvent calendarEvent)
        {
            //var list = GetCalendarSharePointList();
            //var listCreationInformation = new ListItemCreationInformation() { };
            //var listItem = list.AddItem(listCreationInformation);

            //ModifyCalendarEventListItem(listItem, calendarEvent);

            //_sharePointWebService.UpdateListItem(listItem);
        }

        /// <summary>
        /// Update the event provided.
        /// </summary>
        /// <param name="calendarEvent">The calendar event to update.</param>
        public void UpdateEvent(ICalendarEvent calendarEvent)
        {
            //var list = GetCalendarSharePointList();
            //var listItem = GetListItemById(list, calendarEvent.Id);

            //ModifyCalendarEventListItem(listItem, calendarEvent);

            //_sharePointWebService.UpdateListItem(listItem);
        }

        /// <summary>
        /// Delete the <see cref="ICalendarEvent"/> provided.
        /// </summary>
        /// <param name="calendarEvent">The calendar event to delete.</param>
        public void DeleteEvent(ICalendarEvent calendarEvent)
        {
            //var list = GetCalendarSharePointList();
            //var listItem = GetListItemById(list, calendarEvent.Id);

            //_sharePointWebService.DeleteListItem(listItem);
        }

        /// <summary>
        /// Retrieve the <see cref="ICalendarEvent"/> contained within the SharePoint.
        /// </summary>
        /// <param name="fromDate">The date from which to query the events.</param>
        /// <param name="toDate">The date to which to query the events.</param>
        /// <param name="isNatoStaff">Whether the user is NATO staff.</param>
        /// <returns>The <see cref="ICalendarEvent"/>s contained within the SharePoint.</returns>
        public IEnumerable<ICalendarEvent> GetEvents(DateTime fromDate, DateTime toDate, bool isNatoStaff)
        {
            var events = new List<ICalendarEvent>();
            //var list = GetCalendarSharePointList();

            var camlQueryString = string.Format(
                CalendarCamlQuery.GetEvents,
                fromDate.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                toDate.ToString("yyyy-MM-ddTHH:mm:ssZ"));

            var camlQuery = new CamlQuery() { ViewXml = camlQueryString };
            //var listItems = _sharePointWebService.GetListItemsInList(list, camlQuery);

            //foreach (var item in listItems)
            //{
            //    var sharePointEvent = _eventBuilder.WithListItem(item).Build();
            //    if (isNatoStaff || sharePointEvent.IsNatoEvent() == false)
            //    {
            //        events.Add(sharePointEvent);
            //    }
            //}

            return events;
        }

        /// <summary>
        /// Retrieve a <see cref="ICalendarEvent"/> from the SharePoint via it's <see cref="ICalendarEvent.Id"/> property.
        /// </summary>
        /// <param name="id">Id of the event to retrieve with.</param>
        /// <param name="isNatoStaff">Whether the user is NATO staff.</param>
        /// <returns>Calendar event retrieved.</returns>
        public ICalendarEvent GetEvent(int id, bool isNatoStaff)
        {
            var list = GetCalendarSharePointList();
            var listItem = GetListItemById(list, id);
            var calendarEvent = _eventBuilder.WithListItem(listItem).Build();

            if (isNatoStaff == false && calendarEvent.IsNatoEvent())
            {
                throw new CalendarAccessDeniedException("User is not of a NATO status.");
            }

            return calendarEvent;
        }

        /// <summary>
        /// Modify the list item provided with properties for a <see cref="ICalendarEvent"/>.
        /// </summary>
        /// <param name="listItem">List item containing calendar event properties.</param>
        /// <param name="calendarEvent">Calendar event to update list item with.</param>
        private void ModifyCalendarEventListItem(ListItem listItem, ICalendarEvent calendarEvent)
        {
            listItem["Title"] = calendarEvent.Title;
            listItem["Location"] = calendarEvent.Location;
            listItem["EventDate"] = new DateTimeOffset(calendarEvent.StartTime.DateTime, new TimeSpan(0)).UtcDateTime;
            listItem["EndDate"] = new DateTimeOffset(calendarEvent.EndTime.DateTime, new TimeSpan(0)).UtcDateTime;
            listItem["Category"] = calendarEvent.EventType.ToString();
            listItem["Description"] = calendarEvent.Description;
            listItem["fAllDayEvent"] = calendarEvent.IsAllDay;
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

        /// <summary>
        /// Retrieve an item within a list by <see cref="ListItem.Id"/>.
        /// </summary>
        /// <param name="list">List to retrieve <see cref="ListItem"/> from.</param>
        /// <param name="id">Id of the <see cref="ListItem"/> to retrieve.</param>
        /// <returns>Requested <see cref="ListItem"/>.</returns>
        /// <exception cref="CalendarEventNotFoundException">Thrown if the list item could not be found.</exception>
        private ListItem GetListItemById(List list, int id)
        {
            var listItem = default(ListItem);
            try
            {
                listItem = _sharePointWebService.GetListItemById(list, id);
            }
            catch (ServerException exception)
            {
                if (exception.ServerErrorCode == SharePointErrorCode.ItemNotFound)
                {
                    throw new CalendarEventNotFoundException("Calendar Event could not be found.", exception);
                }

                throw;
            }

            return listItem;
        }

        /// <summary>
        /// Gets the SharePoint calendar <see cref="List"/>.
        /// </summary>
        /// <returns>SharePoint calendar <see cref="List"/>.</returns>
        private List GetCalendarSharePointList()
        {
            var rootWeb = _sharePointWebService.GetRootWeb();

            return _sharePointWebService.GetListByName(rootWeb, ListName);
        }
    }
}
