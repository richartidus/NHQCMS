using Nato.Cms.Models.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Class representing a Review Line for the Document Review process
    /// </summary>
    public class DgwmWorkflowReviewLineViewModel
    {
        public int ReviewLineID { get; set; }

        public int? ReviewerID { get; set; }

        public string ReviewerName { get; set; }

        public  DgwmReviewerType ReviewerType { get; set; }

        public DgwmWorkflowReviewLineState ReviewLineState { get; set; }

        public SelectList Reviewers { get; set; }

        public bool EditReviewers { get; set; }

        public int Order { get; set; }

    }
}