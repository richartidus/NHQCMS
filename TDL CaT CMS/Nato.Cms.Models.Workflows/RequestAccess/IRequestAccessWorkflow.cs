using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Workflows.RequestAccess
{
    public interface IRequestAccessWorkflow
    {
        RequestAccessValidationResult Validate(IRequestAccess model);
    }
}
