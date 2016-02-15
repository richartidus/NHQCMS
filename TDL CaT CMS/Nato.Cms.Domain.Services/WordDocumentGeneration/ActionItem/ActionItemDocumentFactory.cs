using System.Xml.Linq;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem.AIDocumentWriters;
using Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem.AIDocumentWriters.Interfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem
{
    public static class ActionItemDocumentFactory
    {
        /// <summary>
        /// Generates a standard AI Status word document
        /// </summary>
        /// <returns></returns>
        public static AiStatusListWordDocument GenerateStandardWordDocument(
            XDocument actionItemReportXml, 
            Group group, 
            string releasability, 
            DocumentSharePointConnector sharePoint, 
            SystemUser currentUser, 
            UnitOfWork unitOfWork = default(UnitOfWork), 
            bool withLinks = false)
        {
            string reportName = DetermineWordFileName(actionItemReportXml, group);
            WordprocessingDocumentFacade wordDocument = new WordprocessingDocumentFacade();
            IActionItemReferenceWriter refWriter = new StandardActionItemReferenceWriter();
            IActionItemResponseWriter resWriter = new StandardActionItemResponseWriter(actionItemReportXml);
            ActionItemDocumentBodyWriter bodyWriter = new ActionItemDocumentBodyWriter(
                refWriter, 
                resWriter, 
                unitOfWork, 
                sharePoint, 
                currentUser, 
                withLinks);
            AiStatusListWordDocument aiReport = new AiStatusListWordDocument(
                reportName, 
                releasability, 
                actionItemReportXml, 
                wordDocument, 
                bodyWriter);
            aiReport.WriteActionItemReport();
            return aiReport;
        }

        /// <summary>
        /// Determines what the file name should be based on the xml report supplied
        /// </summary>
        /// <param name="actionItemReportXml"></param>
        /// <returns></returns>
        private static string DetermineWordFileName(XDocument actionItemReportXml, Group group)
        {
            var rootElement = actionItemReportXml.Root;

            string meetingNumberFromDocument = rootElement.Attribute("MeetingNumber").Value;

            return DetermineWordFileName(meetingNumberFromDocument, group);
        }

        public static string DetermineWordFileName(string mNumber, Group group)
        {
            string fileName = "{0} " + group.Name + " Meeting Action Item Status List";

            string meetingNumberWithSuperScript;
            int meetingNumber = 0;
            if (int.TryParse(mNumber, out meetingNumber))
            {
                meetingNumberWithSuperScript = NumberOrdinal.Ordinal(meetingNumber);
            }
            else
            {
                meetingNumberWithSuperScript = mNumber;
            }

            return string.Format(fileName, meetingNumberWithSuperScript);
        }
    }
}
