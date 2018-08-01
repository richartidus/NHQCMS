using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Mocks
{
    /// <summary>
    /// Method to create mocked <see cref="ClassificationEditorModelBuilder"/>s for use in tests.
    /// </summary>
    internal static class ClassificationEditorModelBuilderMocker
    {
        /// <summary>
        /// Gets a mocked <see cref="ClassificationEditorModelBuilder"/>.
        /// </summary>
        /// <returns>Created builder.</returns>
        public static ClassificationEditorModelBuilder GetMockedBuilder()
        {
            // Create and return builder.
            return new ClassificationEditorModelBuilder(MockObject.Get<IClassificationService>());
        }
    }
}
