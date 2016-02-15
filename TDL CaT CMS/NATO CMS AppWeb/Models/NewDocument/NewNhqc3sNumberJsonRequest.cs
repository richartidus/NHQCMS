using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Contains Json request data to generate a new Nhqc3s number
    /// </summary>
    public class NewNhqc3sNumberJsonRequest
    {
        /// <summary>
        /// Year the document was generated
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Id of the branch it is for
        /// </summary>
        public int BranchId { get; set; }

    }
}