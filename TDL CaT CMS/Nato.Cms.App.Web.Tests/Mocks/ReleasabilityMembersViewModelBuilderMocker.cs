using System.Collections.Generic;
using System.Linq;
using Moq;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityMembersEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Tests.Mocks
{
    /// <summary>
    /// Methods to create mocked <see cref="ReleasabilityMembersViewModelBuilder"/>s for use in tests.
    /// </summary>
    internal static class ReleasabilityMembersViewModelBuilderMocker
    {
        /// <summary>
        /// Gets a mocked <see cref="ReleasabilityEditorModelBuilder"/>.
        /// </summary>
        /// <returns>Created builder.</returns>
        public static ReleasabilityMembersViewModelBuilder GetMockedBuilder()
        {
            // Configure mock services to return mock models.
            var communityService = new Mock<ICommunityService>();
            communityService.Setup(cs => cs.GetAll(false)).Returns(new List<Community> { CommunityModels.GetValidCommunity() }.AsQueryable());

            var nationService = new Mock<INationService>();
            nationService.Setup(ns => ns.GetAll(false)).Returns(new List<Nation> { NationModels.GetValidNation() }.AsQueryable());

            // Create builder for members view model.
            return new ReleasabilityMembersViewModelBuilder(
                communityService.Object,
                nationService.Object);
        }
    }
}
