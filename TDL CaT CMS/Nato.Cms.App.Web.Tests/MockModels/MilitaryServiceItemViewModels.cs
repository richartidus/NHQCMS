using Nato.Cms.App.Web.Models.MilitaryServices;

namespace Nato.Cms.App.Web.Tests.MockModels
{
    /// <summary>
    /// Mocked <see cref="MilitaryServiceItemViewModel"/> for use in tests.
    /// </summary>
    public static class MilitaryServiceItemViewModels
    {
        /// <summary>
        /// Return a new <see cref="MilitaryServiceItemViewModel"/> for test cases.
        /// </summary>
        /// <returns>Test <see cref="MilitaryServiceItemViewModel"/> for test cases.</returns>
        /// <param name="id">Unique identifier for the view model.</param>
        public static MilitaryServiceItemViewModel GetValidMilitaryServiceViewModel(int id)
        {
            return new MilitaryServiceItemViewModel()
            {
                Id = id,
                Abbreviation = "AT",
                Name = "A Test Service"
            };
        }
    }
}
