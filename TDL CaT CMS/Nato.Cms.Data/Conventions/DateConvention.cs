using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.Conventions
{
    /// <summary>
    /// Convention for handling entities which have the DataType set to date.
    /// </summary>
    public class DateConvention : Convention
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public DateConvention()
        {
            this.Properties<DateTime>()
                .Where(x => x.GetCustomAttributes(false).OfType<DataTypeAttribute>().Any(a => a.DataType == DataType.Date))
            .Configure(c => c.HasColumnType("date"));
        }
    }
}
