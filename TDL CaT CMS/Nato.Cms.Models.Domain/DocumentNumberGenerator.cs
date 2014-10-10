using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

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
                {"DocType",DocumentTypeAbbreviations.GetDocumentTypeAbbreviations(docType)},
                {"Number", number.ToString(CultureInfo.InvariantCulture)},
                {"Title",title}
            };

            return BuildDocNumberString(docComponentOrder, components);
        }

        /// <summary>
        /// Generate Generic Documents and Notices
        /// </summary>
        /// <param name="docComponentOrder"></param>
        /// <param name="group"></param>
        /// <param name="docType"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        public string GenerateGenericDocumentNumber(List<string> docComponentOrder,Group group,DocumentType docType, int number)
        {
            Dictionary<string,string> components = new Dictionary<string, string>
            {
                {"Title",group.DocumentPrefix},
                {"DocType",DocumentTypeAbbreviations.GetDocumentTypeAbbreviations(docType)},
                {"Year","("+DateTime.UtcNow.Year+")"},
                {"Number",number.ToString(CultureInfo.InvariantCulture)}
            };

            return BuildDocNumberString(docComponentOrder, components);
        }

        public string GenerateHandoutDocumentNumber(List<string> docComponentOrder, int number, Meeting meeting)
        {
            Dictionary<string,string> components = new Dictionary<string, string>
            {
                {"DocType",DocumentTypeAbbreviations.GetDocumentTypeAbbreviations(DocumentType.HandOut)},
                {"Number",number.ToString(CultureInfo.InvariantCulture)},
                {"Meeting",meeting.Number.ToString(CultureInfo.InvariantCulture)}
            };

            return BuildDocNumberString(docComponentOrder, components);
        }

        /// <summary>
        /// Generate the doc number in the Minutes format
        /// </summary>
        /// <param name="docComponentOrder"></param>
        /// <param name="group"></param>
        /// <param name="docType"></param>
        /// <param name="number"></param>
        /// <param name="meeting"></param>
        /// <returns></returns>
        public string GenerateMinutesDocumentNumber(List<string> docComponentOrder, Group group, DocumentType docType, int number,Meeting meeting)
        {
            Dictionary<string, string> components = new Dictionary<string, string>
            {
                {"Group",group.DocumentPrefix},
                {"DocType",DocumentTypeAbbreviations.GetDocumentTypeAbbreviations(docType)},
                {"Year","("+DateTime.UtcNow.Year+")"},
                {"Number",number.ToString(CultureInfo.InvariantCulture)},
                {"Meeting","-"+meeting.Number}
            };

            return BuildDocNumberString(docComponentOrder, components);
        }

        public string GenerateAgendaDocumentNumber(List<string> docComponentOrder, Group group, DocumentType docType,
            int number, Meeting meeting, DocumentRevision revision)
        {
            Dictionary<string,string> components = new Dictionary<string, string>
            {
                {"Group",group.DocumentPrefix},
                {"DocType",DocumentTypeAbbreviations.GetDocumentTypeAbbreviations(docType)},
                {"Year","("+DateTime.UtcNow.Year+")"},
                {"Number",number.ToString(CultureInfo.InvariantCulture)},
                {"Meeting","-"+meeting.Number},
                {"Revision","-REV"+revision.RevisionNumber}
            };

            return BuildDocNumberString(docComponentOrder, components);
        }

        /// <summary>
        /// Generate the doc number in the RoM format
        /// </summary>
        /// <param name="docComponentOrder"></param>
        /// <param name="group"></param>
        /// <param name="meeting"></param>
        /// <param name="docType"></param>
        /// <param name="number"></param>
        /// <param name="corrigendum"></param>
        /// <returns></returns>
        public string GenerateRoMDocumentNumber(List<string> docComponentOrder, Group group,Meeting meeting, DocumentType docType,int number,int? corrigendum)
        {
            Dictionary<string,string> components = new Dictionary<string, string>
            {
                {"Group",group.DocumentPrefix},
                {"DocType",DocumentTypeAbbreviations.GetDocumentTypeAbbreviations(docType)},
                {"Year","("+DateTime.UtcNow.Year+")"},
                {"Number",number.ToString(CultureInfo.InvariantCulture)},
                {"Meeting","-"+meeting.Number},
                {"Corrigendum",corrigendum!=null ? "-COR"+corrigendum:null}
            };

            return BuildDocNumberString(docComponentOrder, components);
        }

        public string GenerateAcThreeTwoTwoDocumentNumber(List<string> docOrder, string docKind, Group group, DocumentType docType, int number)
        {
            Dictionary<string,string> components = new Dictionary<string, string>
            {
                {"Kind",docKind},
                {"Group",group.DocumentPrefix},
                {"DocType",DocumentTypeAbbreviations.GetDocumentTypeAbbreviations(docType)},
                {"Year",DateTime.UtcNow.Year.ToString(CultureInfo.InvariantCulture)},
                {"Number",number.ToString(CultureInfo.InvariantCulture)},
            };

            return BuildDocNumberString(docOrder, components);
        }

        public string GenerateCommentSheetNumber(List<string> docOrder,string docNumber, Nation nation, Meeting meeting)
        {
            Dictionary<string,string> components = new Dictionary<string, string>
            {
                {"DocNumber",docNumber},
                {"Nation",nation.Abbreviation},
                {"DocType",DocumentTypeAbbreviations.GetDocumentTypeAbbreviations(DocumentType.Comment)},
                {"Meeting",meeting.Number.ToString(CultureInfo.InvariantCulture)}
            };

            return BuildDocNumberString(docOrder, components);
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
            componentOrder.ForEach(c => docNumBuilder.Append(DetermineString(c, components.ContainsKey(c)?components[c]:"")));

            return docNumBuilder.ToString();
        }

        private static string DetermineString(string key, string value)
        {
            const string regex = "[^?a-zA-Z0-9 ]";
            return Regex.IsMatch(key, regex) ? key : value;
        }
    }
}
