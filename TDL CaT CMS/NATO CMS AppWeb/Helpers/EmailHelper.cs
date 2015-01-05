using System.Net.Mail;
using System.Web.Configuration;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Static functions for working with emails.
    /// </summary>
    public static class EmailHelper
    {
        /// <summary>
        /// The address of the SMTP server to use for sending mail.
        /// </summary>
        public static string SMTP_HOST = WebConfigurationManager.AppSettings["SmtpHost"];
        
        /// <summary>
        /// Email address used when sending emails from the system.
        /// </summary>
        public const string NO_REPLY_ADDRESS = "cms-support@borwell.com";

        /// <summary>
        /// Sends a MailMessage.
        /// </summary>
        /// <param name="message">The MailMessage to send.</param>
        static public void SendMessage(MailMessage message)
        {
            var client = GetSmtpClient();

            client.Send(message);
        }

        /// <summary>
        /// Gets a new, empty MailMessage with the from address set to the systems no-reply address and the to address set to whatever is passed.
        /// </summary>
        /// <param name="recipient">The address the message will be send to.</param>
        /// <returns>MailMessage with 'From' set to the no-reply address and 'To' set to recipient.</returns>
        static public MailMessage NewMailMessageFromSystem(string recipient, string secondaryRecipient = null)
        {
            var mailMessage = new MailMessage(NO_REPLY_ADDRESS, recipient);

            if (secondaryRecipient != null)
            {
                mailMessage.To.Add(secondaryRecipient);
            }

            return mailMessage;
        }

        /// <summary>
        /// Get an SMTP client using the connection parameters in EmailHelper.
        /// </summary>
        /// <returns>SmtpClient.</returns>
        static private SmtpClient GetSmtpClient()
        {
            var client = new SmtpClient(SMTP_HOST);
            
            return client;
        }
    }
}