using System.Xml.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Models.Domain.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord
{
    public class StandardMovementRecordDLCPWriter : IMovementRecordDLCPWriter
    {
        private const string m_dlcpStyleId = "standardMrDlcp";

        private const string m_newDlcpStyleId = "newMrDlcp";

        private readonly XDocument m_movementRecords;

        public StandardMovementRecordDLCPWriter(XDocument movementRecords)
        {
            m_movementRecords = movementRecords;
        }

        public Style DlcpStyle()
        {
            return new Style() { StyleId = m_dlcpStyleId };
        }

        public Style NewDlcpStyle()
        {
            return new Style(
                new RunProperties()
                {
                    Bold = new Bold() { Val = true }
                }
                )
            {
                StyleId = m_newDlcpStyleId, 
                BasedOn = new BasedOn() { Val = m_dlcpStyleId }
            };
        }

        public Paragraph WriteParagraph(XElement dlcp)
        {
            if (dlcp.Element("SubmittedAt") != null)
            {
                if (m_movementRecords.Root.Attribute("MeetingID").Value == dlcp.Element("SubmittedAt").Value)
                {
                    return
                        WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                            dlcp.Element("ChangeProposalNumber").Value, 
                            m_newDlcpStyleId);
                }
                else
                {
                    return
                        WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                            dlcp.Element("ChangeProposalNumber").Value, 
                            m_dlcpStyleId);
                }
            }
            else
            {
                return WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                    dlcp.Element("ChangeProposalNumber").Value, 
                    m_dlcpStyleId);
            }
        }
    }
}
