using BusinessLogicLayer.Reporting.WordDocumentGeneration.MovementRecord;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Models.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Nato.Cms.Models.Domain.WordDocumentGeneration.MovementRecord
{
    public static class MovementRecordDocumentFactory
    {


        /// <summary>
        /// Generates a standard AI Status word document
        /// </summary>
        /// <returns></returns>
        public static MovementRecordWordDocument GenerateStandardWordDocument(XDocument movementRecordReportXml, Group group)
        {
            string fileName = DetermineWordFileName(movementRecordReportXml, group);
            WordprocessingDocumentFacade document = new WordprocessingDocumentFacade();
            IMovementRecordSubmissionWriter subWriter = new StandardMovementRecordSubmissionWriter(movementRecordReportXml);
            IMovementRecordDLCPWriter dlcpWriter = new StandardMovementRecordDLCPWriter();
            MovementRecordDocumentBodyWriter bodyWriter = new MovementRecordDocumentBodyWriter(subWriter, dlcpWriter);
            MovementRecordWordDocument returnDocument = new MovementRecordWordDocument(fileName, document, bodyWriter);
            returnDocument.WriteMovementRecord(movementRecordReportXml);
            return returnDocument;
        }

        /// <summary>
        /// Generates an AI status document suitable for the zip archive containing all hyperlinks
        /// </summary>
        /// <returns></returns>
        //public static MovementRecordWordDocument GenerateZipArchiveWordDocument(XDocument movementRecordReportXml, Dictionary<string, string> zipFileResourceLocations)
        //{
        //    string fileName = DetermineWordFileName(movementRecordReportXml);
        //    WordprocessingDocumentFacade document = new WordprocessingDocumentFacade();
        //    IMovementRecordSubmissionWriter subWriter = new HyperlinkedMovementRecordSubmissionWriter(movementRecordReportXml, zipFileResourceLocations, document);
        //    IMovementRecordDLCPWriter dlcpWriter = new HyperlinkedMovementRecordDLCPWriter(zipFileResourceLocations, document);
        //    MovementRecordDocumentBodyWriter bodyWriter = new MovementRecordDocumentBodyWriter(subWriter, dlcpWriter);
        //    MovementRecordWordDocument returnDocument = new MovementRecordWordDocument(fileName, document, bodyWriter);
        //    returnDocument.WriteMovementRecord(movementRecordReportXml);
        //    return returnDocument;
        //}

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
