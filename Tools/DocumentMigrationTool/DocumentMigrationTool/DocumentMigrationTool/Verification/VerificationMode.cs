using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DocumentMigrationTool.Common;
using Microsoft.SharePoint.Client;
using Moq;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;
using File = Nato.Cms.Models.Domain.File;

namespace DocumentMigrationTool.Verification
{
    static class VerificationMode
    {
        public static void Run()
        {
            ConsoleHelpers.WriteTitle("Running in VERIFICATION mode");

            Output.Write("Loading all database files... ");
            var databaseFiles = Repositories.GetRepository<File>().Get()
                .OrderBy(databaseFile => databaseFile.Id);
            ConsoleHelpers.WriteSuccessString("Done");

            HtmlBuilder.Initialise();

            var filesProcessed = 0;
            foreach (var databaseFile in databaseFiles)
            {
                var percentComplete = (((double)filesProcessed / databaseFiles.Count()) * 100);
                Output.WriteLine("\nVerifying database file ID {0} ({1}) [{2:F2}% complete]... ",
                    databaseFile.Id, databaseFile.FullFileName, percentComplete);

                var result = new VerificationResult
                {
                    DatabaseFile = databaseFile,
                    DatabaseFileId = databaseFile.Id.ToString(),
                    DatabaseFileName = databaseFile.FullFileName
                };

                if (databaseFile.Revision == null || databaseFile.Revision.Document == null)
                {
                    ConsoleHelpers.WriteWarningString(
                        "    > File has no associated revision and/or document and was not migrated.");
                    result.AssociatedRevisionNumber = "NO ASSOCIATED REVISION";
                }
                else
                {
                    result.AssociatedRevisionNumber = databaseFile.Revision.DocumentNumberForRevision;
                    result.OriginatorName = databaseFile.Revision.Document.Originator.Name;
                    result.AssociatedRevisionStatus = databaseFile.Revision.Status.ToString();

                    Output.Write("    > Checking draft migrated... ");
                    var clientContext = new ClientContext(ConfigurationManager.AppSettings["SharePoint_Site_Url"])
                    {
                        AuthenticationMode = ClientAuthenticationMode.FormsAuthentication,
                        FormsAuthenticationLoginInfo = SharePoint.GetFormsAuthenticationLoginInfo()
                    };
                    using (clientContext)
                    {
                        var documentSharePointConnector = new DocumentSharePointConnector(clientContext, Repositories.UnitOfWork, new Mock<ILogger>().Object);
                        var draftRevisionFile = default(Microsoft.SharePoint.Client.File);

                        try
                        {
                            draftRevisionFile = documentSharePointConnector.GetDraftRevisionFile(databaseFile.Revision);
                            draftRevisionFile.Context.Load(draftRevisionFile, file => file.Title, file => file.Name);
                            draftRevisionFile.Context.ExecuteQuery();
                            ConsoleHelpers.WriteSuccessString("Draft was migrated successfully.");
                            result.MigrationDraftStatus = "Was migrated";
                        }
                        catch (ServerException serverException)
                        {
                            ConsoleHelpers.WriteWarningString(string.Format(
                                "Unable to load draft. SharePoint exception: {0}", serverException.Message));
                            result.MigrationDraftStatus = "Was not migrated";
                        }

                        if (databaseFile.Revision.Status != RevisionStatus.Approved)
                        {
                            Output.Write("    > File not published, skipping published check.");
                            result.ConvertsToPdf = "N/A";
                            result.MigrationPublishedStatus = "N/A";
                        }
                        else
                        {
                            Output.Write("    > Checking draft was published... ");

                            try
                            {
                                var publishedFile = documentSharePointConnector.GetPublishedRevisionFile(databaseFile.Revision);
                                publishedFile.Context.Load(publishedFile, file => file.Title);
                                publishedFile.Context.ExecuteQuery();
                                ConsoleHelpers.WriteSuccessString("Draft was published successfully.");
                                result.ConvertsToPdf = "N/A";
                                result.MigrationPublishedStatus = "Was migrated";
                            }
                            catch (ServerException serverException)
                            {
                                ConsoleHelpers.WriteWarningString(string.Format(
                                    "Unable to load published file. SharePoint exception: {0}", serverException.Message));

                                try
                                {
                                    if (WasValidator.CanConvertFile(draftRevisionFile))
                                    {
                                        result.ConvertsToPdf = "Yes";
                                        Output.Write(
                                            "    > File type supports PDF conversion, checking for published PDF... ");
                                        try
                                        {
                                            documentSharePointConnector.EnsurePdfPublished(databaseFile.Revision);
                                            ConsoleHelpers.WriteSuccessString("Found, database updated.");
                                            result.MigrationPublishedStatus = "Updated database to PDF";
                                        }
                                        catch (PublishedPdfNotFoundException exception)
                                        {
                                            ConsoleHelpers.WriteWarningString(string.Format(
                                                "PDF not found. Exception details: {0}", exception.Message));
                                            result.MigrationPublishedStatus = "Was not migrated";
                                        }
                                    }
                                    else
                                    {
                                        result.ConvertsToPdf = "No";
                                        result.MigrationPublishedStatus = "Was not migrated";
                                    }
                                }
                                catch (PropertyOrFieldNotInitializedException)
                                {
                                    Output.WriteLine("    > No draft file. Not checking for PDF.");
                                    result.MigrationPublishedStatus = "Was not migrated";
                                }
                            }
                        }
                    }

                    HtmlBuilder.WriteLine(result);
                    filesProcessed++;
                }
            }

            HtmlBuilder.Close();
        }
    }
}
