namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Mocks <see cref="Branch"/>(s) for use in tests.
    /// </summary>
    public static class BranchModels
    {
        /// <summary>
        /// Gets and returns a <see cref="Branch"/> for use in tests.
        /// </summary>
        /// <param name="id">The optional Id to set.</param>
        /// <returns>A <see cref="Branch"/>.</returns>
        public static Branch GetBranch(int id = 1)
        {
            return new Branch(id)
            {
                Name = "Foo",
                BranchHead = UserModels.GetValidUserWithAccount(1)
            };
        }
    }
}
