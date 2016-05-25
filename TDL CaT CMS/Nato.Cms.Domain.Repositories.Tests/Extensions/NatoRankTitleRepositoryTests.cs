using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.Models.Domain.Tests.MockModels;

namespace Nato.Cms.Domain.Repositories.Tests.Extensions
{
    /// <summary>
    /// Unit tests for the <see cref="NatoRankTitleRepository"/> extension methods.
    /// </summary>
    [TestClass]
    public class NatoRankTitleRepositoryTests
    {
        /// <summary>
        /// Ensures <see cref="NatoRankTitleRepository.GetByRankOrTitle"/> returns only titles
        /// when only titles have been requested.
        /// </summary>
        [TestMethod]
        public void GetByRankOrTitle_Title_OnlyTitles()
        {
            var rank = NatoRankTitleModels.GetValidRank();
            var title = NatoRankTitleModels.GetValidTitle();

            var natoRankTitleRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<NatoRankTitle>, NatoRankTitle>(
                new List<NatoRankTitle> { rank, title });

            var onlyTitles = natoRankTitleRepository.Object.GetByRankOrTitle(RankTitle.Title).ToList();

            CollectionAssert.Contains(onlyTitles, title);
            CollectionAssert.DoesNotContain(onlyTitles, rank);
        }

        /// <summary>
        /// Ensures <see cref="NatoRankTitleRepository.GetByRankOrTitle"/> returns only ranks
        /// when only ranks have been requested.
        /// </summary>
        [TestMethod]
        public void GetByRankOrTitle_Rank_OnlyRanks()
        {
            var rank = NatoRankTitleModels.GetValidRank();
            var title = NatoRankTitleModels.GetValidTitle();

            var natoRankTitleRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<NatoRankTitle>, NatoRankTitle>(
                new List<NatoRankTitle> { rank, title });

            var onlyTitles = natoRankTitleRepository.Object.GetByRankOrTitle(RankTitle.Rank).ToList();

            CollectionAssert.Contains(onlyTitles, rank);
            CollectionAssert.DoesNotContain(onlyTitles, title);
        }
    }
}
