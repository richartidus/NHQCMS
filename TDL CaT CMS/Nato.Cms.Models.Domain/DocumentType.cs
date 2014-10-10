
using System.Collections.Generic;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Document Types supported by CMS
    /// </summary>
    public class DocumentType : DataStoreEntityBase<DocumentType, int>
    {
        public string Name { get; set; }
        public string Abbreviation { get; set; }
        public string Title { get; set; }
        public List<string> ParagraphTags { get; set; }
    }


    //public enum DocumentType:byte
    //{
      
    //    Agenda =0,
    //    Document = 1,
    //    DecisionSheet =2,
    //    Note=3,
    //    Record = 4,
    //    WorkingPaper = 5,
    //    ChangeProposal =6,
    //    InformationPaper = 7,
    //    Presentation =8,
    //    HandOut =9,
    //    Minutes =10,
    //    Comment=11
    //}

    //public static class DocumentTypeAbbreviations
    //{
    //    public static string GetDocumentTypeAbbreviations(DocumentType docType)
    //    {
    //        string abbreviation = "";
    //        switch (docType)
    //        {
    //            case DocumentType.WorkingPaper:
    //                abbreviation = "WP";
    //                break;
    //            case DocumentType.InformationPaper:
    //                abbreviation = "IP";
    //                break;
    //            case DocumentType.Presentation:
    //                abbreviation = "PT";
    //                break;
    //            case DocumentType.Document:
    //                abbreviation = "D";
    //                break;
    //            case DocumentType.Note:
    //                abbreviation = "N";
    //                break;
    //            case DocumentType.Agenda:
    //                abbreviation = "A";
    //                break;
    //            case DocumentType.Record:
    //                abbreviation = "R";
    //                break;
    //            case DocumentType.ChangeProposal:
    //                abbreviation = "CP";
    //                break;
    //            case DocumentType.HandOut:
    //                abbreviation = "HO";
    //                break;
    //            case DocumentType.Minutes:
    //                abbreviation = "M";
    //                break;
    //            case DocumentType.DecisionSheet:
    //                abbreviation = "DS";
    //                break;
    //            case DocumentType.Comment:
    //                abbreviation = "C";
    //                break;
    //        }
    //        return abbreviation;
    //    }
    //}
}
