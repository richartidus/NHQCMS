using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Json request information to generate an AC322 number
    /// </summary>
    public class NewAc322NumberJsonRequest
    {
        /// <summary>
        /// Year the document is being generated for
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Id of the caveat being used
        /// </summary>
        public int CaveatId { get; set; }

        /// <summary>
        /// Group document is being submitted to
        /// </summary>
        public int TargetSubStructureId { get; set; }

        /// <summary>
        /// Type of AC322 document being generated
        /// </summary>
        public Ac322DocumentSubType Type { get; set; }
    }
}