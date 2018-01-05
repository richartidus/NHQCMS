using System;
using System.Net.Mail;

namespace Nato.Cms.Common.Mail
{
    /// <summary>
    /// Interface that email handlers must implement.
    /// </summary>
    public interface IMailHandler : IDisposable
    {
        /// <summary>
        /// Sends a mail message to its recipients.
        /// </summary>
        /// <param name="message">The message to send to the recipients.</param>
        void SendMessage(MailMessage message);

        /// <summary>
        /// Gets a new, empty MailMessage with the from address set to a system address and the to address set to the passed address.
        /// </summary>
        /// <param name="recipient">The address the message will be send to.</param>
        /// <param name="secondaryRecipient">The secondary address to send the message to (if any).</param>
        /// <returns>Empty MailMessage with 'From' set to the no-reply address and 'To' set to recipient.</returns>
        MailMessage NewMailMessageFromSystem(string recipient, string secondaryRecipient = null);
    }
}
