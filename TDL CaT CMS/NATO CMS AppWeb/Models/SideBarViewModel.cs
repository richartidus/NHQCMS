using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Models
{
    public class SideBarViewModel
    {
        public int? GroupId { get; set; }

        public string GroupName { get; set; }

        public string GroupLogo { get; set; }

        public Role GroupUserRole { get; set; }

        public bool CanCastVotes { get; set; }

        public bool NtdlipActive { get; set; }
    }
}