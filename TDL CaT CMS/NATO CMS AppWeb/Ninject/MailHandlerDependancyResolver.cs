using System.Web.Configuration;
using Nato.Cms.Common.Mail;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolves dependencies for the IMailHandler interface.
    /// </summary>
    public class MailHandlerDependancyResolver : NinjectModule
    {
        public override void Load()
        {
            Bind<IMailHandler>()
                .To<SmtpMailHandler>()
                .WithConstructorArgument("smtpHost", WebConfigurationManager.AppSettings["SmtpHost"])
                .WithConstructorArgument("noReplyAddress", WebConfigurationManager.AppSettings["NoReplyAddress"]);
        }
    }
}
