namespace Nato.Cms.App.Web.Users.AspNet
{
    public interface IUserProfile
    {
        string FirstName { get; set; }
        string LastName { get; set; }
        string CompanyName { get; set; }
        string JobTitle { get; set; }
        string PhoneNumber { get; set; }

        void Save();
    }
}
