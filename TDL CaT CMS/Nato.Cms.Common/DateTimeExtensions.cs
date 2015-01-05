using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Common
{
    /// <summary>
    /// Extension methods for DateTime type
    /// </summary>
    public static class DateTimeExtensions
    {
        /// <summary>
        /// Changes the kind to UTC
        /// </summary>
        /// <param name="dateTime">Date time to change kind of</param>
        /// <returns>Modifed date time</returns>
        public static DateTime ChangeKindToUTC(this DateTime dateTime)
        {
            return DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
        }

    }
}
