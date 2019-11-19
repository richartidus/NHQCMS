using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Interfaces;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for working with instances of <see cref="IPositionalEntity"/>.
    /// </summary>
    /// <typeparam name="TPositionalEntity">Type of the positional entity.</typeparam>
    public class PositionalEntityService<TPositionalEntity> : BaseDbEntityService<TPositionalEntity>
        where TPositionalEntity : DataStoreEntityBase, IPositionalEntity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PositionalEntityService{TEntity}"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public PositionalEntityService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Swaps the <see cref="IPositionalEntity.Position"/> values of two <see cref="IPositionalEntity"/> entities.
        /// </summary>
        /// <param name="entityA">First <see cref="IPositionalEntity"/> to swap.</param>
        /// <param name="entityB">Second <see cref="IPositionalEntity"/> to swap.</param>
        public void SwapPositions(TPositionalEntity entityA, TPositionalEntity entityB)
        {
            if (entityA == null)
            {
                throw new ArgumentNullException(nameof(entityA));
            }

            if (entityB == null)
            {
                throw new ArgumentNullException(nameof(entityB));
            }

            // Ensure entities are part of the same context.
            if (entityA.PositionContext?.Id != entityB.PositionContext?.Id)
            {
                throw new DifferentPositionContextException<TPositionalEntity>(entityA, entityB);
            }

            // Store the position of entity A since it will be overwritten with the position of entity B.
            var initialPositionEntityA = entityA.Position;

            // Swap the positions.
            entityA.Position = entityB.Position;
            entityB.Position = initialPositionEntityA;

            Save(entityA);
            Save(entityB);

            /*
            // Save the changes to the data store.
            using (var transaction = Repository.BeginTransaction())
            {
                Save(entityA);
                Save(entityB);

                transaction.Commit();
            }
            */
        }
    }
}
