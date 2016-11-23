using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.NewDocument.NewNumberJsonRequests
{
    /// <summary>
    /// Json request information to generate an AC322 number
    /// </summary>
    public class NewAc322NumberJsonRequest
    {
        /// <summary>
        /// Gets or sets the year the document is being generated for
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Gets or sets the id of the caveat being used
        /// </summary>
        public int CaveatId { get; set; }

        /// <summary>
        /// Gets or sets the group document is being submitted to
        /// </summary>
        public int TargetSubStructureId { get; set; }

        /// <summary>
        /// Gets or sets the type of AC322 document being generated
        /// </summary>
        public Ac322DocumentSubType Type { get; set; }
    }
}
