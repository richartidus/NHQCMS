using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Mocks
{
    /// <summary>
    /// Methods to create mocked <see cref="ReleasabilityEditorModelBuilder"/>s for use in tests.
    /// </summary>
    internal static class ReleasabilityEditorModelBuilderMocker
    {
        /// <summary>
        /// Gets a mocked <see cref="ReleasabilityEditorModelBuilder"/>.
        /// </summary>
        /// <returns>Created builder.</returns>
        public static ReleasabilityEditorModelBuilder GetMockedBuilder()
        {
            // Create builder for members view model.
            var releasabilityMembersViewModelBuilder = ReleasabilityMembersViewModelBuilderMocker.GetMockedBuilder();

            // Create builder itself using above mocks.
            return new ReleasabilityEditorModelBuilder(
                MockObject.Get<IReleasabilityService>(),
                releasabilityMembersViewModelBuilder);
        }
    }
}
