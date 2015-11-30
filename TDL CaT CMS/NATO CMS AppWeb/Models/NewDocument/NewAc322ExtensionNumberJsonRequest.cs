using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Json request information to generate an AC/322 Extension number
    /// </summary>
    public class NewAc322ExtensionNumberJsonRequest
    {

            /// <summary>
            /// The id of the document that the new ac322 document will extend
            /// </summary>
            public int RelatedDocumentId { get; set; }

            /// <summary>
            /// Type of AC322 document being generated
            /// </summary>
            public Ac322DocumentSubType Type { get; set; }
        }
    }