using Moq;

namespace Nato.Cms.App.Web.Tests.Mocks
{
    /// <summary>
    /// Gets new Moq objects.
    /// </summary>
    static class MockObject
    {
        /// <summary>
        /// Gets a new Moq object for the passed type.
        /// </summary>
        /// <typeparam name="T">The type to Moq.</typeparam>
        /// <returns>Object from the created Moq.</returns>
        public static T Get<T>() where T : class
        {
            return new Mock<T>().Object;
        }
    }
}
