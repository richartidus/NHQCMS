using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DocumentMigrationTool.Common;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.SharePoint.Exceptions;

namespace DocumentMigrationTool.Migration
{
    static class SharePointSites
    {
        public static void CreateSites()
        {
            var topLevelSites = CreateContainerSites();

            CreateSitesForType<Nation>(topLevelSites.First(web => web.Title == "Nations"),
                Nato.Cms.SharePoint.SharePointSiteDefinitions.CONFIGURATION_SITE_COLLECTION);
            CreateSitesForType<NatoBody>(topLevelSites.First(web => web.Title == "NATO Bodies"),
                Nato.Cms.SharePoint.SharePointSiteDefinitions.CONFIGURATION_SITE_COLLECTION);
            CreateSitesForType<SupportStaff>(topLevelSites.First(web => web.Title == "Support Staffs"),
                Nato.Cms.SharePoint.SharePointSiteDefinitions.CONFIGURATION_SITE_COLLECTION);
            CreateSitesForType<Nato.Cms.Domain.Models.Group>(topLevelSites.First(web => web.Title == "Groups"),
                Nato.Cms.SharePoint.SharePointSiteDefinitions.CONFIGURATION_GROUP_SITE);
        }

        private static List<Web> CreateContainerSites()
        {
            ConsoleHelpers.WriteTitle("Creating top-level container sites");

            var containerSiteNames = new[] { "Nations", "NATO Bodies", "Support Staffs", "Groups" };

            var containerSites = new List<Web>();
            SharePoint.Load(SharePoint.Context.Web.Webs);

            foreach (var containerSiteName in containerSiteNames)
            {
                try
                {
                    Output.Write("Creating container site \"{0}\"... ", containerSiteName);

                    if (SharePoint.Context.Web.Webs.Any(web => web.Title == containerSiteName))
                    {
                        throw new SharePointSiteExistsException(string.Format("Container site {0} already exists.", containerSiteName));
                    }

                    var webCreationInformation = new WebCreationInformation()
                    {
                        Title = containerSiteName,
                        Description =
                            string.Format("Container site for {0} within the NATO CMS application.", containerSiteName),
                        WebTemplate = Nato.Cms.SharePoint.SharePointSiteDefinitions.CONFIGURATION_SITE_COLLECTION,
                        Url = GetUrlOfString(containerSiteName),
                        UseSamePermissionsAsParentSite = true
                    };

                    var resultingWeb = SharePoint.Context.Web.Webs.Add(webCreationInformation);
                    SharePoint.Context.ExecuteQuery();

                    if (resultingWeb == null)
                    {
                        throw new Exception(string.Format("Unable to create container site '{0}'.", containerSiteName));
                    }

                    containerSites.Add(resultingWeb);
                    ConsoleHelpers.WriteSuccessString("Done");
                }
                catch (SharePointSiteExistsException)
                {
                    ConsoleHelpers.WriteWarningString("Already exists");
                    var existingSite = SharePoint.Context.Web.Webs.FirstOrDefault(web => web.Title == containerSiteName);
                    SharePoint.Context.Load(existingSite);
                    SharePoint.Context.ExecuteQuery();
                    containerSites.Add(SharePoint.Context.Web.Webs.FirstOrDefault(web => web.Title == containerSiteName));
                }
            }

            return containerSites;
        }

        private static void CreateSitesForType<T>(Web containerWeb, string webTemplateName) where T : DataStoreEntityBase
        {
            var typeName = typeof(T).Name;
            ConsoleHelpers.WriteTitle(string.Format("Creating {0} sites", typeName));

            Output.Write("Getting all {0} entities from CMS DB... ", typeName);
            var entities = Repositories.GetRepository<T>().Get();
            ConsoleHelpers.WriteSuccessString("Done");

            Output.Write("Loading existing {0} sites... ", typeName);
            SharePoint.Load(containerWeb.Webs);
            ConsoleHelpers.WriteSuccessString("Done");

            foreach (var entity in entities)
            {
                try
                {
                    Output.Write("Creating {0} site \"{1}\"... ", typeName, entity.ToString());

                    if (containerWeb.Webs.Any(web => web.Title == entity.ToString()))
                    {
                        throw new SharePointSiteExistsException(string.Format("{0} site {1} already exists.", typeName, entity));
                    }

                    var webCreationInformation = new WebCreationInformation
                    {
                        Title = entity.ToString(),
                        Description = string.Format("Site for {0} draft documents within the NATO CMS application.", entity),
                        WebTemplate = webTemplateName,
                        Url = GetUrlOfString(entity.ToString()),
                        UseSamePermissionsAsParentSite = true
                    };

                    var resultingWeb = containerWeb.Webs.Add(webCreationInformation);
                    SharePoint.Context.ExecuteQuery();

                    if (resultingWeb == null)
                    {
                        throw new Exception(string.Format("Unable to create nation site '{0}'.", entity));
                    }

                    ConsoleHelpers.WriteSuccessString("Done");
                }
                catch (SharePointSiteExistsException)
                {
                    ConsoleHelpers.WriteWarningString("Already exists");
                }
            }
        }

        private static string GetUrlOfString(string str)
        {
            return HttpUtility.UrlEncode(str.Replace(' ', '_').Replace('&', '_').Replace('/', '_'));
        }
    }
}
