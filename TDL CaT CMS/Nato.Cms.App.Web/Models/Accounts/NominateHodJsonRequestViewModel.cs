using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Accounts
{
    /// <summary>
    /// Model for nominating a Head of Delegation.
    /// </summary>
    public class NominateHodJsonRequestViewModel
    {
        /// <summary>
        /// Gets or sets the identifier of the <see cref="Account"/> record of the current Head of Delegation.
        /// </summary>
        public int currentHodAccountId { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the <see cref="Account"/> record of the nominated Head of Delegation.
        /// </summary>
        public int nomineeAccountId { get; set; }
}
}