using System;
using System.Linq;
using DocumentMigrationTool.Common;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;

namespace DocumentMigrationTool.Verification
{
    class VerificationResult
    {
        private const string UNKNOWN_DISPLAY_TEXT = "UNKNOWN";

        public File DatabaseFile;

        public string DatabaseFileId = UNKNOWN_DISPLAY_TEXT;
        public string DatabaseFileName = UNKNOWN_DISPLAY_TEXT;
        public string AssociatedRevisionNumber = UNKNOWN_DISPLAY_TEXT;
        public string OriginatorName = UNKNOWN_DISPLAY_TEXT;
        public string OriginatorTypeName = UNKNOWN_DISPLAY_TEXT;
        public string SubmittedList = UNKNOWN_DISPLAY_TEXT;
        public string ConvertsToPdf = "No";
        public string MigrationDraftStatus = "NOT MIGRATED";
        public string MigrationPublishedStatus = "NOT MIGRATED";

        public VerificationResult(File databaseFile)
        {
            DatabaseFile = databaseFile;
        }

        public void Verify()
        {
            DatabaseFileId = DatabaseFile.Id.ToString();
            DatabaseFileName = DatabaseFile.FullFileName;

            if (DatabaseFile.Revision == null || DatabaseFile.Revision.Document == null)
            {
                AssociatedRevisionNumber = "FILE NOT ASSOCIATED WITH A REVISION AND/OR DOCUMENT. CANNOT BE MIGRATED.";
            }
            else
            {
                AssociatedRevisionNumber = DatabaseFile.Revision.DocumentNumberForRevision;
                OriginatorTypeName = SharePointDraftCreator.GetOwnerTypeContainerSiteTitle(DatabaseFile.Revision.Document.Originator.GetType());
                OriginatorName = DatabaseFile.Revision.Document.Originator.Name;
                SubmittedList = DatabaseFile.Revision.Document.SubmittedTo() + " Drafts";

                SharePoint.Context.Load(SharePoint.Context.Web.Webs);
                SharePoint.Context.ExecuteQuery();
                var ownerContainerTypeWeb = SharePoint.Context.Web.Webs.First(web => web.Title == OriginatorTypeName);
                var ownerDraftWeb = ownerContainerTypeWeb.Webs.First(web => web.Title == OriginatorName);
                var targetList = ownerDraftWeb.Lists.First(list => list.Title == SubmittedList);
            }

            Console.WriteLine("Expected draft list: {0} > {1} > {2}",
                OriginatorTypeName,
                OriginatorName,
                SubmittedList);
        }
    }
}
