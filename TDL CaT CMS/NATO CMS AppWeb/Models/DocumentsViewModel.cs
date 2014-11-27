using System.Collections.Generic;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    public class DocumentsViewModel
    {
        public string Name { get; set; }
        public int Revision { get; set; }
        public string Group { get; set; }
        public FileStatus Status { get; set; }
        public int DocTypeId { get; set; }
        public int DocId { get; set; }
        public List<MovementHistoryViewModel> Movements { get; set; }
        public bool Available { get; set; }
        public string ConfigurationItem { get; set; }
        public string Classification { get; set; }
        public string Releasability { get; set; }
        public string Title { get; set; }
        public int UserRole { get; set; }
        public bool Revisable { get; set; }
        public List<RevisionHistoryViewModel> Revisions { get; set; }
        public List<CommentSheetViewModel> CommentSheets { get; set; }
        public List<DocumentFile> LinkedDocumentFiles { get; set; }
        public List<DocumentFile> MlDocumentFiles { get; set; }
        public int GroupId { get; set; }
        public int StartIndex { get; set; }
        public int MaxCount { get; set; }
    }
}