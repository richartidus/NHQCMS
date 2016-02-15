using System;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// The model used to populate the Section Headers drop down box.
    /// We must convert to this model as we convert to JSON.
    /// </summary>
    public class GetSectionHeadersViewModel
    {
        public int Section_Header_Id { get; set; }

        public string Section_Header_Name { get; set; }

        public int Position { get; set; }
    }
}
