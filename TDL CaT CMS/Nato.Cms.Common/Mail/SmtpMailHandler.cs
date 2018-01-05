using System.Net.Mail;

namespace Nato.Cms.Common.Mail
{
    /// <summary>
    /// Class for working with email messages via SMTP.
    /// </summary>
    public class SmtpMailHandler : IMailHandler
    {
        /// <summary>
        /// The SMTP client to use to communicate with the SMTP server.
        /// </summary>
        private readonly SmtpClient m_client;

        /// <summary>
        /// Email address to use when sending messages as the system.
        /// </summary>
        private readonly string m_noReplyAddress;

        /// <summary>
        /// Creates a new SmtpMailHandler using the passed parameters.
        /// </summary>
        /// <param name="smtpHost">The address of the SMTP server.</param>
        /// <param name="noReplyAddress">The email address to send system messages from.</param>
        public SmtpMailHandler(string smtpHost, string noReplyAddress)
        {
            m_client = new SmtpClient(smtpHost);
            m_noReplyAddress = noReplyAddress;
        }

        /// <summary>
        /// Sends a MailMessage via SMTP.
        /// </summary>
        /// <param name="message">The MailMessage to send.</param>
        public void SendMessage(MailMessage message)
        {
            m_client.Send(message);
        }

        /// <summary>
        /// Gets a new, empty MailMessage with the from address set to the no-reply address and the to address set to the passed address.
        /// </summary>
        /// <param name="recipient">The address the message will be send to.</param>
        /// <param name="secondaryRecipient">The secondary address to send the message to (if any).</param>
        /// <returns>Empty MailMessage with 'From' set to the no-reply address and 'To' set to recipient.</returns>
        public MailMessage NewMailMessageFromSystem(string recipient, string secondaryRecipient = null)
        {
            var mailMessage = new MailMessage(m_noReplyAddress, recipient);

            if (secondaryRecipient != null)
            {
                mailMessage.To.Add(secondaryRecipient);
            }

            return mailMessage;
        }

        /// <summary>
        /// Cleans up client.
        /// </summary>
        public void Dispose()
        {
            m_client?.Dispose();
        }
    }
}
