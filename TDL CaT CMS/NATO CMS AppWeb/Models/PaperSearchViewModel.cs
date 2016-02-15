using System.Collections.Generic;
using System.ComponentModel;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for the paper search view
    /// </summary>
    public class PaperSearchViewModel : SearchViewModelBase<PaperSearchHitViewModel>
    {


        [DisplayName("Type")]
        public int? TypeId { get; set; }
        public SelectList Types { get; set; }
       
       
    }
}