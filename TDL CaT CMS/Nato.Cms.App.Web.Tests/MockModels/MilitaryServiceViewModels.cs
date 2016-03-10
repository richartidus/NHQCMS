using Nato.Cms.App.Web.Models;

namespace Nato.Cms.App.Web.Tests.MockModels
{
    /// <summary>
    /// Mocked <see cref="MilitaryServiceViewModel"/> for use in tests.
    /// </summary>
    public static class MilitaryServiceViewModels
    {
        /// <summary>
        /// Return a new <see cref="MilitaryServiceViewModel"/> for test cases.
        /// </summary>
        /// <returns>Test <see cref="MilitaryServiceViewModel"/> for test cases.</returns>
        /// <param name="id">Unique identifier for the view model.</param>
        public static MilitaryServiceViewModel GetValidMilitaryServiceViewModel(int id)
        {
            return new MilitaryServiceViewModel()
            {
                Id = id,
                Abbreviation = "AT",
                Name = "A Test Service",
                Archived = true
            };
        }
    }
}
