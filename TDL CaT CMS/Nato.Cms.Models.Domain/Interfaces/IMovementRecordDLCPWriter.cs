using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Nato.Cms.Models.Domain.Interfaces
{
    public interface IMovementRecordDLCPWriter
    {
        Style DlcpStyle();
        Style NewDlcpStyle();
        Paragraph WriteParagraph(XElement dlcp);
    }
}
