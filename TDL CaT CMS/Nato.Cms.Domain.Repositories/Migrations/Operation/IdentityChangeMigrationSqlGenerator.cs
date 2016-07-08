using System.Data.Entity.Migrations.Builders;
using System.Data.Entity.Migrations.Model;
using System.Data.Entity.SqlServer;

namespace Nato.Cms.Domain.Repositories.Migrations.Operation
{
    /// <summary>
    /// SQL generator for the Identity change operation.
    /// </summary>
    /// <remarks>Taken from http://romiller.com/2013/04/30/ef6-switching-identity-onoff-with-a-custom-migration-operation/ </remarks>
    internal class IdentityChangeMigrationSqlGenerator : SqlServerMigrationSqlGenerator
    {
        /// <summary>
        /// Generate SQL for migration operation.
        /// </summary>
        /// <param name="migrationOperation">The migration operation.</param>
        protected override void Generate(MigrationOperation migrationOperation)
        {
            var operation = migrationOperation as ChangeIdentityOperation;

            // Ensure operation is change identity operation
            if (operation != null)
            {
                var tempPrincipalColumnName = "old_" + operation.PrincipalColumn;

                // 1. Drop all foreign key constraints that point to the primary key we are changing
                DropDependantForgeignKeys(operation);

                // 2. Drop the primary key constraint
                Generate(new DropPrimaryKeyOperation { Table = operation.PrincipalTable });

                // 3. Rename the existing column (so that we can re-create the foreign key relationships later)
                Generate(
                    new RenameColumnOperation(
                        operation.PrincipalTable,
                        operation.PrincipalColumn,
                        tempPrincipalColumnName));

                // 4. Add the new primary key column with the new identity setting
                Generate(
                    new AddColumnOperation(
                        operation.PrincipalTable,
                        new ColumnBuilder().Int(
                            name: operation.PrincipalColumn,
                            nullable: false,
                            identity: operation.Change == IdentityChange.SwitchIdentityOn)));

                var objectNameBracketer = new SqlServerObjectIdentifierBracketer();

                // 5. Update existing data so that previous foreign key relationships remain
                if (operation.Change == IdentityChange.SwitchIdentityOn)
                {
                    // If the new column is an identity column we need to update all
                    // foreign key columns with the new values
                    foreach (var item in operation.DependentColumns)
                    {
                        var bracketedDependentTableName = objectNameBracketer.BracketName(item.DependentTable);
                        Generate(
                            new SqlOperation(
                                "UPDATE " + bracketedDependentTableName +
                                " SET " + item.ForeignKeyColumn +
                                " = (SELECT TOP 1 " + operation.PrincipalColumn +
                                " FROM " + operation.PrincipalTable +
                                " WHERE " + tempPrincipalColumnName + " = " + bracketedDependentTableName + "." +
                                item.ForeignKeyColumn + ")"));
                    }
                }
                else
                {
                    // If the new column doesn't have identity on then we can copy the old
                    // values from the previous identity column
                    Generate(
                        new SqlOperation(
                            "UPDATE " + operation.PrincipalTable +
                            " SET " + operation.PrincipalColumn + " = " + tempPrincipalColumnName + ";"));
                }

                // 6. Drop old primary key column
                Generate(
                    new DropColumnOperation(
                        operation.PrincipalTable,
                        tempPrincipalColumnName));

                // 7. Add primary key constraint
                Generate(
                    new AddPrimaryKeyOperation
                    {
                        Table = operation.PrincipalTable,
                        Columns =
                        {
                            operation.PrincipalColumn
                        }
                    });

                // 8. Add back foreign key constraints
                ReinstateForeignKeyContraints(operation);
            }
        }

        /// <summary>
        /// Reinstates the foreign key constraints.
        /// </summary>
        /// <param name="operation">The change identity operation.</param>
        private void ReinstateForeignKeyContraints(ChangeIdentityOperation operation)
        {
            foreach (var item in operation.DependentColumns)
            {
                Generate(
                    new AddForeignKeyOperation
                    {
                        DependentTable = item.DependentTable,
                        DependentColumns =
                        {
                            item.ForeignKeyColumn
                        },
                        PrincipalTable = operation.PrincipalTable,
                        PrincipalColumns =
                        {
                            operation.PrincipalColumn
                        }
                    });
            }
        }

        /// <summary>
        /// Drops the foreign constraint of the dependant columns.
        /// </summary>
        /// <param name="operation">The change identity operation.</param>
        private void DropDependantForgeignKeys(ChangeIdentityOperation operation)
        {
            foreach (var item in operation.DependentColumns)
            {
                Generate(
                    new DropForeignKeyOperation
                    {
                        DependentTable = item.DependentTable,
                        PrincipalTable = operation.PrincipalTable,
                        DependentColumns =
                        {
                            item.ForeignKeyColumn
                        }
                    });
            }
        }
    }
}
