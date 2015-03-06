using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.Models.Domain;
using Ninject.Selection;

namespace Nato.Cms.App.Web.Models
{
    public class NewWorkingPaperViewModel
    {
        [DisplayName("Document Number")]
        public string DocumentNumberPrefix { get; set; }

        public string GroupName { get; set; }

        [Required]
        public int GroupId { get; set; }

        [Required]
        [DisplayName("Classification")]
        public int ClassificationId { get; set; }

        [Required]
        [DisplayName("Releasability")]
        public int ReleasabilityId { get; set; }

        [Required]
        public string Title { get; set; }

        public SelectList Classifications { get; set; }
        public SelectList Releasabilities { get; set; }
    }
}