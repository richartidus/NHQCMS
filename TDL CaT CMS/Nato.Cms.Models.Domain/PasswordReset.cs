using System;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Responsible for logging a password reset.
    /// </summary>
    public class PasswordReset : DataStoreEntityBase
    {
        private const int MinumumLengthForKey = 32;

        /// <summary>
        /// Initializes a new instance of the <see cref="PasswordReset"/> class.
        /// </summary>
        /// <param name="key">Part of the URL that will make the URL unique.</param>
        /// <param name="dateTime">Time that the password reset was made.</param>
        public PasswordReset(string key, DateTime dateTime)
        {
            if (string.IsNullOrEmpty(key) ||
                string.IsNullOrWhiteSpace(key))
            {
                throw new ArgumentException("Cannot be null, white space or empty", key);
            }

            if (key.Length < MinumumLengthForKey)
            {
                throw new ArgumentException("Cannot be less than 32 characters", key);
            }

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
