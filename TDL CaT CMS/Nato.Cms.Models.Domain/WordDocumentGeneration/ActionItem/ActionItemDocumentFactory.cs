using Nato.Cms.Models.Domain.WordDocumentGeneration.ActionItem.AIDocumentWriters;
using Nato.Cms.Models.Domain.WordDocumentGeneration.ActionItem.AIDocumentWriters.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;

namespace Nato.Cms.Models.Domain.WordDocumentGeneration.ActionItem
{

    public static class ActionItemDocumentFactory
    {

        /// <summary>
        /// Generates a standard AI Status word document
        /// </summary>
        /// <returns></returns>
        public static AiStatusListWordDocument GenerateStandardWordDocument(XDocument actionItemReportXml, Group group)
        {
            string reportName = DetermineWordFileName(actionItemReportXml, group);
            WordprocessingDocumentFacade wordDocument = new WordprocessingDocumentFacade();
            IActionItemReferenceWriter refWriter = new StandardActionItemReferenceWriter();
            IActionItemResponseWriter resWriter = new StandardActionItemResponseWriter(actionItemReportXml);
            ActionItemDocumentBodyWriter bodyWriter = new ActionItemDocumentBodyWriter(refWriter, resWriter);
            AiStatusListWordDocument aiReport = new AiStatusListWordDocument(reportName, actionItemReportXml, wordDocument, bodyWriter);
            aiReport.WriteActionItemReport();
            return aiReport;
        }

        /// <summary>
        /// Generates an AI status document suitable for the zip archive containing all hyperlinks
        /// </summary>
        /// <returns></returns>
        //public static AiStatusListWordDocument GenerateZipArchiveWordDocument(XDocument actionItemReportXml, Dictionary<string, string> zipFileResourceLocations)
        //{
        //    string reportName = DetermineWordFileName(actionItemReportXml);
        //    WordprocessingDocumentFacade wordDocument = new WordprocessingDocumentFacade();
        //    IActionItemReferenceWriter refWriter = new HyperlinkedActionItemReferenceWriter(actionItemReportXml, wordDocument);
        //    IActionItemResponseWriter resWriter = new HyperlinkedActionItemResponseWriter(actionItemReportXml, zipFileResourceLocations, wordDocument);
        //    ActionItemDocumentBodyWriter bodyWriter = new ActionItemDocumentBodyWriter(refWriter, resWriter);
        //    AiStatusListWordDocument aiReport = new AiStatusListWordDocument(reportName, actionItemReportXml, wordDocument, bodyWriter);
        //    aiReport.WriteActionItemReport();
        //    return aiReport;
        //}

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
            string fileName = "{0} "+ group.Name +" Meeting Action Item Status List";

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

