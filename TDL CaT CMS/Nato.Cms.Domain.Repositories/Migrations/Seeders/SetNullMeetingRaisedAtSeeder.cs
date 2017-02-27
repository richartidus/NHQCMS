using System.Data.Entity;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Seeder that updates <see cref="BaseAgendaItemElement{T}"/> which have a null
    /// <see cref="BaseAgendaItemElement{T}.MeetingRaisedAt"/>.
    /// </summary>
    /// <typeparam name="T">Type of <see cref="BaseAgendaItemElement{T}"/> to seed.</typeparam>
    internal class SetNullMeetingRaisedAtSeeder<T> : ISeeder
        where T : BaseAgendaItemElement<T>
    {
        /// <summary>
        /// Context to seed.
        /// </summary>
        private readonly DbContext _dbContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="SetNullMeetingRaisedAtSeeder{T}"/> class.
        /// </summary>
        /// <param name="dbContext">Context to seed.</param>
        public SetNullMeetingRaisedAtSeeder(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Perform the seed actions of the seeder.
        /// </summary>
        public void Seed()
        {
            // Find elements with a null MeetingRaisedAt property.
            var elementsWithNullMeetingRaisedAt = _dbContext
                .Set<T>()
                .Where(baseAction => baseAction.MeetingRaisedAt == null)
                .ToList();

            // Find and set the MeetingRaised at property for each unset element.
            foreach (var elementWithNullMeetingRaisedAt in elementsWithNullMeetingRaisedAt)
            {
                elementWithNullMeetingRaisedAt.MeetingRaisedAt = GetMeetingRaisedAt(elementWithNullMeetingRaisedAt);
            }

            // Commit the changes to the database.
            _dbContext.SaveChanges();
        }

        /// <summary>
        /// Gets or sets the <see cref="Meeting"/> the item was originally raised at.
        /// </summary>
        /// <param name="baseAgendaItemElement">Element to find the meeting raised at for.</param>
        /// <returns><see cref="Meeting"/> originally raised at.</returns>
        private static Meeting GetMeetingRaisedAt(T baseAgendaItemElement)
        {
            var meetingRaisedAt = baseAgendaItemElement.Meeting;

            if (baseAgendaItemElement.CarriedOverFrom != null)
            {
                meetingRaisedAt = GetMeetingRaisedAt(baseAgendaItemElement.CarriedOverFrom);
            }

            return meetingRaisedAt;
        }
    }
}
