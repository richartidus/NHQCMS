namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// document relevancy types supported by CMS
    /// </summary>
    public enum DocumentRelevancy : byte
    {
        SingleDocument = 0, 

        MultipleDocument = 1
    }

    /// <summary>
    /// provide string abbreviations for Document Relevancies
    /// </summary>
    public static class DocumentRelevancyAbbreviations
    {
        public static string GetDocumentRelevancyAbbreviations(DocumentRelevancy docRelevancy)
        {
            string abbreviation = string.Empty;
            switch (docRelevancy)
            {
                case DocumentRelevancy.SingleDocument:
                    abbreviation = "SD";
                    break;
                case DocumentRelevancy.MultipleDocument:
                    abbreviation = "MD";
                    break;
            }

            return abbreviation;
        }
    }
}
