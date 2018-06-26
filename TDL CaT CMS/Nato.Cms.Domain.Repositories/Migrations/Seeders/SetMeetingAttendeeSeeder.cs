using System.Data.Entity;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Seeder for converting meeting data into <see cref="MeetingAttendee"/>s.
    /// </summary>
    internal class SetMeetingAttendeeSeeder : BaseSeeder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SetMeetingAttendeeSeeder"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        public SetMeetingAttendeeSeeder(DbContext dbContext)
            : base(dbContext)
        {
        }

        /// <summary>
        /// Perform the seed actions of the seeder.
        /// </summary>
        public override void Seed()
        {
            if (DbContext.Set<MeetingAttendee>().Any() == false)
            {
                var meetings = DbContext
                    .Set<Meeting>()
                    .ToList();

                foreach (var meeting in meetings)
                {
                    var newMeetingAttendees = meeting
                        .AttendeesOld
                        .Select(user => new MeetingAttendee()
                        {
                            User = user,
                            Meeting = meeting
                        });

                    DbContext.Set<MeetingAttendee>().AddRange(newMeetingAttendees);
                }

                DbContext.SaveChanges();
            }
        }
    }
}
