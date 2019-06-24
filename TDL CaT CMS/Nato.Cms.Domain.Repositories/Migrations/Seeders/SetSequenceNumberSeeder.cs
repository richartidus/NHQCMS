using System;
using System.Data.Entity;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Seeder that updates <see cref="Paper"/>s which have a null
    /// <see cref="Document.SequenceNumber"/> but should have one set.
    /// </summary>
    /// <remarks>This seeder should be deleted once it has been run against all databases.</remarks>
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
            if (DbContext.Set<Paper>().All(paper => paper.SequenceNumber == null))
            {
                using (var transaction = DbContext.Database.BeginTransaction())
                {
                    DeleteUnknownPapers();
                    FixBrokenPaperDocumentNumbers();
                    DbContext.SaveChanges();

                    SetSequenceNumbers();
                    MigrateChangeProposalNumbers();
                    DbContext.SaveChanges();

                    transaction.Commit();
                }
            }
        }

        /// <summary>
        /// Deletes papers that have been deemed as un-neccessary.
        /// </summary>
        private void DeleteUnknownPapers()
        {
            var paperIdsToDelete = new[] { 6761, 6918, 7960, 6672 };

            foreach (var paperIdToDelete in paperIdsToDelete)
            {
                var paperToDelete = DbContext.Set<Paper>().SingleOrDefault(paper => paper.Id == paperIdToDelete);
                if (paperToDelete != null)
                {
                    DbContext.Set<Paper>().Remove(paperToDelete);
                }
            }
        }

        /// <summary>
        /// Fixs paper document numbers which have an incorrect format and would break the seed.
        /// </summary>
        private void FixBrokenPaperDocumentNumbers()
        {
            var paperFixes = new[]
            {
                new { PaperId = 7978, NewTitle = "Data Link Migration Strategy", NewDocumentNumberBase = "TDL-ACT-M16-IP05" },
                new { PaperId = 7979, NewTitle = "Status Update TDL CaT XMLS - S13", NewDocumentNumberBase = "TDL-ACT-M16-PT01" },
                new { PaperId = 8002, NewTitle = "NCI Agency Status Update", NewDocumentNumberBase = "TDL-DLS-M16-PT02" },
                new { PaperId = 7987, NewTitle = "ITS Status Report", NewDocumentNumberBase = "TDL-DLS-M16-PT03" },
                new { PaperId = 7980, NewTitle = "Republishing DLS-M16-IP02-R1", NewDocumentNumberBase = "TDL-DLS-M16-IP03" },
                new { PaperId = 7994, NewTitle = "ACO-M16-WP01-ATDLP-5.01 Baseline", NewDocumentNumberBase = "TDL-DLS-M16-WP03" },
                new { PaperId = 7995, NewTitle = "Test-3", NewDocumentNumberBase = "TDL-DLS-M16-IP03" },
                new { PaperId = 7996, NewTitle = "CIS CaP Oct 16 Mtg TDL Cat Ldr Report", NewDocumentNumberBase = "TDL-DLS-M16-IP04" },
                new { PaperId = 7997, NewTitle = "TDL CaT Progress Report CIS CaP Mtg Oct 2016", NewDocumentNumberBase = "TDL-DLS-M16-IP05" },
                new { PaperId = 7998, NewTitle = "XMLS-M16-IP01-JREAP Task", NewDocumentNumberBase = "TDL-DLS-M16-IP07" },
                new { PaperId = 7999, NewTitle = "XMLS-M16-IP02-XMLS TEP update for 2017", NewDocumentNumberBase = "TDL-DLS-M16-IP09" },
                new { PaperId = 8000, NewTitle = "XMLS-M16-IP03-XMLS response to AI-15-24", NewDocumentNumberBase = "TDL-DLS-M16-IP10" },
                new { PaperId = 7981, NewTitle = "ESP POSITION ATDLP-5.22(A)(2) 1st Draft (AI 15_26)", NewDocumentNumberBase = "TDL-ESP-M16-WP01" },
                new { PaperId = 7976, NewTitle = "Anomalies noted during staffing of agreed DLCPs", NewDocumentNumberBase = "TDL-GBR-M16-WP06" },
                new { PaperId = 7977, NewTitle = "GBR-M16-WP07", NewDocumentNumberBase = "TDL-GBR-M16-WP07" },
                new { PaperId = 7991, NewTitle = "ML532 and Fundamental JREAP issues", NewDocumentNumberBase = "TDL-NLD-M16-WP02" },
                new { PaperId = 7992, NewTitle = "NLD response to AI 15-02", NewDocumentNumberBase = "TDL-NLD-M16-WP03" },
                new { PaperId = 7993, NewTitle = "NLD response to AI 15-04", NewDocumentNumberBase = "TDL-NLD-M16-WP04" },
                new { PaperId = 7982, NewTitle = "Technical facilities at TDL CaT meetings", NewDocumentNumberBase = "TDL-NLD-M16-WP05" },
                new { PaperId = 8001, NewTitle = "NLD Response to AI 15-11", NewDocumentNumberBase = "TDL-NLD-M16-IP02" },
                new { PaperId = 7989, NewTitle = "USA-M16-WP01-NLD approach to address stalled Technical Baselines (15_27)", NewDocumentNumberBase = "TDL-USA-M16-WP01" },
                new { PaperId = 7986, NewTitle = "USA Proposal to Host the 17th TDL CaT Meeting", NewDocumentNumberBase = "TDL-USA-M16-IP10" },
                new { PaperId = 7988, NewTitle = "Post 16th TDL CaT Meeting Documentation", NewDocumentNumberBase = "TDL-DLS-M17-WP01" },
                new { PaperId = 7984, NewTitle = "IP-Link 22 in NATO BMD", NewDocumentNumberBase = "TDL-DLS-M16-PT04" },
                new { PaperId = 6466, NewTitle = "CO response to GBR-M01-WP02-J12.4 Transactions and FRA-M01-WP01-FRA understandings on ACO-M55-WP01", NewDocumentNumberBase = "TDL-ACO-M02-WP01" }
            };

            foreach (var paperFix in paperFixes)
            {
                var paperToFix = DbContext.Set<Paper>().SingleOrDefault(paper => paper.Id == paperFix.PaperId);
                if (paperToFix != null)
                {
                    paperToFix.Title = paperFix.NewTitle;
                    paperToFix.DocumentNumberBase = paperFix.NewDocumentNumberBase;
                }
            }
        }

        /// <summary>
        /// Sets the sequence number on all Paper documents.
        /// </summary>
        private void SetSequenceNumbers()
        {
            foreach (var paperToSet in DbContext.Set<Paper>())
            {
                // Sequence number is last two characters of base document number.
                paperToSet.SequenceNumber = Convert.ToInt32(
                    paperToSet.DocumentNumberBase.Substring(paperToSet.DocumentNumberBase.Length - 2));
            }
        }

        /// <summary>
        /// Migrates existing Change Proposal sequence numbers to the new SequenceNumber property in Document.
        /// </summary>
        /// <remarks>
        /// Obsolete after removal of ChangeProposal.Number variable
        /// </remarks>
        private void MigrateChangeProposalNumbers()
        {
            foreach (var changeProposal in DbContext.Set<ChangeProposal>())
            {
                changeProposal.SequenceNumber = changeProposal.SequenceNumber;
                changeProposal.SequenceNumber = 0;
            }
        }
    }
}
