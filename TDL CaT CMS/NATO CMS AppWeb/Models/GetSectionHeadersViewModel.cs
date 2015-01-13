using System;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// The model used to populate the Section Headers drop down box.
    /// We must convert to this model as we convert to Json.
    /// </summary>
    public class GetSectionHeadersViewModel
    {
        public Int32 Section_Header_Id { get; set; }

        public String Section_Header_Name { get; set; }

        public Int32 Position { get; set; }

        public Boolean Use_In_Next_Meeting { get; set; }
    }
}