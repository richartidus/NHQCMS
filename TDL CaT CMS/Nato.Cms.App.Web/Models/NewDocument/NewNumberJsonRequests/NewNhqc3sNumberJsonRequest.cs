namespace Nato.Cms.App.Web.Models.NewDocument.NewNumberJsonRequests
{
    /// <summary>
    /// Contains Json request data to generate a new Nhqc3s number
    /// </summary>
    public class NewNhqc3sNumberJsonRequest
    {
        /// <summary>
        /// Gets or sets the year the document was generated
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Gets or sets the id of the branch it is for
        /// </summary>
        public int BranchId { get; set; }
    }
}
