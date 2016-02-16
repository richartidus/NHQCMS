namespace Nato.Cms.Domain.Services.UrlService
{
    public interface IUrlService
    {
        string GetAbsoluteUrl(string controller, string action, object routeValues = null);
    }
}
