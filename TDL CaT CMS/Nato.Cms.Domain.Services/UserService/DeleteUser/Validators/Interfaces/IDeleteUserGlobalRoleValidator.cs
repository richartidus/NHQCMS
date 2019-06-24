using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="DeleteUserGlobalRoleValidator"/>.
    /// </summary>
    public interface IDeleteUserGlobalRoleValidator : IDeleteUserValidator
    {
        /// <summary>
        /// Method for checking to see if the given <see cref="User"/> is a <see cref="GlobalRole.Director"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to check.</param>
        /// <returns>True if the <see cref="User"/> is a <see cref="GlobalRole.Director"/>.</returns>
        bool IsDirector(User user);

        /// <summary>
        /// Method for checking to see if the given <see cref="User"/> is a <see cref="GlobalRole.DeputyDirector"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to check.</param>
        /// <returns>True if the <see cref="User"/> is a <see cref="GlobalRole.DeputyDirector"/>.</returns>
        bool IsDeputyDirector(User user);

        /// <summary>
        /// Method for checking to see if the given <see cref="User"/> is a <see cref="GlobalRole.NationalCoViceChairman"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to check.</param>
        /// <returns>True if the <see cref="User"/> is a <see cref="GlobalRole.NationalCoViceChairman"/>.</returns>
        bool IsNationalCoViceChairman(User user);

        /// <summary>
        /// Method for checking to see if the given <see cref="User"/> has the <see cref="GlobalRole.Dgims"/> role.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to check.</param>
        /// <returns>True if the <see cref="User"/> has the <see cref="GlobalRole.Dgims"/> role.</returns>
        bool IsDgims(User user);

        /// <summary>
        /// Method for checking to see if the given <see cref="User"/> is the last member of <see cref="GlobalRole.iHubPublishing"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to check.</param>
        /// <returns>True if the <see cref="User"/> is the last member of <see cref="GlobalRole.iHubPublishing"/>.</returns>
        bool IsLastMemberOfIHubPublishing(User user);
    }
}
