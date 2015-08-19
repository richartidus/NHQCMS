using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Threading;
using Microsoft.SharePoint.Client;
using Moq;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;
using File = Nato.Cms.Models.Domain.File;

namespace DocumentMigrationTool
{
    static class Documents
    {
        public static void MigrateAll()
        {
            ConsoleHelpers.WriteTitle("Migrating documents");

            var sharePointFileHandler = new SharePointFileHandler(SharePoint.Context);
            

            var documentsRootFolder = ConfigurationManager.AppSettings["Documents_Root_Folder"];

            var remainingDbFiles = Repositories.GetRepository<File>().Get().OrderBy(file => file.FullFileName);
            var remainingFileSystemDocuments = Directory.GetFiles(documentsRootFolder, "*.*", SearchOption.AllDirectories);

            var filesProcessedCounter = 0;
            var totalDbFiles = remainingDbFiles.Count();
            
            foreach (var dbFile in remainingDbFiles)
            {
                filesProcessedCounter++;
                Output.Write("Migrating document {0}/{1}... ", filesProcessedCounter, totalDbFiles);

                var fileSystemFile = remainingFileSystemDocuments.FirstOrDefault(file => Path.GetFileName(file) == dbFile.FullFileName);
                if (fileSystemFile != null)
                {
                    var fileStream = new FileStream(fileSystemFile, FileMode.Open, FileAccess.Read);
                    var sharePointDraftCreator = new SharePointDraftCreator(SharePoint.Context, dbFile.Revision, fileStream, Repositories.GetRepository<FileType>().GetDocx());
                    
                    try
                    {
                        sharePointDraftCreator.SaveDraftAndCheckIn("Migration from CMDB.");
                    }
                    catch (ServerException spException)
                    {
                        if (spException.ServerErrorCode != -2130575257)
                        {
                            throw;
                        }
                    }

                    if (dbFile.Revision.Status == RevisionStatus.Approved)
                    {
                        var documentSharePointConnector = new DocumentSharePointConnector(SharePoint.Context, new Mock<ILogger>().Object);
                        documentSharePointConnector.PublishDraft(dbFile.Revision);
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
        }
    }
}
