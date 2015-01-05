using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Common
{
    public static class DocumentFilter
    {
        public static IEnumerable<DocumentFile> FilterDocumentsList(int? docTypeId, int? configItemId, int? meetingId, int? classificationId, IEnumerable<DocumentFile> files, out int maxCount)
        {
            IEnumerable<DocumentFile> tempfiles;
            if (docTypeId != null)
            {
                tempfiles = files.Where(f => f.DocTypeId.Equals(docTypeId));
                files = tempfiles;
            }
            if (configItemId != null)
            {
                tempfiles = files.Where(f => f.ConfigItemId.Equals(configItemId));
                files = tempfiles;
            }
            if (meetingId != null)
            {
                tempfiles = files.Where(f => f.MeetingId.Equals(meetingId));
                files = tempfiles;
            }
            if (classificationId != null)
            {
                tempfiles = files.Where(f => f.ClassificationId.Equals(classificationId));
                files = tempfiles;
            }
            maxCount = files.Count();
            return files;
        }
    }
}
