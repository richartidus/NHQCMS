namespace Nato.Cms.App.Web.Services
{
    public interface IFormsAuthenticationService
    {
        void SignOut();

        void RedirectToLoginPage();
    }
}
