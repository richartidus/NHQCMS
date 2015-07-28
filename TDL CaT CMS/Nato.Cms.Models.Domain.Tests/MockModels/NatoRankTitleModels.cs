using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Moq;

namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    static class NatoRankTitleModels
    {
        public static NatoRankTitle GetMr()
        {
            var mockNatoRankTitle = new Mock<NatoRankTitle>("Mr", 1);
            mockNatoRankTitle.Object.RankOrTitle = NatoRankTitle.RankTitle.Title;

            return mockNatoRankTitle.Object;
        }
    }
}
