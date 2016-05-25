using System.Xml.Linq;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Nato.Cms.Domain.Models.Interfaces
{
    public interface IMovementRecordDLCPWriter
    {
        Style DlcpStyle();

        Style NewDlcpStyle();

        Paragraph WriteParagraph(XElement dlcp);
    }
}
