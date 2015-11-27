using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Contains the information required to generate a new NHQC3S document
    /// </summary>
    public class NewNhqc3sDetails:NewImsDetails
    {
        /// <summary>
        /// The branch the document is from
        /// </summary>
        public Branch Branch { get; set; }
    }
}
