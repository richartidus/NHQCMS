'use strict';
(function ($) {
    $.fn.NatoCalendar = function (options) {
        /// <summary>Initialize the calendar module.</summary>

        /// <field name="calendar" type="Object">The calendar object showing events.</field>
        var calendar = $(this);

        /// <field name="calendarOptions" type="Object">The options being provided to the calendar.</field>
        var calendarOptions = {
            events: options.eventsUrl,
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

        function addActiveButton(button) {
            /// <summary>Make a button active.</summary>
            /// <param name="button" type="Object">Button to make active.</param>

            $('#calendar button').removeClass('fc-state-active');
            $(button).addClass('fc-state-active');
        }

        return calendar;
    }
})(jQuery);


