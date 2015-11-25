using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// A branch
    /// </summary>
    public class Branch: DataStoreEntityBase
    {
        /// <summary>
        /// Name of the branch
        /// </summary>
        public string Name { get; set; }    
    }
}
