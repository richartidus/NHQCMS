using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Mapping to db tables for <see cref="DataLinkCategory"/>
    /// </summary>
    internal class DataLinkCategoryMap : EntityTypeConfiguration<DataLinkCategory>
    {
        public DataLinkCategoryMap()
        {
            HasKey(c => c.Id);
            Property(c => c.Name).IsRequired();
        }
    }
}
