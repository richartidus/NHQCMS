using System;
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

            var filesProcessed = 0;
            foreach (var databaseFile in databaseFiles)
            {
                var percentComplete = (((double)filesProcessed / databaseFiles.Count()) * 100);
                Output.WriteLine("\nVerifying database file ID {0} ({1}) [{2:F2}% complete]... ",
                    databaseFile.Id, databaseFile.FullFileName, percentComplete);

                if (databaseFile.Revision == null || databaseFile.Revision.Document == null)
                {
                    ConsoleHelpers.WriteWarningString(
                        "    > File has no associated revision and/or document and was not migrated.");
                }
                else
                {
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
                            draftRevisionFile.Context.Load(draftRevisionFile, file => file.Name);
                            draftRevisionFile.Context.ExecuteQuery();
                            ConsoleHelpers.WriteSuccessString("Draft was migrated successfully.");
                        }
                        catch (ServerException serverException)
                        {
                            ConsoleHelpers.WriteWarningString(string.Format(
                                "Unable to load draft. SharePoint exception: {0}", serverException.Message));
                        }

                        if (databaseFile.Revision.Status != RevisionStatus.Approved)
                        {
                            Output.Write("    > File not published, skipping published check.");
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
                            }
                            catch (ServerException serverException)
                            {
                                ConsoleHelpers.WriteWarningString(string.Format(
                                    "Unable to load published file. SharePoint exception: {0}", serverException.Message));

                                if (WasValidator.CanConvertFile(draftRevisionFile))
                                {
                                    Output.Write("    > File type supports PDF conversion, checking for published PDF... ");
                                    try
                                    {
                                        documentSharePointConnector.EnsurePdfPublished(databaseFile.Revision);
                                        ConsoleHelpers.WriteSuccessString("Found, database updated.");
                                    }
                                    catch (PublishedPdfNotFoundException exception)
                                    {
                                        ConsoleHelpers.WriteWarningString(string.Format(
                                            "PDF not found. Exception details: {0}", exception.Message));
                                    }
                                }
                            }
                        }
                    }
                    
                    filesProcessed++;
                }
            }

            //HtmlBuilder.Initialise();
            //Console.Write("Loading all database files... ");
            //var verificationResults = Repositories.GetRepository<File>().Get()
            //    .OrderBy(databaseFile => databaseFile.Id)
            //    .Select(databaseFile => new VerificationResult(databaseFile))
            //    .ToList();
            //ConsoleHelpers.WriteSuccessString("Done");

            //foreach (var verificationResult in verificationResults)
            //{
            //    Console.Write("Verifying existance of database file ID: {0} | Name: \"{1}\"... ",
            //        verificationResult.DatabaseFile.Id, verificationResult.DatabaseFile.FullFileName);

            //    verificationResult.Verify();

            //    ConsoleHelpers.WriteSuccessString("Done");
            //}

            //Console.Write("Writing results to HTML file... ");
            //HtmlBuilder.WriteLines(verificationResults);
            //HtmlBuilder.Close();
            //ConsoleHelpers.WriteSuccessString("Done");
        }
    }
}
