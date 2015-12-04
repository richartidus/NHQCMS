using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Maps an NHQC3S document object to the database
    /// </summary>
    class Nhqc3sDocumentModelMap : EntityTypeConfiguration<Nhqc3sDocument>
    {

        public Nhqc3sDocumentModelMap()
        {
            ToTable("Nhqc3sDocument");
            HasRequired(document => document.Branch);
        }
    }
}
