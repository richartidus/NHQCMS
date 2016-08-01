using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class ActionItemActioneeMap : EntityTypeConfiguration<ActionItemActionee>
    {
        public ActionItemActioneeMap()
        {
            ToTable("ActionItemActionee");

            HasRequired(actionItemActionee => actionItemActionee.ActionItem);
            HasRequired(actionItemActionee => actionItemActionee.Actionee);

            Property(actionItemActionee => actionItemActionee.ActionItemId)
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("ix_actionitemactionee_actionitem_actionee_unique", 1)
                    {
                        IsUnique = true
                    }));

            Property(actionItemActionee => actionItemActionee.ActioneeId)
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("ix_actionitemactionee_actionitem_actionee_unique", 2)
                    {
                        IsUnique = true
                    }));

            Property(actionItemActionee => actionItemActionee.InclusionType)
                .IsRequired();
        }
    }
}
