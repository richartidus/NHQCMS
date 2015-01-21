using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a NATO agency within the domain
    /// </summary>
    public class NatoAgency
    {
        /// <summary>
        /// The NATO body the agency is subordinate to
        /// </summary>
        public NatoBody SeniorNatoBody { get; set; }
    }
}
