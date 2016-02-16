using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
{
    public class DgwmCommentViewModel
    {
        public int ReviewLineId { get; set; }

        [DataType(DataType.MultilineText)]
        public string Comment { get; set; }
    }
}
