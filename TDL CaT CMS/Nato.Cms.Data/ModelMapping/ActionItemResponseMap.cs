using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    public class ActionItemResponseMap : EntityTypeConfiguration<ActionItemResponse>
    {
        public ActionItemResponseMap()
        {
            this.ToTable("ActionItemResponse");
            this.HasKey(actionItemResponse => actionItemResponse.Id);
        }
    }
}
