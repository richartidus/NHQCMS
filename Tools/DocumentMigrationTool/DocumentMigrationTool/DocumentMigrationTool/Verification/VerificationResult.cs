using Nato.Cms.Domain.Models;

namespace DocumentMigrationTool.Verification
{
    class VerificationResult
    {
        private const string UNKNOWN_DISPLAY_TEXT = "UNKNOWN";

        public File DatabaseFile;

        public string DatabaseFileId = UNKNOWN_DISPLAY_TEXT;
        public string DatabaseFileName = UNKNOWN_DISPLAY_TEXT;
        public string AssociatedRevisionNumber = UNKNOWN_DISPLAY_TEXT;
        public string AssociatedRevisionStatus = UNKNOWN_DISPLAY_TEXT;
        public string OriginatorName = UNKNOWN_DISPLAY_TEXT;
        public string ConvertsToPdf = UNKNOWN_DISPLAY_TEXT;
        public string MigrationDraftStatus = UNKNOWN_DISPLAY_TEXT;
        public string MigrationPublishedStatus = UNKNOWN_DISPLAY_TEXT;
    }
}
