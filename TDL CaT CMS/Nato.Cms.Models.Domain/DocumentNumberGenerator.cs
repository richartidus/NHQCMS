using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Nato.Cms.Models.Domain
{
    class DocumentNumberGenerator
    {
        /// <summary>
        /// Generate the Document Number/Name for a Change Proposals with all the information retrieved from the UI and the user's Account Id
        /// </summary>
        /// <param name="docComponentOrder"></param>
        /// <param name="group"></param>
        /// <param name="docRelevancy"></param>
        /// <param name="item"></param>
        /// <param name="nation"></param>
        /// <param name="meeting"></param>
        /// <param name="number"></param>
        /// <param name="revision"></param>
        /// <returns>completed string for the document number/name</returns>
        public string GenerateChangeProposalDocumentNumber(List<string> docComponentOrder,Group group, DocumentRelevancy docRelevancy, ConfigurationItem item,
            Nation nation, Meeting meeting, int number,int? revision)
        {
            Dictionary<string, string> components = new Dictionary<string, string>
            {
                {"Group",group.DocumentPrefix},
                {"Nation",nation.Abbreviation},
                {"Meeting","M"+meeting.Number},
                {"Revision", revision!=null ? revision.ToString() : "1"},
                {"ConfigurationItem", item.Abbreviation},
                {"Relevancy",DocumentRelevancyAbbreviations.GetDocumentRelevancyAbbreviations(docRelevancy)},
                {"Number",number.ToString(CultureInfo.InvariantCulture)}
            };

            return BuildDocNumberString(docComponentOrder, components);
        }

        /// <summary>
        /// Generate Working/Information Paper or Presentation Document numbers
        /// </summary>
        /// <param name="docComponentOrder"></param>
        /// <param name="group"></param>
        /// <param name="nation"></param>
        /// <param name="meeting"></param>
        /// <param name="title"></param>
        /// <param name="docType"></param>
        /// <param name="number"></param>
        /// <param name="revision"></param>
        /// <returns></returns>
        public string GeneratePaperDocumentNumber(List<string> docComponentOrder, Group group, Nation nation,
            Meeting meeting, string title,DocumentType docType, int number, int? revision)
        {
            Dictionary<string, string> components = new Dictionary<string, string>
            {
                {"Group", group.DocumentPrefix},
                {"Nation", nation.Abbreviation},
                {"Meeting", "M" + meeting.Number},
                {"Revision", revision != null ? revision.ToString() : "1"},
                {"Number", DocumentTypeAbbreviations.GetDocumentTypeAbbreviations(docType)+number},
                {"Title",title}
            };

            return BuildDocNumberString(docComponentOrder, components);
        }

        /// <summary>
        /// Generate Generic Document Numbers with Year appended onto the end
        /// </summary>
        /// <param name="docComponentOrder"></param>
        /// <param name="group"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        public string GenerateGenericDocumentNumber(List<string> docComponentOrder,Group group, int number)
        {
            Dictionary<string,string> components = new Dictionary<string, string>
            {
                {"Title",group.DocumentPrefix+number},
                {"Year",DateTime.UtcNow.Year.ToString(CultureInfo.InvariantCulture)}
            };

            return BuildDocNumberString(docComponentOrder, components);
        }

        /// <summary>
        /// Generate the string for the document number with provided keys and ordering list
        /// </summary>
        /// <param name="componentOrder"></param>
        /// <param name="components"></param>
        /// <returns></returns>
        private static string BuildDocNumberString(List<string> componentOrder, IReadOnlyDictionary<string, string> components)
        {
            StringBuilder docNumBuilder = new StringBuilder();
            componentOrder.ForEach(c => docNumBuilder.Append(components[c]+"-"));
            return docNumBuilder.ToString().Remove(docNumBuilder.ToString().Length-1);
        }
    }
}
