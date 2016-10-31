using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models;
using Nato.Cms.SharePoint;
using CmsUser = Nato.Cms.Domain.Models.User;

namespace Nato.Cms.Domain.Services.SharePointServices.CalendarServices
{
    /// <summary>
    /// Service for dealing with SharePoint calendars.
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
            CreateCalendar();
        }

        /// <summary>
        /// Retrieve the <see cref="Meeting"/> events for a <see cref="CmsUser"/>.
        /// </summary>
        /// <param name="user">User to retrieve <see cref="MeetingCalendarEvent"/> for.</param>
        /// <returns>Meeting Calendar Events for the provided <see cref="CmsUser"/>.</returns>
        public IEnumerable<MeetingCalendarEvent> GetMeetingEvents(CmsUser user)
        {
            var groups = user.GetActiveGroups();
            var meetings = groups.SelectMany(group => group.Meetings
                    .Select(meeting => new MeetingCalendarEvent(meeting)));

            return meetings;
        }

        /// <summary>
        /// Create a calendar event, using the data structure provided.
        /// </summary>
        /// <param name="calendarEvent">Calendar event structure.</param>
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
