using System;
using Microsoft.SharePoint.Client;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;
using CmsUser = Nato.Cms.Domain.Models.User;

namespace Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Builders
{
    /// <summary>
    /// Builder for constructing a <see cref="SharePointCalendarEvent"/> from a SharePoint <see cref="ListItem"/>
    /// </summary>
    public class SharePointCalendarEventBuilder
    {
        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private UnitOfWork _unitOfWork;

        /// <summary>
        /// List item to construct the event with.
        /// </summary>
        private ListItem _listItem;

        /// <summary>
        /// Initializes a new instance of the <see cref="SharePointCalendarEventBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work for interaction with the database.</param>
        public SharePointCalendarEventBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Unit of Work cannot be null.");
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Set the <see cref="ListItem"/> to construct the model with.
        /// </summary>
        /// <param name="listItem"><see cref="ListItem"/> to construct the model with.</param>
        /// <returns>Instance of the builder, with the <see cref="ListItem"/> set.</returns>
        public SharePointCalendarEventBuilder WithListItem(ListItem listItem)
        {
            _listItem = listItem;
            return this;
        }

        /// <summary>
        /// Construct the model.
        /// </summary>
        /// <returns>Constructed model.</returns>
        public SharePointCalendarEvent Build()
        {
            Validate();
            var userLookupValue = _listItem["Author"] as FieldUserValue;
            var user = _unitOfWork.GetRepository<CmsUser>().GetByUsername(userLookupValue.LookupValue)
                ?? _unitOfWork.GetRepository<CmsUser>().GetByUsernameWithArchived(userLookupValue.LookupValue);
            var eventType = (CalendarEventType)Enum.Parse(typeof(CalendarEventType), _listItem["Category"]?.ToString(), true);
            bool isAllday;
            bool.TryParse(_listItem["fAllDayEvent"]?.ToString(), out isAllday);
            var sharePointEvent = new SharePointCalendarEvent(user, eventType)
            {
                Description = _listItem["Description"]?.ToString(),
                EndTime = DateTimeOffset.Parse(_listItem["EndDate"]?.ToString()),
                StartTime = DateTimeOffset.Parse(_listItem["EventDate"]?.ToString()),
                Location = _listItem["Location"]?.ToString(),
                IsAllDay = isAllday,
                Title = _listItem["Title"]?.ToString(),
                Id = _listItem.Id
            };

            return sharePointEvent;
        }

        /// <summary>
        /// Valdiate that the builder is in a state to construct the model.
        /// </summary>
        /// <exception cref="BuilderException">Exception thrown when builder is in an incorrect</exception>
        private void Validate()
        {
            if (_listItem == null)
            {
                throw new BuilderException($"{nameof(WithListItem)} not called. List Item is null.", nameof(WithListItem));
            }
        }
    }
}
