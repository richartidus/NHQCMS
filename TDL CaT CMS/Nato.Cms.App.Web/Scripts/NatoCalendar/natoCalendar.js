'use strict';
(function ($) {
    $.fn.NatoCalendar = function (options) {
        /// <summary>Initialize the calendar module.</summary>

        /// <field name="calendar" type="Object">The calendar object showing events.</field>
        var calendar = $(this);

        /// <field name="filterGroupIds" type="Array">Group ID's to filter events by on the calenar.</field>
        var filterGroupIds = [];

        var showEvent = function (event) {
            /// <summary>Handler for when an event is about to be shown on the calendar.</summary>
            /// <param name="event" type="Object">Calendar event about to be displayed.</param>
            /// <remarks>Hides events that should be filtered by returning false.</remarks>

            if (event.groupId == null) {
                return true;
            }
            else {
                for (var i = 0; i < filterGroupIds.length; ++i) {
                    if (filterGroupIds[i] === event.groupId) {
                        return true;
                    }
                }
                return false;
            }
        }

        /// <field name="calendarOptions" type="Object">The options being provided to the calendar.</field>
        var calendarOptions = {
            events: options.eventsUrl,
            eventRender: function (event, element, view) {
                return showEvent(event);
            },
            loading: function (isLoading, view) {
                inputHelpers.setElementProcessing($('#processing'), isLoading);
            },
            eventLimit: true,
            eventClick: function (event) {
                options.eventClickCallback(event.id, event.eventScope);
            },
            timeFormat: 'H:mm',
            defaultView: 'month',
            customButtons: {
                todayBtn: {
                    text: 'Today',
                    click: function () {
                        calendar.fullCalendar('today');
                    }
                },
                yearBtn: {
                    text: 'Year',
                    click: function () {
                        calendar.fullCalendar('changeView', 'listYear');
                        addActiveButton(this);
                    }
                },
                dayBtn: {
                    text: 'Day',
                    click: function () {
                        calendar.fullCalendar('changeView', 'agendaDay');
                        addActiveButton(this);
                    }
                },
                weekBtn: {
                    text: 'Week',
                    click: function () {
                        calendar.fullCalendar('changeView', 'agendaWeek');
                        addActiveButton(this);
                    }
                },
                monthBtn: {
                    text: 'Month',
                    click: function () {
                        calendar.fullCalendar('changeView', 'month');
                        addActiveButton(this);
                    }
                }
            },
            header: {
                left: 'prev,todayBtn,next createEventBtn',
                center: 'title',
                right: 'dayBtn,weekBtn,monthBtn,yearBtn'
            }
        };

        if (options.isNato === 'True') {
            calendarOptions.customButtons.createEventBtn = {
                text: 'New Event',
                click: function () {
                    options.newEventClickCallback();
                }
            }
        }

        calendar.fullCalendar(calendarOptions);

        calendar.update = function () {
            /// <summary>Update the calendar, by re-fetching the events.</summary>

            calendar.fullCalendar('refetchEvents');
        };

        calendar.setFilterGroupIds = function (groupIds) {
            /// <summary>Sets the Group IDs to show on the calendar.</summary>
            /// <param name="groupIds" type="Object">List of group IDs to show.</param>

            filterGroupIds = groupIds;
            calendar.fullCalendar('rerenderEvents');
        }

        function addActiveButton(button) {
            /// <summary>Make a button active.</summary>
            /// <param name="button" type="Object">Button to make active.</param>

            $('#calendar button').removeClass('fc-state-active');
            $(button).addClass('fc-state-active');
        }

        return calendar;
    }
})(jQuery);


