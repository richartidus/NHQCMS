using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Logging
{
    /// <summary>
    /// Levels of severity a log entry can have.
    /// </summary>
    public enum LogType
    {
        Off = 0,

        Fatal = 1,

        Error = 2,

        Warn = 3,

        Info = 4,

        Debug = 5,

        Trace = 6
    }
}
