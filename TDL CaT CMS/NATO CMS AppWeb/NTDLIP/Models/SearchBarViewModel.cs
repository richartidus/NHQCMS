using System;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.NTDLIP.Models
{
    public class SearchBarViewModel
    {
        public Dictionary<int, string> Nations { get; set; }
        public Dictionary<int, string> DataLinks { get; set; }

        //return data
        public int? NationId { get; set; }
        public int? DataLinkId { get; set; }
        public DateTime? ReleaseFrom { get; set; }
        public DateTime? ReleaseTo { get; set; }
        public string SearchText { get; set; }
        public DateTime? ServiceFrom { get; set; }
        public DateTime? ServiceTo { get; set; }
    }
}