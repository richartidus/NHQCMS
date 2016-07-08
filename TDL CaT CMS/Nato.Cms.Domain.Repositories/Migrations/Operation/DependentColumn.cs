namespace Nato.Cms.Domain.Repositories.Migrations.Operation
{
    /// <summary>
    /// Contains information about columns dependant on the column having identity switched on/off
    /// </summary>
    /// <remarks>Code taken from: http://romiller.com/2013/04/30/ef6-switching-identity-onoff-with-a-custom-migration-operation/ </remarks>
    public class DependentColumn
    {
        /// <summary>
        /// Gets or sets table dependant column is from.
        /// </summary>
        public string DependentTable { get; set; }

        /// <summary>
        /// Gets or sets dependant column.
        /// </summary>
        public string ForeignKeyColumn { get; set; }
    }
}
