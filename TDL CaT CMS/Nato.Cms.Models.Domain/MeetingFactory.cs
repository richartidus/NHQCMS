using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Responsible for building a meeting
    /// </summary>
    public class MeetingFactory
    {
        /// <summary>
        /// Creates a meeting using the supplied parameters
        /// </summary>
        /// <param name="existingMeetings">Collection of existing meetings</param>
        /// <returns>New meeting</returns>
        public Meeting Create(IEnumerable<Meeting>existingMeetings)
        {
            throw new NotImplementedException();
        }

    }
}
