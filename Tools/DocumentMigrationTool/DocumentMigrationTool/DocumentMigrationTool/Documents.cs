using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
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
        private static List<File> m_databaseFiles;
        private static int m_totalDatabaseFiles;
        private static List<string> m_fileSystemFiles;

        private static StreamWriter m_logDocumentsMigrated;
        private static StreamWriter m_logDocumentsLeftInDatabase;
        private static StreamWriter m_logDocumentsLeftInFileSystem;

        private static int m_filesProcessedCounter = 0;

        public static void MigrateAll()
        {
            ConsoleHelpers.WriteTitle("Migrating documents");

            var documentsRootFolder = ConfigurationManager.AppSettings["Documents_Root_Folder"];
            if (string.IsNullOrWhiteSpace(documentsRootFolder))
            {
                ConsoleHelpers.WriteWarningString("Document root folder not specified, skipping document migration.");
                return;
            }

            InitialiseLogs();

            m_databaseFiles = Repositories.GetRepository<File>().Get().OrderBy(file => file.FullFileName).ToList();
            m_totalDatabaseFiles = m_databaseFiles.Count; //Need to store separately, we modify the databaseFiles list so the count changes.
            m_fileSystemFiles = Directory.GetFiles(documentsRootFolder, "*.*", SearchOption.AllDirectories).ToList();

            var totalDbFiles = m_databaseFiles.Count();

            for (var dbFileIndex = totalDbFiles - 1; dbFileIndex >= 0; dbFileIndex--)
            {
                var dbFile = m_databaseFiles[dbFileIndex];

                try
                {
                    m_filesProcessedCounter++;
                    Output.Write("Preparing to migrate document {0}/{1} ({2})...", m_filesProcessedCounter, totalDbFiles,dbFile.Name);

                    var fileSystemFile =
                        m_fileSystemFiles.FirstOrDefault(file => Path.GetFileName(file) == dbFile.FullFileName);
                    if (fileSystemFile != null)
                    {
                        using (var fileStream = new FileStream(fileSystemFile, FileMode.Open, FileAccess.Read))
                        {
                            try
                            {
                                var sharePointDraftCreator = new SharePointDraftCreator(SharePoint.Context,
                                    dbFile.Revision,
                                    fileStream, Repositories.GetRepository<FileType>().GetFileTypeFromFileName(fileSystemFile));

                                sharePointDraftCreator.SaveDraftAndCheckIn("Migration from CMDB.");
                                Output.WriteLine("--Document uploaded to draft location");
                            }
                            catch (ServerException serverException)
                            {
                                if (serverException.ServerErrorCode == -2130575257)
                                {
                                    Output.WriteLine("{0} draft already in SharePoint draft list.", fileSystemFile);
                                }
                                else
                                {
                                    throw;
                                }
                            }
                        }

                        Output.Write("\r--Document uploaded to draft location");

                        if (dbFile.Revision.Status == RevisionStatus.Approved)
                        {
                            var documentSharePointConnector = new DocumentSharePointConnector(SharePoint.Context, Repositories.UnitOfWork,
                                new Mock<ILogger>().Object);
                            var publishSharePointFile = documentSharePointConnector.PublishDraft(dbFile.Revision);
                            Output.Write("\r--Document published to group");

                            if (WasValidator.CanConvertFile(publishSharePointFile))
                            {
                                dbFile.Type = Repositories.GetRepository<FileType>().GetPdf();
                                Repositories.GetRepository<File>().Save(dbFile);
                                Output.Write("\r--Document converted to PDF");
                            }
                            else
                            {
                                Output.Write("\r--Conversion to PDF not possible for file format");
                            }
                        }
                        else
                        {
                            Output.Write("\r--Document is draft not publishing to group.");
                        }

                        m_logDocumentsMigrated.WriteLine("DB File ID: {0} | Filename: {1}", dbFile.Id,
                            dbFile.FullFileName);
                        m_logDocumentsMigrated.Flush();
                        m_databaseFiles.Remove(dbFile);
                        m_fileSystemFiles.Remove(fileSystemFile);
                    }
                    else
                    {
                        Output.Write("\r--No physical file found.");
                    }

                    CheckAndWriteIfFinished();
                }
                catch (Exception exception)
                {
                    ConsoleHelpers.WriteWarningString(string.Format("\rError migrating DB File ID: {0}\n{1}", dbFile.Id,
                        exception.Message));
                }
            }

            LogRemainingDatabaseFiles();
            LogRemainingFileSystemFiles();
            
            CloseLogs();
        }

        private static void LogRemainingDatabaseFiles()
        {
            Output.WriteLine("{0} files in database could not be migrated.", m_databaseFiles.Count);
            Output.Write("Logging remaining database files... ");
            foreach (var remainingDbFile in m_databaseFiles)
            {
                m_logDocumentsLeftInDatabase.WriteLine("DB File ID: {0} | File Name: {1}", remainingDbFile.Id, remainingDbFile.FullFileName);
            }
            ConsoleHelpers.WriteSuccessString("Done");
        }

        private static void LogRemainingFileSystemFiles()
        {
            Output.WriteLine("{0} files on file system could not be migrated.", m_fileSystemFiles.Count);
            Output.Write("Logging remaining file system files... ");
            foreach (var remainingFileSystemFile in m_fileSystemFiles)
            {
                m_logDocumentsLeftInFileSystem.WriteLine("File: {0}", remainingFileSystemFile);
            }
            ConsoleHelpers.WriteSuccessString("Done");
        }

        private static void CheckAndWriteIfFinished()
        {
            if (m_filesProcessedCounter >= m_totalDatabaseFiles)
            {
                ConsoleHelpers.WriteSuccessString("Done");
                Output.WriteLine();
            }
            else
            {
                Output.Write("\r--Finished processing file\r");
            }
        }

        private static void InitialiseLogs()
        {
            Output.Write("Initialising document logs... ");

            m_logDocumentsMigrated = GetAutoFlushStreamWriter("Documents_Migrated");
            m_logDocumentsLeftInDatabase = GetAutoFlushStreamWriter("Documents_LeftInDatabase");
            m_logDocumentsLeftInFileSystem = GetAutoFlushStreamWriter("Documents_LeftInFileSystem");

            ConsoleHelpers.WriteSuccessString("Done");
        }

        private static StreamWriter GetAutoFlushStreamWriter(string logFileName)
        {
            return new StreamWriter(Output.GenerateLogFilename(logFileName))
            {
                AutoFlush = true
            };
        }

        private static void CloseLogs()
        {
            Output.Write("Closing document logs... ");

            m_logDocumentsMigrated.Close();
            m_logDocumentsLeftInDatabase.Close();
            m_logDocumentsLeftInFileSystem.Close();

            ConsoleHelpers.WriteSuccessString("Done");
        }
    }
}
