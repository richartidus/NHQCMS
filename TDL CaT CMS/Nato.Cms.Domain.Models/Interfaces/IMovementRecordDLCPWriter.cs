using System.Xml.Linq;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Nato.Cms.Models.Domain.Interfaces
{
    public interface IMovementRecordDLCPWriter
    {
        Style DlcpStyle();

        Style NewDlcpStyle();

        Paragraph WriteParagraph(XElement dlcp);
    }
}
