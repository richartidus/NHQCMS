using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain.Enums
{
    /// <summary>
    /// Attributes to define that an enum is for use when creating a new AC322 Document
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
    public class ShowOnNewAc322DocumentAttribute : Attribute
    {

    }

}
