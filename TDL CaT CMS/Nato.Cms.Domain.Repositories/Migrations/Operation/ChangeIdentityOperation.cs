using System.Collections.Generic;
using System.Data.Entity.Migrations.Model;

namespace Nato.Cms.Domain.Repositories.Migrations.Operation
{
    /// <summary>
    /// Information about whether to switch on/off an identity column.
    /// </summary>
    /// <remarks>Code taken from: http://romiller.com/2013/04/30/ef6-switching-identity-onoff-with-a-custom-migration-operation/ </remarks>
    public enum IdentityChange
    {
        /// <summary>
        /// Switches Identity on for column.
        /// </summary>
        SwitchIdentityOn,

        /// <summary>
        /// Switches identity off for column.
        /// </summary>
        SwitchIdentityOff
    }

    /// <summary>
    /// Migration operation that either switches on/off the identity for a column.
    /// </summary>
    /// <remarks>Code taken from: http://romiller.com/2013/04/30/ef6-switching-identity-onoff-with-a-custom-migration-operation/ </remarks>
    public class ChangeIdentityOperation : MigrationOperation
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeIdentityOperation"/> class.
        /// </summary>
        public ChangeIdentityOperation()
            : base(null)
        {
        }

        /// <summary>
        /// Gets or sets whether to switch identity on or off.
        /// </summary>
        public IdentityChange Change { get; set; }

        /// <summary>
        /// Gets or sets table to target.
        /// </summary>
        public string PrincipalTable { get; set; }

        /// <summary>
        /// Gets or sets column to target.
        /// </summary>
        public string PrincipalColumn { get; set; }

        /// <summary>
        /// Gets or sets tables that the column change will affect.
        /// </summary>
        public List<DependentColumn> DependentColumns { get; set; }

        /// <summary>
        /// Gets a value indicating whether is the change to the database destructive.
        /// </summary>
        public override bool IsDestructiveChange => false;
    }
}
