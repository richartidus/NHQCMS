using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Maps an NHQC3S document object to the database
    /// </summary>
    internal class Nhqc3sDocumentModelMap : EntityTypeConfiguration<Nhqc3sDocument>
    {
        public Nhqc3sDocumentModelMap()
        {
            ToTable("Nhqc3sDocument");
            HasRequired(document => document.Branch);
        }
    }
}
