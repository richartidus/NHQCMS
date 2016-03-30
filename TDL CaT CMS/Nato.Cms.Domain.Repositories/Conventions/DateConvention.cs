using System;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;

namespace Nato.Cms.Domain.Repositories.Conventions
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
            Properties<DateTime>()
                .Where(
                    x => x.GetCustomAttributes(false).OfType<DataTypeAttribute>().Any(a => a.DataType == DataType.Date))
                .Configure(c => c.HasColumnType("date"));
        }
    }
}
