using System;
using System.Collections.Generic;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    public class MultiLinkDocumentsViewModel
    {
        public bool NewMl { get; set; }
        public int NewMlNumber { get; set; }
        public List<Meeting> Meetings { get; set; }
        public List<ConfigurationItem> Items { get; set; }
        public List<DocumentType> DocTypes { get; set; }
        public List<Classification> Classifications { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

    public class LinkDocumentsListModel
    {
        public List<FileRevision> Files { get; set; }
    }

    public class LinkNumbersViewModel
    {
        public int MlNumber { get; set; }
        public string FirstDocName { get; set; }
    }
}