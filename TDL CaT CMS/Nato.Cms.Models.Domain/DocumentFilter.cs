using System;
using System.Collections.Generic;

namespace Nato.Cms.Models.Domain
{
    public static class DocumentFilter
    {
        public static IEnumerable<Revision> FilterDocumentsList(
            int? docTypeId, 
            int? configItemId, 
            int? meetingId, 
            int? classificationId, 
            List<Revision> files, 
            DateTime? startDate
            , 
            DateTime? endDate, 
            List<ChangeProposal> changeProposals, 
            out int maxCount)
        {
            // List<Revision> tempfiles;
            // if (docTypeId != null)
            // {
            // //tempfiles = files.Where(f => f.Document.DocTypeId.Equals(docTypeId)).ToList();
            // //files = tempfiles;
            // }
            // if (configItemId != null)
            // {
            // //tempfiles = (from fr in files join cp in changeProposals on fr.DocumentId equals cp.Id where cp.ConfigItemId.Equals(configItemId) select fr).ToList();
            // //files = tempfiles;
            // }
            // if (meetingId != null)
            // {
            // tempfiles = files.Where(f => f.MeetingId.Equals(meetingId)).ToList();
            // files = tempfiles;
            // }
            // if (classificationId != null)
            // {
            // tempfiles = files.Where(f => f.ClassificationId.Equals(classificationId)).ToList();
            // files = tempfiles;
            // }
            // if (startDate != null)
            // {
            // tempfiles = files.Where(f => f.File.UploadedDate >= startDate).ToList();
            // files = tempfiles;
            // }
            // if (endDate != null)
            // {
            // tempfiles = files.Where(f => f.File.UploadedDate <= endDate).ToList();
            // files = tempfiles;
            // }
            // maxCount = files.Count();
            // return files;
            throw new NotImplementedException();
        }
    }
}
