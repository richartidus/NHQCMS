using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class ActionItemMap : EntityTypeConfiguration<ActionItem>
    {
        public ActionItemMap()
        {
            ToTable("ActionItem");

            HasRequired(actionItem => actionItem.Report);

            Property(actionItem => actionItem.ReportId)
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(
                        new IndexAttribute("ix_actionitem_report_actionitemnumber_unique", 1) { IsUnique = true }));

            Property(actionItem => actionItem.ActionItemNumber)
                .IsRequired()
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(
                        new IndexAttribute("ix_actionitem_report_actionitemnumber_unique", 2) { IsUnique = true }));
        }
    }
}
