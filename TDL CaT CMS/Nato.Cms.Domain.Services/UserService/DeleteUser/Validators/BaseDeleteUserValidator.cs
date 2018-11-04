using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Validators
{
    /// <summary>
    /// Base class for all check validators.
    /// </summary>
    public abstract class BaseDeleteUserValidator
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseDeleteUserValidator"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        protected BaseDeleteUserValidator(UnitOfWork unitOfWork)
        {
            UnitOfWork = unitOfWork
                ?? throw new ArgumentNullException(nameof(unitOfWork), "Cannot be null");
        }

        /// <summary>
        /// Gets the pipeline to the database.
        /// </summary>
        protected UnitOfWork UnitOfWork { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the validator is valid.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to validate.</param>
        /// <returns>A value indicating whether the <see cref="User"/> is valid.</returns>
        public abstract bool IsValid(User user);
    }
}
