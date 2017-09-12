using System;
using System.Data.Entity;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Seeder that updates <see cref="Document"/>s which have a null
    /// <see cref="Document.SequenceNumber"/> but should have one set.
    /// </summary>
    internal class SetSequenceNumberSeeder : BaseSeeder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SetSequenceNumberSeeder"/> class.
        /// </summary>
        /// <param name="dbContext">Context to seed.</param>
        public SetSequenceNumberSeeder(DbContext dbContext)
            : base(dbContext)
        {
        }

        /// <summary>
        /// Perform the seed actions of the seeder.
        /// </summary>
        public override void Seed()
        {
            // Only run seed if there are no documents with a sequence number (if there are documents with a
            // sequence number set then the seed method has already been run against the database).
            if (DbContext.Set<Document>().Any(document => document.SequenceNumber != null) == false)
            {
                DeleteUnknownDocuments();
                FixBrokenDocumentNumbers();

                SetSequenceNumbers();
                DbContext.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes documents that have been deemed as un-neccessary.
        /// </summary>
        private void DeleteUnknownDocuments()
        {
            var documentIdsToDelete = new[] { 6761, 6918, 7960, 6672 };

            foreach (var documentIdToDelete in documentIdsToDelete)
            {
                var documentToDelete = DbContext.Set<Document>().Single(document => document.Id == documentIdToDelete);
                DbContext.Set<Document>().Remove(documentToDelete);
            }

            DbContext.SaveChanges();
        }

        /// <summary>
        /// Fixs document numbers which have an incorrect format and would break the seed.
        /// </summary>
        private void FixBrokenDocumentNumbers()
        {
            var documentFixes = new[]
            {
                new { DocumentId = 7978, NewTitle = "Data Link Migration Strategy", NewDocumentNumberBase = "TDL-ACT-M16-IP05" },
                new { DocumentId = 7979, NewTitle = "Status Update TDL CaT XMLS - S13", NewDocumentNumberBase = "TDL-ACT-M16-PT01" },
                new { DocumentId = 8002, NewTitle = "NCI Agency Status Update", NewDocumentNumberBase = "TDL-DLS-M16-PT02" },
                new { DocumentId = 7987, NewTitle = "ITS Status Report", NewDocumentNumberBase = "TDL-DLS-M16-PT03" },
                new { DocumentId = 7980, NewTitle = "Republishing DLS-M16-IP02-R1", NewDocumentNumberBase = "TDL-DLS-M16-IP03" },
                new { DocumentId = 7994, NewTitle = "ACO-M16-WP01-ATDLP-5.01 Baseline", NewDocumentNumberBase = "TDL-DLS-M16-WP03" },
                new { DocumentId = 7995, NewTitle = "Test-3", NewDocumentNumberBase = "TDL-DLS-M16-IP03" },
                new { DocumentId = 7996, NewTitle = "CIS CaP Oct 16 Mtg TDL Cat Ldr Report", NewDocumentNumberBase = "TDL-DLS-M16-IP04" },
                new { DocumentId = 7997, NewTitle = "TDL CaT Progress Report CIS CaP Mtg Oct 2016", NewDocumentNumberBase = "TDL-DLS-M16-IP05" },
                new { DocumentId = 7998, NewTitle = "XMLS-M16-IP01-JREAP Task", NewDocumentNumberBase = "TDL-DLS-M16-IP07" },
                new { DocumentId = 7999, NewTitle = "XMLS-M16-IP02-XMLS TEP update for 2017", NewDocumentNumberBase = "TDL-DLS-M16-IP09" },
                new { DocumentId = 8000, NewTitle = "XMLS-M16-IP03-XMLS response to AI-15-24", NewDocumentNumberBase = "TDL-DLS-M16-IP10" },
                new { DocumentId = 7981, NewTitle = "ESP POSITION ATDLP-5.22(A)(2) 1st Draft (AI 15_26)", NewDocumentNumberBase = "TDL-ESP-M16-WP01" },
                new { DocumentId = 7976, NewTitle = "Anomalies noted during staffing of agreed DLCPs", NewDocumentNumberBase = "TDL-GBR-M16-WP06" },
                new { DocumentId = 7977, NewTitle = "GBR-M16-WP07", NewDocumentNumberBase = "TDL-GBR-M16-WP07" },
                new { DocumentId = 7991, NewTitle = "ML532 and Fundamental JREAP issues", NewDocumentNumberBase = "TDL-NLD-M16-WP02" },
                new { DocumentId = 7992, NewTitle = "NLD response to AI 15-02", NewDocumentNumberBase = "TDL-NLD-M16-WP03" },
                new { DocumentId = 7993, NewTitle = "NLD response to AI 15-04", NewDocumentNumberBase = "TDL-NLD-M16-WP04" },
                new { DocumentId = 7982, NewTitle = "Technical facilities at TDL CaT meetings", NewDocumentNumberBase = "TDL-NLD-M16-WP05" },
                new { DocumentId = 8001, NewTitle = "NLD Response to AI 15-11", NewDocumentNumberBase = "TDL-NLD-M16-IP02" },
                new { DocumentId = 7989, NewTitle = "USA-M16-WP01-NLD approach to address stalled Technical Baselines (15_27)", NewDocumentNumberBase = "TDL-USA-M16-WP01" },
                new { DocumentId = 7986, NewTitle = "USA Proposal to Host the 17th TDL CaT Meeting", NewDocumentNumberBase = "TDL-USA-M16-IP10" },
                new { DocumentId = 7988, NewTitle = "Post 16th TDL CaT Meeting Documentation", NewDocumentNumberBase = "TDL-DLS-M17-WP01" },
                new { DocumentId = 7984, NewTitle = "IP-Link 22 in NATO BMD", NewDocumentNumberBase = "TDL-DLS-M16-PT04" },
                new { DocumentId = 6466, NewTitle = "CO response to GBR-M01-WP02-J12.4 Transactions and FRA-M01-WP01-FRA understandings on ACO-M55-WP01", NewDocumentNumberBase = "TDL-ACO-M02-WP01" }
            };

            foreach (var documentFix in documentFixes)
            {
                var documentToFix = DbContext.Set<Document>().Single(document => document.Id == documentFix.DocumentId);
                documentToFix.Title = documentFix.NewTitle;
                documentToFix.DocumentNumberBase = documentFix.NewDocumentNumberBase;
            }

            DbContext.SaveChanges();
        }

        /// <summary>
        /// Sets the sequence number on all Paper documents.
        /// </summary>
        private void SetSequenceNumbers()
        {
            foreach (var documentToSet in DbContext.Set<Paper>())
            {
                // Sequence number is last two characters of base document number.
                documentToSet.SequenceNumber = Convert.ToInt32(
                    documentToSet.DocumentNumberBase.Substring(documentToSet.DocumentNumberBase.Length - 2));
            }
        }
    }
}
