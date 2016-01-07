using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Domain.Repositories.Constants
{
    /// <summary>
    /// Constants for the Meeting Management
    /// </summary>
    public class MeetingManagementConstants
    {
        /// <summary>
        /// Maximum length for the Sections, Agenda Items and Actions
        /// </summary>
        private const int MaximumLength = 256;

        /// <summary>
        /// Gets the maximum length for the Sections, Agenda Items and Actions
        /// </summary>
        public int GetMaximumLength { get { return MaximumLength; } }
    }
}
