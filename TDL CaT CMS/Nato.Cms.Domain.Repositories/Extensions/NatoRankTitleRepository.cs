using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="GenericRepository{NatoRankTitle}"/>.
    /// </summary>
    public static class NatoRankTitleRepository
    {
        /// <summary>
        /// Gets only models with a matching <see cref="RankTitle"/>.
        /// </summary>
        /// <param name="repository">The repository this extension will be applied to.</param>
        /// <param name="rankOrTitle">Type of <see cref="NatoRankTitle.RankOrTitle"/> to return.</param>
        /// <returns>Filtered <see cref="NatoRankTitle"/> based on passed argument.</returns>
        public static IEnumerable<NatoRankTitle> GetByRankOrTitle(
            this GenericRepository<NatoRankTitle> repository, RankTitle rankOrTitle)
        {
            return repository.Get(natoRankTitle => natoRankTitle.RankOrTitle == rankOrTitle);
        }
    }
}
