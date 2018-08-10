using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class ImsDocumentMap : EntityTypeConfiguration<ImsDocument>
    {
        public ImsDocumentMap()
        {
            ToTable(nameof(ImsDocument));

            HasKey(imsDocument => imsDocument.Id);
            HasMany(imsDocument => imsDocument.ActionOfficers)
                .WithMany()
                .Map(map =>
                {
                    map.MapRightKey("ActionOfficer_Id");
                    map.ToTable($"{nameof(ImsDocument)}{nameof(ImsDocument.ActionOfficers)}");
                });
            HasMany(imsDocument => imsDocument.DocumentComments);
        }
    }
}
