using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
{
    class ChangeProposalGroupMapping : EntityTypeConfiguration<ChangeProposalGroupBase>
    {
        public ChangeProposalGroupMapping()
        {
            ToTable("ChangeProposalGroup");
            HasKey(g => g.Id);
            Property(g => g.Number).IsRequired();

            HasRequired(g => g.Group);

            HasMany(g => g.ChangeProposals)
                .WithOptional(cp=>cp.ChangeProposalGroup);

            HasMany(g => g.CommentSheets)
                .WithOptional();


        }
    }
}
