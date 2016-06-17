using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="NatoRankTitle"/>.
    /// </summary>
    public static class NatoRankTitleExtensions
    {
        /// <summary>
        /// Converts an enumerable of <see cref="NatoRankTitle"/> to a <see cref="SelectList"/>.
        /// </summary>
        /// <param name="natoRankTitles">Enumerable to convert to a select list.</param>
        /// <returns>New select list ordered by <see cref="NatoRankTitle.Name"/>.</returns>
        public static SelectList ToSelectList(this IEnumerable<NatoRankTitle> natoRankTitles)
        {
            return new SelectList(
                natoRankTitles.OrderBy(title => title.Name),
                "Id",
                "Name");
        }
    }
}