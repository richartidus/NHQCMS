using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using DocumentMigrationTool.Common;
using Microsoft.SharePoint.Client;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Logging;
using Nato.Cms.SharePoint;
using File = Nato.Cms.Domain.Models.File;

namespace DocumentMigrationTool.Migration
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
                if (dbFile.DmtOnlyRevisionDraftFile == null)
                {
                    m_logDocumentsMigrated.WriteLine(
                        "Skipping DB File ID: {0} | Filename: {1} as already in system.",
                        dbFile.Id,
                        dbFile.FullFileName);
                    m_logDocumentsMigrated.Flush();

                    m_databaseFiles.Remove(dbFile);
                }
                else
                {
                    try
                    {
                        m_filesProcessedCounter++;
                        Output.WriteLine(
                            "Preparing to migrate document {0}/{1} ({2} => {3})...",
                            m_filesProcessedCounter,
                            totalDbFiles,
                            dbFile.Name,
                            dbFile.FullFileName);

                        var fileSystemFile =
                            m_fileSystemFiles.FirstOrDefault(file => Path.GetFileName(file) == dbFile.FullFileName);
                        if (fileSystemFile != null)
                        {
                            using (var fileStream = new FileStream(fileSystemFile, FileMode.Open, FileAccess.Read))
                            {
                                try
                                {
                                    var clientContext =
                                        new ClientContext(ConfigurationManager.AppSettings["SharePoint_Site_Url"])
                                        {
                                            AuthenticationMode = ClientAuthenticationMode.FormsAuthentication,
                                            FormsAuthenticationLoginInfo = SharePoint.GetFormsAuthenticationLoginInfo()
                                        };
                                    using (clientContext)
                                    {
                                        var sharePointDraftCreator = new SharePointDraftCreator(
                                            clientContext,
                                            new Mock<ILogger>().Object);

                                        sharePointDraftCreator.SaveDraftAndCheckIn(
                                            "Migration from CMDB.",
                                            dbFile.DmtOnlyRevisionDraftFile,
                                            fileStream,
                                            Repositories.GetRepository<FileType>()
                                                .GetFileTypeFromFileName(fileSystemFile));
                                        dbFile.Name =
                                            Path.GetFileNameWithoutExtension(
                                                SharePointFilenameValidator.GetValidSharePointFilename(
                                                    dbFile.FullFileName));
                                        Repositories.GetRepository<File>().Save(dbFile);
                                        ConsoleHelpers.WriteSuccessString(
                                            "--Document uploaded to draft location as " + dbFile.FullFileName);
                                    }
                                }
                                catch (ServerException serverException)
                                {
                                    if (serverException.ServerErrorCode == -2130575257)
                                    {
                                        ConsoleHelpers.WriteWarningString(
                                            string.Format("{0} draft already in SharePoint draft list.", fileSystemFile));
                                    }
                                    else
                                    {
                                        throw;
                                    }
                                }
                            }

                            if (dbFile.DmtOnlyRevisionDraftFile.Status == RevisionStatus.Approved)
                            {
                                var clientContext =
                                    new ClientContext(ConfigurationManager.AppSettings["SharePoint_Site_Url"])
                                    {
                                        AuthenticationMode = ClientAuthenticationMode.FormsAuthentication,
                                        FormsAuthenticationLoginInfo = SharePoint.GetFormsAuthenticationLoginInfo()
                                    };
                                using (clientContext)
                                {
                                    var documentSharePointConnector = new DocumentSharePointConnector(
                                        clientContext,
                                        Repositories.UnitOfWork,
                                        new Mock<ILogger>().Object);
                                    documentSharePointConnector.PublishDraft(dbFile.DmtOnlyRevisionDraftFile);
                                    ConsoleHelpers.WriteSuccessString("--Document published to group");
                                }
                            }
                            else
                            {
                                Output.WriteLine("--Document is draft not publishing to group.");
                            }

                            m_logDocumentsMigrated.WriteLine(
                                "DB File ID: {0} | Filename: {1}",
                                dbFile.Id,
                                dbFile.FullFileName);
                            m_logDocumentsMigrated.Flush();
                            m_databaseFiles.Remove(dbFile);
                            m_fileSystemFiles.Remove(fileSystemFile);
                        }
                        else
                        {
                            ConsoleHelpers.WriteWarningString("--No physical file found.");
                        }

                        CheckAndWriteIfFinished();
                    }
                    catch (Exception exception)
                    {
                        ConsoleHelpers.WriteWarningString(
                            string.Format(
                                "Error migrating DB File ID: {0}\n{1}",
                                dbFile.Id,
                                exception.Message));
                    }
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
                Output.WriteLine("--Finished processing file\n");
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
