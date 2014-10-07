using System.Collections.Generic;
using System.Text;

namespace Nato.Cms.Models.Domain
{
    class DocumentNumberGenerator
    {
        /// <summary>
        /// Generate the Document Number/Name for a given document type with all the information retrieved from the UI and the user's Account Id
        /// </summary>
        /// <param name="docType"></param>
        /// <param name="group"></param>
        /// <param name="docRelevancy"></param>
        /// <param name="item"></param>
        /// <param name="nation"></param>
        /// <param name="meeting"></param>
        /// <returns>completed string for the document number/name</returns>
        public string GenerateNewDocumentNumber(DocumentType docType,Group group, DocumentRelevancy docRelevancy, ConfigurationItem item,
            Nation nation, Meeting meeting)
        {
            string docNumber = null;
            
            Dictionary<string, string> components = new Dictionary<string, string>
            {
                {"Group",group.Name},
                {"Relevancy",DocumentRelevancyAbbreviations.GetDocumentRelevancyAbbreviations(docRelevancy)},
                {"ConfigurationItem",item.Abbreviation},
                {"Nation",nation.Abbreviation},
                {"Meeting","M"+meeting.Number}
            };

            switch (docType)
            {
                case DocumentType.ChangeProposal:
                    docNumber = GenerateNewChangeProposalNumber(components);
                    break;
            }

            return docNumber;
        }

        private static string GenerateNewChangeProposalNumber(IReadOnlyDictionary<string, string> components)
        {
            List<string> componentOrder = GetFileOrder(DocumentType.ChangeProposal);
            return BuildDocNumberString(componentOrder, components);
        }

        private static List<string> GetFileOrder(DocumentType docType)
        {
            switch (docType)
            {
                case DocumentType.ChangeProposal:
                    return new List<string>
                    {
                        "Group",
                        "Relevancy",
                        "Number",
                        "ConfigurationItem",
                        "Nation",
                        "Meeting",
                        "Revision"
                    };
                case DocumentType.WorkingPaper:
                    return new List<string> {"Group", "Nation", "Meeting", "Number", "Title"};
                default:
                    return null;
            }
        }

        private static string BuildDocNumberString(List<string> componentOrder, IReadOnlyDictionary<string, string> components)
        {
            StringBuilder docNumBuilder = new StringBuilder();
            componentOrder.ForEach(c => docNumBuilder.Append(components[c]+"-"));
            return docNumBuilder.ToString().Remove(docNumBuilder.ToString().Length-1);
        }
    }
}
