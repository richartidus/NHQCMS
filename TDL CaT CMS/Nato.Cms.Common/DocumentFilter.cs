using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Common
{
    public static class DocumentFilter
    {
        public static IEnumerable<DocumentFile> FilterDocumentsList(int? docTypeId, int? configItemId, int? meetingId, int? classificationId, List<DocumentFile> files,DateTime? startDate
            ,DateTime? endDate, out int maxCount)
        {
            List<DocumentFile> tempfiles;
            if (docTypeId != null)
            {
                tempfiles = files.Where(f => f.DocTypeId.Equals(docTypeId)).ToList();
                files = tempfiles;
            }
            if (configItemId != null)
            {
                tempfiles = files.Where(f => f.ConfigItemId.Equals(configItemId)).ToList();
                files = tempfiles;
            }
            if (meetingId != null)
            {
                tempfiles = files.Where(f => f.MeetingId.Equals(meetingId)).ToList();
                files = tempfiles;
            }
            if (classificationId != null)
            {
                tempfiles = files.Where(f => f.ClassificationId.Equals(classificationId)).ToList();
                files = tempfiles;
            }
            if (startDate != null)
            {
                tempfiles = files.Where(f => f.UploadedTime >= startDate).ToList();
                files = tempfiles;
            }
            if (endDate != null)
            {
                tempfiles = files.Where(f => f.UploadedTime <= endDate).ToList();
                files = tempfiles;
            }
            maxCount = files.Count();
            return files;
        }
    }
}
