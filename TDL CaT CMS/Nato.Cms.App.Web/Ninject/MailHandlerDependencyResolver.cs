using System.Web.Configuration;
using Nato.Cms.Common.Mail;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolves dependencies for <see cref="IMailHandler"/>.
    /// </summary>
    public class MailHandlerDependencyResolver : NinjectModule
    {
        /// <summary>
        /// Sets up the binding between the interfaces and the concrete implementations.
        /// </summary>
        public override void Load()
        {
            Bind<IMailHandler>()
                .To<SmtpMailHandler>()
                .WithConstructorArgument("smtpHost", WebConfigurationManager.AppSettings["SmtpHost"])
                .WithConstructorArgument("noReplyAddress", WebConfigurationManager.AppSettings["NoReplyAddress"]);
        }
    }
}
