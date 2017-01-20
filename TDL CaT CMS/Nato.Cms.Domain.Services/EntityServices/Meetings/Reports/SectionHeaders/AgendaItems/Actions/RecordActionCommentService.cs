using System;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// Service for working with <see cref="RecordActionComment"/>.
    /// </summary>
    public class RecordActionCommentService : PositionalEntityService<RecordActionComment>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionCommentService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        public RecordActionCommentService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Deletes an <see cref="RecordActionComment"/> from the data store.
        /// </summary>
        /// <param name="recordActionComment">Comment to delete.</param>
        public void Delete(RecordActionComment recordActionComment)
        {
            if (recordActionComment == null)
            {
                throw new ArgumentNullException(nameof(recordActionComment));
            }

            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    // Update positions that will remain to have the correct position values, then delete the comment.
                    ReduceHigherPositions(recordActionComment);
                    Repository.Delete(recordActionComment.Id);

                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        /// <summary>
        /// Updates the position of remaining <see cref="RecordActionComment"/> entities after one is deleted.
        /// </summary>
        /// <param name="commentBeingRemoved">The comment being deleted.</param>
        private void ReduceHigherPositions(RecordActionComment commentBeingRemoved)
        {
            // Get all comments in the same action which have a higher position than the one passed in.
            var higherComments = commentBeingRemoved.RecordAction.Comments.Where(recordActionComment =>
                recordActionComment.Position > commentBeingRemoved.Position);

            // Reduce the position of each higher comments by one and save.
            foreach (var higherComment in higherComments)
            {
                higherComment.Position--;
                Save(higherComment);
            }
        }
    }
}
