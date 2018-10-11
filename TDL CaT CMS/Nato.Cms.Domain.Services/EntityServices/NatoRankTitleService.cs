using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for interacting with <see cref="NatoRankTitle"/> entities.
    /// </summary>
    public class NatoRankTitleService : BaseDbEntityService<NatoRankTitle>, INatoRankTitleService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NatoRankTitleService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public NatoRankTitleService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Validate a <see cref="NatoRankTitle"/> entitiy.
        /// </summary>
        /// <param name="entity">The entity to validate.</param>
        /// <param name="modelErrors">The existing model errors for the entity.</param>
        protected override void Validate(NatoRankTitle entity, Dictionary<string, string> modelErrors)
        {
            if (NameExists(entity))
            {
                modelErrors.Add(nameof(entity.Name), $"The {nameof(entity.Name)} '{entity.Name}' already exists.");
            }
        }

        /// <summary>
        /// Checks to see if the passed name is unique in the database.
        /// </summary>
        /// <param name="natoRankTitle">The entity to check the name for.</param>
        /// <returns>True if the name is unique, false otherwise.</returns>
        private bool NameExists(NatoRankTitle natoRankTitle)
        {
            var nameIsUnique = Repository
                .Get(rankTitle => rankTitle.Id != natoRankTitle.Id, true)
                .Any(rankTitle => rankTitle.Name.Equals(natoRankTitle.Name, StringComparison.OrdinalIgnoreCase));

            return nameIsUnique;
        }
    }
}
