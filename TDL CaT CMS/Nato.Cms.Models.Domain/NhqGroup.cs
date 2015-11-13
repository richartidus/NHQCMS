using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a Nhq group
    /// </summary>
    public class NhqGroup:Group
    {
        public override bool AcceptingNewSubmissions()
        {
            throw new NotImplementedException();
        }
    }
}
