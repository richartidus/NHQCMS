using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Nato.Cms.Domain.Models
{
    public class DocumentNumberGenerator
    {
        /// <summary>
        /// Generate the string for the document number with provided keys and ordering list
        /// </summary>
        /// <param name="componentOrder"></param>
        /// <param name="components"></param>
        /// <returns></returns>
        public static string BuildDocNumberString(List<string> componentOrder, Dictionary<string, string> components)
        {
            StringBuilder docNumBuilder = new StringBuilder();
            componentOrder.ForEach(
                c => docNumBuilder.Append(DetermineString(c, components.ContainsKey(c) ? components[c] : string.Empty)));

            return docNumBuilder.ToString();
        }

        private static string DetermineString(string key, string value)
        {
            const string regex = "[^?a-zA-Z0-9 ]";
            return Regex.IsMatch(key, regex) ? key : value;
        }
    }
}
