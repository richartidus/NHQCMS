using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class PaperMap : EntityTypeConfiguration<Paper>
    {
        public PaperMap()
        {
            ToTable(nameof(Paper));
        }
    }
}
