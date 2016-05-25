using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.DocumentService.Models
{
    /// <summary>
    /// Contains the information required to generate a new NHQC3S document
    /// </summary>
    public class NewNhqc3sDetails : NewImsDetails
    {
        /// <summary>
        /// The branch the document is from
        /// </summary>
        public Branch Branch { get; set; }
    }
}
