using System;

namespace Nato.Cms.Logging
{
    /// <summary>
    /// Extension methods for <see cref="LogType"/>.
    /// </summary>
    public static class LogTypeExtensions
    {
        /// <summary>
        /// Converts an <see cref="LogType"/> to a string value for the level.
        /// </summary>
        /// <param name="value">Enum to convert.</param>
        /// <returns>The string value for the level.</returns>
        public static string ToLevel(this LogType value)
        {
            var level = string.Empty;

            switch (value)
            {
                case LogType.Fatal:
                    level = "Fatal";
                    break;
                case LogType.Error:
                    level = "Error";
                    break;
                case LogType.Warn:
                    level = "Warn";
                    break;
                case LogType.Info:
                    level = "Info";
                    break;
                case LogType.Debug:
                    level = "Debug";
                    break;
                case LogType.Trace:
                    level = "Trace";
                    break;
                default:
                    throw new NotImplementedException($"LogType {value} has not been implemented.");
            }

            return level;
        }
    }
}
