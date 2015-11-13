using System.Collections.Generic;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters.Interfaces;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters
{
    class StandardRecordOfMeetingReferenceWriter : IROMReferenceWriter
    {
        public List<Paragraph> WriteParagraph(ReportReference reportReference)
        {
            var returnValue = new List<Paragraph>();

            if (reportReference.IsDeleted)
            {
                if (
                    reportReference.ItemWasAddedAtMeeting(
                        reportReference.ReportAgendaItem.Report_Section_Header.Report.Meeting.Id))
                {
                    returnValue.Add(
                        WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportReference.Revision.Document.Title,
                            AgendaDocumentStyleInformation.NewAgendaStrikeThroughReferenceStyleId));
                    if (!string.IsNullOrEmpty(reportReference.FreeText))
                    {
                        returnValue.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportReference.FreeText, AgendaDocumentStyleInformation.FreeTextId));

                    }
                }
                else
                {
                    returnValue.Add(
                        WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportReference.Revision.Document.Title,
                            AgendaDocumentStyleInformation.AgendaStrikeThroughReferenceStyleId));
                    if (!string.IsNullOrEmpty(reportReference.FreeText))
                    {
                        returnValue.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportReference.FreeText, AgendaDocumentStyleInformation.FreeTextId));
                    }
                }
            }
            else
            {
                if (
    reportReference.ItemWasAddedAtMeeting(
        reportReference.ReportAgendaItem.Report_Section_Header.Report.Meeting.Id))
                {
                    returnValue.Add(
                        WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportReference.Revision.Document.Title,
                            AgendaDocumentStyleInformation.NewAgendaReferenceStyleId));
                    if (!string.IsNullOrEmpty(reportReference.FreeText))
                    {
                        returnValue.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportReference.FreeText, AgendaDocumentStyleInformation.FreeTextId));

                    }
                }
                else
                {
                    returnValue.Add(
                        WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportReference.Revision.Document.Title,
                            AgendaDocumentStyleInformation.AgendaReferenceStyleId));
                    if (!string.IsNullOrEmpty(reportReference.FreeText))
                    {
                        returnValue.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportReference.FreeText, AgendaDocumentStyleInformation.FreeTextId));
                    }
                }
            }

            return returnValue;
        }
    }
}
