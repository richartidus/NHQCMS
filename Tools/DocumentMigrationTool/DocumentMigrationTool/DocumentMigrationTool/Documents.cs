using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Microsoft.SharePoint.Client;
using Moq;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Models.Domain;
using File = Nato.Cms.Models.Domain.File;

namespace DocumentMigrationTool
{
    static class Documents
    {
        public static void MigrateAll()
        {
            ConsoleHelpers.WriteTitle("Migrating documents");

            var documentsRootFolder = ConfigurationManager.AppSettings["Documents_Root_Folder"];

            var logDocumentsMigrated = new StreamWriter(Output.GenerateLogFilename("Documents_Migrated"));
            var logDocumentsLeftInDb = new StreamWriter(Output.GenerateLogFilename("Documents_LeftInDatabase"));
            var logDocumentsLeftInFileSystem = new StreamWriter(Output.GenerateLogFilename("Documents_LeftInFileSystem"));

            var remainingDbFiles = Repositories.GetRepository<File>().Get().OrderBy(file => file.FullFileName).ToList();
            var remainingFileSystemDocuments = Directory.GetFiles(documentsRootFolder, "*.*", SearchOption.AllDirectories).ToList();

            var filesProcessedCounter = 0;
            var totalDbFiles = remainingDbFiles.Count();

            for (var index = totalDbFiles - 1; index >= 0; index--)
            {
                var dbFile = remainingDbFiles[index];

                filesProcessedCounter++;
                Output.Write("Migrating document {0}/{1}... ", filesProcessedCounter, totalDbFiles);

                var fileSystemFile = remainingFileSystemDocuments.FirstOrDefault(file => Path.GetFileName(file) == dbFile.FullFileName);
                if (fileSystemFile != null)
                {
                    try
                    {
                        var fileStream = new FileStream(fileSystemFile, FileMode.Open, FileAccess.Read);
                        var sharePointDraftCreator = new SharePointDraftCreator(SharePoint.Context, dbFile.Revision, fileStream, Repositories.GetRepository<FileType>().GetDocx());

                        var migrated = false;
                        var published = false;

                        sharePointDraftCreator.SaveDraftAndCheckIn("Migration from CMDB.");
                        migrated = true;

                        if (dbFile.Revision.Status == RevisionStatus.Approved)
                        {
                            var documentSharePointConnector = new DocumentSharePointConnector(SharePoint.Context,
                                new Mock<ILogger>().Object);
                            documentSharePointConnector.PublishDraft(dbFile.Revision);
                        }
                        published = true;

                            logDocumentsMigrated.WriteLine("DB File ID: {0} | Filename: {1}", dbFile.Id, dbFile.FullFileName);
                            logDocumentsMigrated.Flush();
                            remainingDbFiles.Remove(dbFile);
                            remainingFileSystemDocuments.Remove(dbFile.FullFileName);
                        
                    }
                    catch (ServerException spException)
                    {
                        ConsoleHelpers.WriteWarningString(string.Format("Exception while migrating DB File ID: {0}\n{1}", dbFile.Id, spException.Message));
                    }
                }
                
                if (filesProcessedCounter >= totalDbFiles)
                {
                    ConsoleHelpers.WriteSuccessString("Done");
                }
                else
                {
                    Output.Write("\r");
                }
            }

            foreach (var remainingDbFile in remainingDbFiles)
            {
                logDocumentsLeftInDb.WriteLine("DB File ID: {0} | Expected file: {1}", remainingDbFile.Id, remainingDbFile.FullFileName);
            }
            logDocumentsLeftInDb.Flush();
            logDocumentsLeftInDb.Close();

            foreach (var remainingFileSystemFile in remainingFileSystemDocuments)
            {
                logDocumentsLeftInFileSystem.WriteLine("File not matched: {0}", remainingFileSystemFile);
            }
            logDocumentsLeftInFileSystem.Flush();
            logDocumentsLeftInFileSystem.Close();

            logDocumentsMigrated.Close();
        }
    }
}
