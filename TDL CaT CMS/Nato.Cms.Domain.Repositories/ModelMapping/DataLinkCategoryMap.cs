using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Mapping to db tables for <see cref="DataLinkCategory"/>
    /// </summary>
    internal class DataLinkCategoryMap : EntityTypeConfiguration<DataLinkCategory>
    {
        public DataLinkCategoryMap()
        {
            ToTable(nameof(DataLinkCategory));

            HasKey(c => c.Id);
            Property(c => c.Name).IsRequired();
        }
    }
}
