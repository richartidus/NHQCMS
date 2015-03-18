using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public class StrikeThroughViewModel
    {
        /// <summary>
        /// The Id of the object that is to have it's "IsDeleted" property changed.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The value to be stored inside of "IsDeleted".
        /// </summary>
        public bool Setting { get; set; }
    }
}