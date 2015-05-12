using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Nato.Cms.Models.Domain.Interfaces
{
    public interface IMovementRecordSubmissionWriter
    {
        Style SubmissionStyle();
        Style NewSubmissionStyle();
        List<Paragraph> WriteParagraph(IEnumerable<XElement> submissions);
    }
}
