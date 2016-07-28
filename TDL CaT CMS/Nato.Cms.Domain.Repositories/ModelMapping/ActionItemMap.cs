using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Configures the mapping between the <see cref="ActionItem"/> domain object and the database.
    /// </summary>
    internal class ActionItemMap : EntityTypeConfiguration<ActionItem>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ActionItemMap"/> class.
        /// </summary>
        public ActionItemMap()
        {
            ToTable("ActionItem");

            HasRequired(actionItem => actionItem.Report);

            Property(actionItem => actionItem.ReportId)
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(
                        new IndexAttribute("ix_actionitem_report_number_unique", 1) { IsUnique = true }));

            Property(actionItem => actionItem.Number)
                .IsRequired()
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(
                        new IndexAttribute("ix_actionitem_report_number_unique", 2) { IsUnique = true }));

            Property(actionItem => actionItem.Action)
                .IsRequired();

            Property(actionItem => actionItem.Deadline)
                .IsRequired();

            Property(actionItem => actionItem.SilentProcedure)
                .IsRequired();

            Property(actionItem => actionItem.Status)
                .IsRequired();
        }
    }
}
