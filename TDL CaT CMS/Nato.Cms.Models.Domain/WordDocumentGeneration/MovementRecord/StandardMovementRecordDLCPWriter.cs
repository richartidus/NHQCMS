using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Models.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Nato.Cms.Models.Domain.WordDocumentGeneration.MovementRecord
{
    public class StandardMovementRecordDLCPWriter : IMovementRecordDLCPWriter
    {
        private const string m_dlcpStyleId = "standardMrDlcp";

        public Style DlcpStyle()
        {
            return new Style() { StyleId = m_dlcpStyleId };
        }

        public Paragraph WriteParagraph(XElement dlcp)
        {
            return WordprocessingMLHelper.QuickParagraphCreateWithStyle(dlcp.Element("ChangeProposalNumber").Value, m_dlcpStyleId);
        }
    }
}
