using System;

﻿namespace Nato.Cms.Domain.Workflows.AccessRequests.Exceptions
{
    /// <summary>
    /// Exception thrown when an account is not the correct status for the action being performed.
    /// </summary>
    public class InvalidAccountStatusException : Exception
    {
        /// <summary>
        /// Exception thrown when an account is not the correct status for the action being performed.
        /// </summary>
        public InvalidAccountStatusException(string message)
            : base(message)
        {
        }
    }
}
