using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public class ChangeProposalSearchHitViewModel
    {
        public string Id { get; set; }
        [DisplayName("Change Proposal number")]
        public string ChangeProposalNumber { get; set; }
        public string Title { get; set; }
        public string Section { get; set; }  
    }
}