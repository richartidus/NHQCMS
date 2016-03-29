using System;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Responsible for logging a password reset.
    /// </summary>
    public class PasswordReset : DataStoreEntityBase
    {
        /// <summary>
        /// Minimum length for the random key.
        /// </summary>
        private const int MinumumLengthForKey = 32;

        /// <summary>
        /// Initializes a new instance of the <see cref="PasswordReset"/> class.
        /// </summary>
        /// <param name="key">Part of the URL that will make the URL unique.</param>
        /// <param name="dateTime">Time that the password reset was made.</param>
        /// <param name="user">The user to reset the password for.</param>
        public PasswordReset(string key, DateTime dateTime, User user)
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

            if (user == null)
            {
                throw new ArgumentException("User cannot be null");
            }

            Key = key;
            DateTime = dateTime;
            User = user;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PasswordReset"/> class.
        /// </summary>
        protected PasswordReset()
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

        /// <summary>
        /// Gets the User requesting the password reset.
        /// </summary>
        public virtual User User { get; private set; }
    }
}
