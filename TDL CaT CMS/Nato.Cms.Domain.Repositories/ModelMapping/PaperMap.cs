using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class PaperMap : EntityTypeConfiguration<Paper>
    {
        public PaperMap()
        {
            ToTable("Paper");
        }
    }
}
