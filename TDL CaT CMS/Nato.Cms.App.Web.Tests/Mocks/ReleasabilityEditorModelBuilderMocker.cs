using System.Collections.Generic;
using System.Linq;
using Moq;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityMembersEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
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
            // Configure mock services to return mock models.
            var communityService = new Mock<ICommunityService>();
            communityService.Setup(cs => cs.GetAll(false)).Returns(new List<Community> { CommunityModels.GetValidCommunity() }.AsQueryable());

            var nationService = new Mock<INationService>();
            nationService.Setup(ns => ns.GetAll(false)).Returns(new List<Nation> { NationModels.GetValidNation() }.AsQueryable());

            // Create builder for members view model.
            var releasabilityMembersViewModelBuilder = new ReleasabilityMembersViewModelBuilder(
                communityService.Object,
                nationService.Object);

            // Create builder itself using above mocks.
            return new ReleasabilityEditorModelBuilder(
                MockObject.Get<IReleasabilityService>(),
                releasabilityMembersViewModelBuilder);
        }
    }
}
