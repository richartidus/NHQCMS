using System;
using System.Data.Entity;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Seeder to set the DocumentPublishState on ImsDocuments.
    /// </summary>
    internal class SetDocumentPublishStateOnImsDocumentsSeeder : BaseSeeder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SetDocumentPublishStateOnImsDocumentsSeeder"/> class.
        /// </summary>
        /// <param name="dbContext">Database context to check.</param>
        public SetDocumentPublishStateOnImsDocumentsSeeder(DbContext dbContext)
            : base(dbContext)
        {
        }

        /// <summary>
        /// Perform the seed actions of the seeder.
        /// </summary>
        public override void Seed()
        {
            var imsDocuments = DbContext
                .Set<ImsDocument>()
                .ToList();

            foreach (var imsDocument in imsDocuments)
            {
                if (imsDocument.OnlyContainsDrafts
                    && !DbContext.Set<DgwmWorkflow>().Any(x => x.Document.Id == imsDocument.Id))
                {
                    imsDocument.DocumentState = DocumentPublishState.Unpublished;
                }
                else if (imsDocument.OnlyContainsDrafts
                    && DbContext.Set<DgwmWorkflow>().Any(x => x.Document.Id == imsDocument.Id))
                {
                    if (DbContext.Set<DgwmWorkflow>().SingleOrDefault(x => x.Document.Id == imsDocument.Id).State == DgwmWorkflowState.Closed && imsDocument.ActionType != ImsDocumentActionType.None)
                    {
                        if (imsDocument.EndOfCommentOrSilence > DateTime.UtcNow)
                        {
                            imsDocument.DocumentState = DocumentPublishState.PublishedForComments;
                        }
                    }
                    else if (DbContext.Set<DgwmWorkflow>().SingleOrDefault(x => x.Document.Id == imsDocument.Id).State == DgwmWorkflowState.Closed && imsDocument.ActionType == ImsDocumentActionType.None)
                    {
                        imsDocument.DocumentState = DocumentPublishState.AwaitingPublishing;
                    }
                }
                else if (!imsDocument.OnlyContainsDrafts)
                {
                    imsDocument.DocumentState = DocumentPublishState.Published;
                }
            }

            DbContext.SaveChanges();
        }
    }
}
