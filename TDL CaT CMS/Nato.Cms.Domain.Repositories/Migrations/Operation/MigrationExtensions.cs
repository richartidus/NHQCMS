using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Data.Entity.Migrations.Infrastructure;

namespace Nato.Cms.Domain.Repositories.Migrations.Operation
{
    /// <summary>
    /// Extension class containing extensions to the EF DbMigration class.
    /// </summary>
    /// <remarks>Taken from: http://romiller.com/2013/04/30/ef6-switching-identity-onoff-with-a-custom-migration-operation/ </remarks>
    public static class MigrationExtensions
    {
        /// <summary>
        /// Change the identity settings for a column.
        /// </summary>
        /// <param name="migration">Migration to carry out operation on</param>
        /// <param name="change">Option to switch on or off the identity</param>
        /// <param name="principalTable">Table of the column</param>
        /// <param name="principalColumn">Column to modify identity settings for</param>
        /// <returns>Wrapper containing identity change operation</returns>
        public static IdentityChangeOperationWrapper ChangeIdentity(
            this DbMigration migration,
            IdentityChange change,
            string principalTable,
            string principalColumn)
        {
            var operation = new ChangeIdentityOperation
            {
                Change = change,
                PrincipalTable = principalTable,
                PrincipalColumn = principalColumn,
                DependentColumns = new List<DependentColumn>()
            };

            ((IDbMigration)migration).AddOperation(operation);

            return new IdentityChangeOperationWrapper(operation);
        }

        /// <summary>
        /// Wrapper for the identity change operation
        /// </summary>
        public class IdentityChangeOperationWrapper
        {
            /// <summary>
            /// The operation being wrapped
            /// </summary>
            private ChangeIdentityOperation _operation;

            /// <summary>
            /// Initializes a new instance of the <see cref="IdentityChangeOperationWrapper"/> class.
            /// </summary>
            /// <param name="operation">Operation being wrapped</param>
            public IdentityChangeOperationWrapper(ChangeIdentityOperation operation)
            {
                _operation = operation;
            }

            /// <summary>
            /// Set dependant column
            /// </summary>
            /// <param name="table">Table containing dependant column</param>
            /// <param name="foreignKeyColumn">Name of dependant column</param>
            /// <returns>This wrapper class</returns>
            public IdentityChangeOperationWrapper WithDependentColumn(
                string table,
                string foreignKeyColumn)
            {
                _operation.DependentColumns.Add(
                    new DependentColumn
                    {
                        DependentTable = table,
                        ForeignKeyColumn = foreignKeyColumn
                    });

                return this;
            }
        }
    }
}
