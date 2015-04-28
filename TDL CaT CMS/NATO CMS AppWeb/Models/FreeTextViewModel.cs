using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public class FreeTextViewModel
    {
        public int Id { get; set; }

        public string FreeText { get; set; }

        public ReportSectionType ReportSectionType { get; set; }
    }

    public enum ReportSectionType
    {
        Report_Section_Header,
        Report_Agenda_Item,
        Report_Reference,
        Report_Action
    }
}