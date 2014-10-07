
namespace Nato.Cms.Models.Domain
{
    class DocumentNumberGenerator
    {
        public string GenerateNewDocumentNumber(DocumentType docType,Group group, string docRelevancy, int number, ConfigurationItem item,
            Nation nation, Meeting meeting)
        {
            string docNumber = group.Name + "-" + docRelevancy + "-" + number + "-" + item.Abbreviation + "-" +
                               nation.Abbreviation + "-M" + meeting.Number;

            return docNumber;
        }
    }
}
