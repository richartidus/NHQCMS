using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public class DgwmCommentViewModel
    {
        public int ReviewLineId { get; set; }

        [DataType(DataType.MultilineText)]
        public string Comment { get; set; }
    }
}