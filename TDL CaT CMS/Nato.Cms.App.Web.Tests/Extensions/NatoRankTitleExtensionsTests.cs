using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests.Extensions
{
    /// <summary>
    /// Tests for <see cref="NatoRankTitleExtensions"/>.
    /// </summary>
    [TestClass]
    public class NatoRankTitleExtensionsTests
    {
        /// <summary>
        /// Ensure <see cref="NatoRankTitleExtensions.ToSelectList"/> returns an empty list
        /// if there are no items in the enum.
        /// </summary>
        [TestMethod]
        public void ToSelectList_NoItems_EmptyList()
        {
            var emptyList = new List<NatoRankTitle>();

            var selectList = emptyList.ToSelectList();

            Assert.IsFalse(selectList.Any());
        }

        /// <summary>
        /// Ensure <see cref="NatoRankTitleExtensions.ToSelectList"/> correctly sets the value
        /// of the select list using the <see cref="DataStoreEntityBase.Id"/> property.
        /// </summary>
        [TestMethod]
        public void ToSelectList_WithItem_SetsId()
        {
            var expectedRankTitle = NatoRankTitleModels.GetValidRank();
            var rankTitles = new List<NatoRankTitle> { expectedRankTitle };

            var selectList = rankTitles.ToSelectList();

            CollectionAssert.Contains(selectList.Select(item => item.Value).ToList(), expectedRankTitle.Id.ToString());
        }

        /// <summary>
        /// Ensure <see cref="NatoRankTitleExtensions.ToSelectList"/> correctly sets the value
        /// of the select list using the <see cref="NatoRankTitle.Name"/> property.
        /// </summary>
        [TestMethod]
        public void ToSelectList_WithItem_SetsName()
        {
            var expectedRankTitle = NatoRankTitleModels.GetValidRank();
            var rankTitles = new List<NatoRankTitle> { expectedRankTitle };

            var selectList = rankTitles.ToSelectList();

            CollectionAssert.Contains(selectList.Select(item => item.Text).ToList(), expectedRankTitle.Name);
        }

        /// <summary>
        /// Ensure <see cref="NatoRankTitleExtensions.ToSelectList"/> orders by <see cref="NatoRankTitle.Name"/>.
        /// </summary>
        [TestMethod]
        public void ToSelectList_WithItems_OrdersName()
        {
            var expectedItemA = new NatoRankTitle("A", RankTitle.Title, 1);
            var expectedItemB = new NatoRankTitle("B", RankTitle.NatoGrade, 3);
            var expectedItemC = new NatoRankTitle("C", RankTitle.Rank, 2);
            var unorderedRankTitles = new List<NatoRankTitle>
            {
                expectedItemC,
                expectedItemA,
                expectedItemB
            };

            var selectList = unorderedRankTitles.ToSelectList();

            Assert.AreEqual(expectedItemA.Name, selectList.ElementAt(0).Text);
            Assert.AreEqual(expectedItemB.Name, selectList.ElementAt(1).Text);
            Assert.AreEqual(expectedItemC.Name, selectList.ElementAt(2).Text);
        }
    }
}
