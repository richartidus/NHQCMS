using System.Xml.Linq;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord
{
    public static class MovementRecordDocumentFactory
    {
        /// <summary>
        /// Generates a standard AI Status word document
        /// </summary>
        /// <returns></returns>
        public static MovementRecordWordDocument GenerateStandardWordDocument(
            XDocument movementRecordReportXml, 
            Group group, 
            string releasability, 
            UnitOfWork unitOfWork, 
            bool withLinks)
        {
            string fileName = DetermineWordFileName(movementRecordReportXml, group);
            WordprocessingDocumentFacade document = new WordprocessingDocumentFacade();
            IMovementRecordSubmissionWriter subWriter =
                new StandardMovementRecordSubmissionWriter(movementRecordReportXml);
            IMovementRecordDLCPWriter dlcpWriter = new StandardMovementRecordDLCPWriter(movementRecordReportXml);
            MovementRecordDocumentBodyWriter bodyWriter = new MovementRecordDocumentBodyWriter(subWriter, dlcpWriter);
            MovementRecordWordDocument returnDocument = new MovementRecordWordDocument(
                fileName, 
                releasability, 
                document, 
                bodyWriter);
            returnDocument.WriteMovementRecord(movementRecordReportXml, unitOfWork, withLinks);
            return returnDocument;
        }

        /// <summary>
        /// Determines what the file name should be based on the xml report supplied
        /// </summary>
        /// <param name="movementRecordReportXml"></param>
        /// <returns></returns>
        private static string DetermineWordFileName(XDocument movementRecordReportXml, Group group)
        {
            string fileName = "{0} " + group.Name + " Meeting Change Proposal Movement Record";

            var rootElement = movementRecordReportXml.Root;

            string meetingNumberFromDocument = rootElement.Attribute("MeetingNumber").Value;

            string meetingNumberWithSuperScript;
            int meetingNumber = 0;
            if (int.TryParse(meetingNumberFromDocument, out meetingNumber))
            {
                meetingNumberWithSuperScript = NumberOrdinal.Ordinal(meetingNumber);
            }
            else
            {
                meetingNumberWithSuperScript = meetingNumberFromDocument;
            }

            return string.Format(fileName, meetingNumberWithSuperScript);
        }
    }
}
