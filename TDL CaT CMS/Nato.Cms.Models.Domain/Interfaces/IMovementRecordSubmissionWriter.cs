using System.Collections.Generic;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Nato.Cms.Models.Domain.Interfaces
{
    public interface IMovementRecordSubmissionWriter
    {
        Style SubmissionStyle();

        Style NewSubmissionStyle();

        List<Paragraph> WriteParagraph(IEnumerable<XElement> submissions);
    }
}
