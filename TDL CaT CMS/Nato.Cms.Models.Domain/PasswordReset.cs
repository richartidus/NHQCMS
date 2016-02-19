using System;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Responsible for logging a password reset.
    /// </summary>
    public class PasswordReset : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PasswordReset"/> class.
        /// </summary>
        /// <param name="key">Part of the URL that will make the URL unique.</param>
        /// <param name="dateTime">Time that the password reset was made.</param>
        public PasswordReset(string key, DateTime dateTime)
        {
            Key = key;
            DateTime = dateTime;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PasswordReset"/> class.
        /// </summary>
        internal PasswordReset()
        {
        }

        /// <summary>
        /// Gets part of the URL that will make the URL unique.
        /// </summary>
        public string Key { get; private set; }

        /// <summary>
        /// Gets time that the password reset was made.
        /// </summary>
        public DateTime DateTime { get; private set; }
    }
}
