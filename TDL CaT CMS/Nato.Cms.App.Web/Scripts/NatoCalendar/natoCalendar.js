'use strict';
var inputHelpers, Enum;

(function ($) {
    $.fn.NatoCalendar = function (options) {
        /// <summary>Initialize the calendar module.</summary>

        /// <field name="natoLeaveEventFilterId" type="Number">Filter ID to use for NATO leave events (non-group events).</field>
        var natoLeaveEventFilterId = -1;

        /// <field name="natoSickEventFilterId" type="Number">Filter ID to use for NATO sick events (non-group events).</field>
        var natoSickEventFilterId = -2;

        /// <field name="natoTdyEventFilterId" type="Number">Filter ID to use for NATO TDY events (non-group events).</field>
        var natoTdyEventFilterId = -3;

        /// <field name="externalMeetingEventFilterId" type="Number">Filter ID to use for meeting events (external events).</field>
        var externalMeetingEventFilterId = -4;

        /// <field name="externalVisitEventFilterId" type="Number">Filter ID to use for visit events (external events).</field>
        var externalVisitEventFilterId = -5;

        /// <field name="externalConferenceEventFilterId" type="Number">Filter ID to use for conference events (external events).</field>
        var externalConferenceEventFilterId = -6;

        /// <field name="externalExerciseEventFilterId" type="Number">Filter ID to use for exercise events (external events).</field>
        var externalExerciseEventFilterId = -7;

        /// <field name="externalHolidayEventFilterId" type="Number">Filter ID to use for holiday events (external events).</field>
        var externalHolidayEventFilterId = -8;

        /// <field name="calendar" type="Object">The calendar object showing events.</field>
        var calendar = $(this);

        /// <field name="filterIds" type="Array">ID's to filter events by on the calendar.</field>
        var filterIds = [];

        /// <field name="calendarOptions" type="Object">The options being provided to the calendar.</field>
        var calendarOptions = {
            events: options.eventsUrl,
            eventRender: showEvent,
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
            },
            height: 'parent'
        };

        if (options.canCreateEvents === 'True') {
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

        calendar.setFilterIds = function (newFilterIds) {
            /// <summary>Sets the IDs to filter on the calendar.</summary>
            /// <param name="newFilterIds" type="Object">List of filter IDs to show.</param>
            /// <remarks>Positive IDs are treated as Group ID filters. Negative IDs are for non-group event filters.</remarks>

            filterIds = newFilterIds;
            calendar.fullCalendar('rerenderEvents');
        }

        function addActiveButton(button) {
            /// <summary>Make a button active.</summary>
            /// <param name="button" type="Object">Button to make active.</param>

            $('#calendar button').removeClass('fc-state-active');
            $(button).addClass('fc-state-active');
        }

        function showEvent(event) {
            /// <summary>Handler for when an event is about to be shown on the calendar.</summary>
            /// <param name="event" type="Object">Calendar event about to be displayed.</param>
            /// <remarks>Hides events that should be filtered by returning false.</remarks>

            if (event.groupId === null) {
                // Null groupId == NATO Event, check if NATO events are being filtered.
                if (event.eventType === 1 && filterIds.indexOf(natoLeaveEventFilterId) >= 0) {
                    return true;
                } else if (event.eventType === 2 && filterIds.indexOf(natoSickEventFilterId) >= 0) {
                    return true;
                } else if (event.eventType === 3 && filterIds.indexOf(natoTdyEventFilterId) >= 0) {
                    return true;
                } else if (event.eventType === 4 && filterIds.indexOf(externalMeetingEventFilterId) >= 0) {
                    return true;
                } else if (event.eventType === 5 && filterIds.indexOf(externalVisitEventFilterId) >= 0) {
                    return true;
                } else if (event.eventType === 6 && filterIds.indexOf(externalConferenceEventFilterId) >= 0) {
                    return true;
                } else if (event.eventType === 7 && filterIds.indexOf(externalExerciseEventFilterId) >= 0) {
                    return true;
                } else if (event.eventType === 8 && filterIds.indexOf(externalHolidayEventFilterId) >= 0) {
                    return true;
                } else {
                    return false;
                }
            }
            else {
                for (var i = 0; i < filterIds.length; ++i) {
                    if (filterIds[i] === event.groupId) {
                        return true;
                    }
                }
                return false;
            }
        }

        return calendar;
    }
})(jQuery);


