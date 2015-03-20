using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public class SideBarViewModel
    {
        public int GroupId { get; set; }

        public string GroupName { get; set; }

        public string GroupLogo { get; set; }

        public Account.Roles GroupUserRole { get; set; }

        public bool NtdlipActive { get; set; }

        public int LatestMeetingId { get; set; }
    }
}