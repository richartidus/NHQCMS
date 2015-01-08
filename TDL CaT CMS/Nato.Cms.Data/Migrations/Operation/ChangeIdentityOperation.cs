using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations.Model;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.Migrations.Operation
{
    /// <summary>
    /// Migration operation that either switches on/off the identity for a column
    /// </summary>
    /// <remarks>Code taken from: http://romiller.com/2013/04/30/ef6-switching-identity-onoff-with-a-custom-migration-operation/ </remarks>
    public class ChangeIdentityOperation : MigrationOperation
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public ChangeIdentityOperation()
            : base(null)
        { }

        /// <summary>
        /// Sets whether to switch identity on or off
        /// </summary>
        public IdentityChange Change { get; set; }

        /// <summary>
        /// Table to targert
        /// </summary>
        public string PrincipalTable { get; set; }

        /// <summary>
        /// Column to target
        /// </summary>
        public string PrincipalColumn { get; set; }
        
        /// <summary>
        /// Tables that the column change will affect
        /// </summary>
        public List<DependentColumn> DependentColumns { get; set; }

        /// <summary>
        /// Is the change to the database destructive
        /// </summary>
        public override bool IsDestructiveChange
        {
            get { return false; }
        }
    }

    /// <summary>
    ///  Informatio about whether to switch on/off an identity column
    /// </summary>
    /// <remarks>Code taken from: http://romiller.com/2013/04/30/ef6-switching-identity-onoff-with-a-custom-migration-operation/ </remarks>
    public enum IdentityChange
    {
        /// <summary>
        /// Switches Identity on for column
        /// </summary>
        SwitchIdentityOn,
        
        /// <summary>
        /// Switches identity off for column
        /// </summary>
        SwitchIdentityOff
    }

    /// <summary>
    /// Contains information about columns dependant on the column having identity switched on/off
    /// </summary>
    /// <remarks>Code taken from: http://romiller.com/2013/04/30/ef6-switching-identity-onoff-with-a-custom-migration-operation/ </remarks>
    public class DependentColumn
    {
        /// <summary>
        /// Table depenant column is from
        /// </summary>
        public string DependentTable { get; set; }

        /// <summary>
        /// Dependant column
        /// </summary>
        public string ForeignKeyColumn { get; set; }
    }
}
