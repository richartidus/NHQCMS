
namespace Nato.Cms.Models.Domain
{   
    /// <summary>
    /// Document Types supported by CMS
    /// </summary>
    public enum DocumentType:byte
    {
      
        Agenda =0,
        Document = 1,
        DecisionSheet =2,
        Note=3,
        Record = 4,
        WorkingPaper = 5,
        ChangeProposal =6,
        Information = 8,
        Paper = 9,
        Presentation =10,

    }

    public static class DocumentTypeAbbreviations
    {
        public static string GetDocumentTypeAbbreviations(DocumentType docType)
        {
            string abbreviation = "";
            switch (docType)
            {
                case DocumentType.WorkingPaper:
                    abbreviation = "WP";
                    break;
                case DocumentType.Information:
                    abbreviation = "IP";
                    break;
                case DocumentType.Presentation:
                    abbreviation = "PT";
                    break;
                case DocumentType.Document:
                    abbreviation = "D";
                    break;
                case DocumentType.Note:
                    abbreviation = "N";
                    break;
                case DocumentType.Agenda:
                    abbreviation = "A";
                    break;
            }
            return abbreviation;
        }
    }
}
