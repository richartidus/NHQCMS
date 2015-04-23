using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Papers are Capability team level documents not directly related to Change proposal matters
    /// </summary>
    public class PaperDocumentType:CapabilityTeamDocumentType
    {

        public string PaperTypeAbbreviaton { get; private set; }

        /// <summary>
        /// EF constructor
        /// </summary>
        protected PaperDocumentType() : base()
        {
        }


        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name">Name of document type</param>
        /// <param name="isDeprecated">Marks item as deprecated</param>
        public PaperDocumentType(string name, bool isDeprecated) : base(name, isDeprecated)
        {
        }

    }
}
